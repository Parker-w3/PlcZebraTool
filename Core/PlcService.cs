using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using S7.Net;

namespace PlcZebraTool
{
    /// <summary>
    /// S7 协议通讯封装。
    /// 注意：<see cref="IsConnected"/> 是纯内存标志（volatile），绝不加锁，
    /// 所以界面定时刷新状态时不会被正在进行的连接动作卡住。
    /// </summary>
    public class PlcService
    {
        private readonly object _sync = new object();
        private Plc _plc;
        private volatile bool _connected;

        /// <summary>西门子 STRING / ASCII 都是单字节字符，用 Latin1 保证 0~255 字节原样映射</summary>
        private static readonly Encoding Latin1 = Encoding.GetEncoding(28591);

        public bool IsConnected
        {
            get { return _connected; }
        }

        /// <summary>连通性秒判：先快速摸一下 102 端口，避免 PLC 不在线时 Open() 卡十几秒</summary>
        private static bool ProbeTcp(string ip, int port, int timeoutMs)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var ar = client.BeginConnect(ip, port, null, null);
                    if (!ar.AsyncWaitHandle.WaitOne(timeoutMs)) return false;
                    client.EndConnect(ar);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public void Connect(PlcSettings s)
        {
            lock (_sync)
            {
                CloseNoLock();

                int timeout = s.ConnectTimeoutMs <= 0 ? 1500 : s.ConnectTimeoutMs;
                if (!ProbeTcp(s.Ip, 102, timeout))
                    throw new TimeoutException("连不上 " + s.Ip + ":102，请检查网线、PLC 是否上电、IP 是否正确");

                CpuType cpu;
                if (!Enum.TryParse(s.CpuType, true, out cpu)) cpu = CpuType.S71200;

                var plc = new Plc(cpu, s.Ip, (short)s.Rack, (short)s.Slot);
                plc.ReadTimeout = 3000;
                plc.WriteTimeout = 3000;
                plc.Open();

                if (!plc.IsConnected)
                {
                    try { plc.Close(); } catch { }
                    throw new InvalidOperationException("PLC 连接未建立（机架/插槽或 CPU 型号可能不对）");
                }

                _plc = plc;
                _connected = true;
            }
        }

        public void Disconnect()
        {
            lock (_sync) { CloseNoLock(); }
        }

        private void CloseNoLock()
        {
            _connected = false;
            if (_plc == null) return;
            try { _plc.Close(); }
            catch { }
            finally { _plc = null; }
        }

        private Plc Require()
        {
            if (_plc == null || !_connected)
                throw new InvalidOperationException("PLC 未连接");
            return _plc;
        }

        private static DataType ToDataType(PlcArea area)
        {
            switch (area)
            {
                case PlcArea.DB: return DataType.DataBlock;
                case PlcArea.M: return DataType.Memory;
                case PlcArea.I: return DataType.Input;
                case PlcArea.Q: return DataType.Output;
                default: return DataType.DataBlock;
            }
        }

        public byte[] ReadBytes(PlcArea area, int db, int startByte, int count)
        {
            if (count <= 0) throw new ArgumentException("读取长度为 0：" + area + db + "." + startByte);

            lock (_sync)
            {
                var plc = Require();
                var data = plc.ReadBytes(ToDataType(area), db, startByte, count);
                if (data == null || data.Length < count)
                    throw new InvalidOperationException("读取数据不完整：" + area + db + "." + startByte + " 期望 " + count + " 字节");
                return data;
            }
        }

        public void WriteBytes(PlcArea area, int db, int startByte, byte[] data)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentException("要写入的数据是空的：" + area + db + ".DBB" + startByte);

            if (startByte < 0)
                throw new ArgumentException("起始字节是负数：" + area + db + ".DBB" + startByte);

            if (area == PlcArea.DB && db <= 0)
                throw new ArgumentException("DB 号无效（当前是 " + db + "），请在设置里把这个点位的 DB 号填对");

            lock (_sync)
            {
                var plc = Require();
                try
                {
                    plc.WriteBytes(ToDataType(area), db, startByte, data);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(DescribeWriteError(area, db, startByte, data.Length, ex), ex);
                }
            }
        }

        /// <summary>
        /// 把 S7.Net 的写失败翻译成现场看得懂的话。
        /// S7.Net 0.17 在读 PLC 的“错误应答”时固定取应答包第 15 个字节做错误码，
        /// 而 PLC 拒绝写入时返回的包往往没这么长，于是先抛 IndexOutOfRange（索引超出数组限制），
        /// 真正的错误原因（地址不存在 / DB 只读 / DB 是优化的）反而看不到。
        /// </summary>
        private static string DescribeWriteError(PlcArea area, int db, int startByte, int length, Exception ex)
        {
            bool badReply = ex is IndexOutOfRangeException || ex.InnerException is IndexOutOfRangeException;

            string where = area == PlcArea.DB
                ? "DB" + db + ".DBB" + startByte
                : area + db + "." + startByte;

            if (badReply)
            {
                return "PLC 拒绝了写入 " + where + "（" + length + " 字节）。"
                     + "请依次检查：① DB 号/偏移在 PLC 里是否真的存在；"
                     + "② 该 DB 是否勾了“优化的块访问”（勾了就只能符号访问，绝对地址 DBW/DBB 会被拒）；"
                     + "③ DB 是否只读或长度不够；④ PLC 是否处于 STOP。";
            }

            return "写入 " + where + " 失败：" + ex.Message;
        }

        /// <summary>读一个位（读 1 个字节再取对应 bit，兼容性最好）</summary>
        public bool ReadBit(PlcArea area, int db, int byteOffset, int bitOffset)
        {
            if (bitOffset < 0) bitOffset = 0;
            if (bitOffset > 7) bitOffset %= 8;

            var b = ReadBytes(area, db, byteOffset, 1);
            return (b[0] & (1 << bitOffset)) != 0;
        }

        public bool ReadBit(BitPoint p)
        {
            return ReadBit(p.Area, p.DbNumber, p.ByteOffset, p.BitOffset);
        }

        /// <summary>写一个位（S7.Net 自带 WriteBit，只影响这一个 bit，不会破坏同字节的其它位）</summary>
        public void WriteBit(PlcArea area, int db, int byteOffset, int bitOffset, bool value)
        {
            if (bitOffset < 0) bitOffset = 0;
            if (bitOffset > 7) bitOffset %= 8;

            lock (_sync)
            {
                var plc = Require();
                try
                {
                    plc.WriteBit(ToDataType(area), db, byteOffset, bitOffset, value);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(DescribeWriteError(area, db, byteOffset, 1, ex), ex);
                }
            }
        }

        public void WriteBit(BitPoint p, bool value)
        {
            WriteBit(p.Area, p.DbNumber, p.ByteOffset, p.BitOffset, value);
        }

        /// <summary>写一个 16 位有符号整数（大端）</summary>
        public void WriteInt16(BitPoint p, short value)
        {
            var data = new byte[] { (byte)((value >> 8) & 0xFF), (byte)(value & 0xFF) };
            WriteBytes(p.Area, p.DbNumber, p.ByteOffset, data);
        }

        /// <summary>读一个 16 位有符号整数（大端）。DB31 的 i_heart / homestart_* / Readsignal 都是 Int，用它</summary>
        public short ReadInt16(BitPoint p)
        {
            var b = ReadBytes(p.Area, p.DbNumber, p.ByteOffset, 2);
            return (short)((b[0] << 8) | b[1]);
        }

        public short ReadInt16(PlcArea area, int db, int byteOffset)
        {
            var b = ReadBytes(area, db, byteOffset, 2);
            return (short)((b[0] << 8) | b[1]);
        }

        /// <summary>按配置读取一个字段并转成字符串</summary>
        public string ReadField(DataField f)
        {
            byte[] b = ReadBytes(f.Area, f.DbNumber, f.ByteOffset, FieldSize(f));
            return DecodeField(f, b, 0);
        }

        /// <summary>
        /// 批量读字段：按“区域 + DB 号”分组，同一组里的字段一次读回一整块再切片解码，
        /// 10 个字段从 10 次请求降到 1 次。跨度太大或整块读失败时自动退回逐字段读，结果不变。
        /// </summary>
        public Dictionary<DataField, string> ReadFields(IList<DataField> fields)
        {
            var result = new Dictionary<DataField, string>();
            if (fields == null) return result;

            foreach (var group in fields.Where(f => f != null).GroupBy(f => new { f.Area, f.DbNumber }))
            {
                var items = group.ToList();
                int min = int.MaxValue, max = int.MinValue;
                foreach (var f in items)
                {
                    int end = f.ByteOffset + FieldSize(f);
                    if (f.ByteOffset < min) min = f.ByteOffset;
                    if (end > max) max = end;
                }

                // 合并成一次读的跨度上限：240 字节以内（远小于 S7 单次 PDU 上限，兼容小 CPU）
                if (min >= 0 && max > min && max - min <= 240)
                {
                    try
                    {
                        byte[] block = ReadBytes(items[0].Area, items[0].DbNumber, min, max - min);
                        foreach (var f in items)
                            result[f] = DecodeField(f, block, f.ByteOffset - min);
                        continue;
                    }
                    catch
                    {
                        // 整块读失败（例如块里某个字段超出 DB 范围）：退回逐字段读，
                        // 保证报错和单字段读取时一致，也保证能读的字段照样读出来
                    }
                }

                foreach (var f in items)
                    result[f] = ReadField(f);
            }
            return result;
        }

        /// <summary>每种字段类型占多少字节（String 是 2 字节头 + 字符数，与 ReadField 的读法一致）</summary>
        private static int FieldSize(DataField f)
        {
            switch (f.DataType)
            {
                case FieldType.Bool:
                case FieldType.Byte: return 1;
                case FieldType.Int: return 2;
                case FieldType.DInt:
                case FieldType.Real: return 4;
                case FieldType.String:
                    {
                        int maxChars = f.Length <= 0 ? 20 : f.Length;
                        if (maxChars > 254) maxChars = 254;
                        return maxChars + 2;
                    }
                case FieldType.Ascii:
                    return f.Length <= 0 ? 20 : f.Length;
                default:
                    return 1;
            }
        }

        /// <summary>把原始字节按字段类型解码成字符串（buf[offset] 是该字段的起始字节）</summary>
        private static string DecodeField(DataField f, byte[] buf, int offset)
        {
            switch (f.DataType)
            {
                case FieldType.Bool:
                    {
                        int bit = f.BitOffset < 0 ? 0 : f.BitOffset % 8;
                        return (buf[offset] & (1 << bit)) != 0 ? "1" : "0";
                    }
                case FieldType.Byte:
                    return buf[offset].ToString();

                case FieldType.Int:
                    return ((short)((buf[offset] << 8) | buf[offset + 1])).ToString();

                case FieldType.DInt:
                    return ((buf[offset] << 24) | (buf[offset + 1] << 16) | (buf[offset + 2] << 8) | buf[offset + 3]).ToString();

                case FieldType.Real:
                    {
                        // S7 是大端，BitConverter 需要小端
                        var b = new byte[] { buf[offset + 3], buf[offset + 2], buf[offset + 1], buf[offset] };
                        // 用 InvariantCulture + "R"：乘系数之前不提前舍入（避免小数值被舍成 0），
                        // 小数点固定是 "."，系统区域用逗号时 ApplyFactor 也能正确解析
                        return BitConverter.ToSingle(b, 0).ToString("R", CultureInfo.InvariantCulture);
                    }

                case FieldType.String:
                    {
                        int maxChars = f.Length <= 0 ? 20 : f.Length;
                        if (maxChars > 254) maxChars = 254;
                        int actual = buf[offset + 1];
                        if (actual > maxChars) actual = maxChars;
                        return Latin1.GetString(buf, offset + 2, actual).Trim();
                    }

                case FieldType.Ascii:
                    {
                        int len = f.Length <= 0 ? 20 : f.Length;
                        return Latin1.GetString(buf, offset, len).Trim('\0', ' ').Trim();
                    }

                default:
                    return "";
            }
        }
    }
}
