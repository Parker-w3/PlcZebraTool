using System;
using System.Collections.Generic;
using System.Globalization;

namespace PlcZebraTool
{
    /// <summary>
    /// 模拟模式的数据源：没有 PLC、没有打印机时也能把整条流程跑一遍。
    ///
    /// 只做三件事：记住“点位上的值”、按点位给出假数据、每次采集后把序号 +1。
    /// 真实的读写流程（心跳、握手、采集、打印）完全复用现场那一套代码，不另写一份。
    /// 这个类不碰界面，也不碰 S7。
    /// </summary>
    internal sealed class SimulationSource
    {
        private readonly object _lock = new object();
        private readonly Dictionary<string, short> _words = new Dictionary<string, short>();
        private readonly Dictionary<string, bool> _bits = new Dictionary<string, bool>();

        /// <summary>采集序号：每采一次 +1，让每组假数据都不一样</summary>
        internal int Sequence { get; private set; }

        internal void Next()
        {
            lock (_lock) { Sequence++; }
        }

        /// <summary>清空镜像（断开 / 重连时调用），序号保留</summary>
        internal void Clear()
        {
            lock (_lock)
            {
                _words.Clear();
                _bits.Clear();
            }
        }

        /// <summary>重置模拟数据：清空所有点位镜像，序号归零（调试页"重置模拟数据"用）</summary>
        internal void Reset()
        {
            lock (_lock)
            {
                _words.Clear();
                _bits.Clear();
                Sequence = 0;
            }
        }

        private static string Key(BitPoint p)
        {
            return (int)p.Area + "|" + p.DbNumber + "|" + p.ByteOffset + "|" + p.BitOffset;
        }

        internal short ReadWord(BitPoint p)
        {
            lock (_lock)
            {
                short v;
                return _words.TryGetValue(Key(p), out v) ? v : (short)0;
            }
        }

        internal void WriteWord(BitPoint p, short value)
        {
            lock (_lock) { _words[Key(p)] = value; }
        }

        internal bool ReadBit(BitPoint p)
        {
            lock (_lock)
            {
                bool v;
                return _bits.TryGetValue(Key(p), out v) && v;
            }
        }

        internal void WriteBit(BitPoint p, bool value)
        {
            lock (_lock) { _bits[Key(p)] = value; }
        }

        /// <summary>
        /// 模拟一条字段数据：数字给随序号变化的数，字符串按字段名/长度给出符合当前站格式的值。
        /// station 是当前所在站：不同站的采集/条码字段表不一样（例如 Manifold 站有
        /// Julian Date、MANIFOLD SERIAL、Manifold Leak 等字符串字段），模拟值与当前站字段含义保持一致。
        /// </summary>
        internal string Field(DataField f, StationConfig station = null)
        {
            if (f == null) return "";
            string name = f.Name ?? "";
            int seq;
            lock (_lock) { seq = Sequence; }

            switch (f.DataType)
            {
                case FieldType.Real:
                    {
                        int salt = Math.Abs(f.ByteOffset) % 17;
                        return (10 + (seq * 3 + salt) % 90 + (seq % 10) * 0.1)
                            .ToString("0.000", CultureInfo.InvariantCulture);
                    }
                case FieldType.Int:
                case FieldType.DInt:
                    // 第二站产品数量：1~4 之间变化，方便模拟 1~4 行的保存效果
                    if (IsQuantityName(name)) return ((seq % 4) + 1).ToString();
                    // 结果类字段（Result / OK/NG Result）只给 0 / 1，符合现场约定
                    if (IsResultName(name)) return (seq % 2 == 0) ? "1" : "0";
                    return (100 + seq + Math.Abs(f.ByteOffset) % 13).ToString();
                case FieldType.Byte:
                    return ((seq * 7 + Math.Abs(f.ByteOffset)) % 200).ToString();
                case FieldType.Bool:
                    return (seq % 2 == 0) ? "1" : "0";
                default:
                    return StringField(f, name, seq, station);
            }
        }

        /// <summary>字符串类字段的模拟值：按字段名/长度给出符合当前站格式要求的内容</summary>
        private string StringField(DataField f, string name, int seq, StationConfig station)
        {
            // 采集 SN：按现场五段模板生成（能被 SplitSn 正确拆开）
            if (CsvExporter.IsSnSource(f))
                return Fit(f, StandardSn(seq));

            string low = name.ToLowerInvariant();

            // 儒略日（如 16026）：yy + 年内第几天（3 位）
            if (low.Contains("julian")) return Fit(f, JulianDate());
            // 时间 HH:mm:ss
            if (low.Contains("time") || name.Contains("时间")) return Fit(f, AppTime.Format(AppTime.Now, "HH:mm:ss"));
            // 普通日期 yyyyMMdd
            if (low.Contains("date") || name.Contains("日期")) return Fit(f, AppTime.Format(AppTime.Now, "yyyyMMdd"));
            // 第二站每行条码点位（SN1~SN4、Code1~Code4、条码1~4 等“名称 + 行号”）：给完整五段模板，
            // 每行按行号错开序号，数值各不相同，方便验证拆五列或单列保存
            int barcodeRow;
            if (TryBarcodeRowIndex(name, out barcodeRow))
                return Fit(f, StandardSn(seq * 4 + barcodeRow - 1));
            // 序列号（SN1/SN2/SN3/SN4、SerialNo、MANIFOLD SERIAL）：5 位数字
            if (low.StartsWith("sn") || low.Contains("serial") || name.Contains("流水") || name.Contains("序号"))
                return Fit(f, Serial(seq));
            // 标签名（Manifold label 等）：字段名前缀 + 序号
            if (low.Contains("label") || name.Contains("标签")) return Fit(f, LabelName(name, seq, station));
            // 字符串型的泄漏值（Manifold Leak，单位 Cm3/Sec）：按数值给
            if (low.Contains("leak") || name.Contains("泄漏"))
            {
                int salt = Math.Abs(f.ByteOffset) % 17;
                return Fit(f, (10 + (seq * 3 + salt) % 90 + (seq % 10) * 0.1)
                    .ToString("0.000", CultureInfo.InvariantCulture));
            }
            // 产品名称
            if (low.Contains("product") || name.Contains("产品") || name.Contains("名称")) return Fit(f, "SIM Product");
            // 型号（ProdectModel 等）
            if (low.Contains("model") || name.Contains("型号")) return Fit(f, "SIM-MODEL");
            // 前缀（Prefix）
            if (low.Contains("prefix") || name.Contains("前缀")) return Fit(f, "SIM");

            return Fit(f, "SIM" + seq.ToString("000", CultureInfo.InvariantCulture) + (seq % 2 == 0 ? "A" : "B"));
        }

        /// <summary>
        /// 识别“名称 + 行号(1~4)”的条码点位名：SN1~SN4、Code1~Code4、条码1~4、二维码1~4 等。
        /// 第二站把 SN1~SN4 改名成别的名字后仍按行号给出不同的模拟值。
        /// </summary>
        private static bool TryBarcodeRowIndex(string name, out int row)
        {
            row = 0;
            string s = (name ?? "").Trim();
            if (s.Length < 2) return false;

            int end = s.Length;
            while (end > 0 && char.IsDigit(s[end - 1])) end--;
            if (end == s.Length) return false;          // 末尾没有行号

            int digit;
            if (!int.TryParse(s.Substring(end), NumberStyles.Integer, CultureInfo.InvariantCulture, out digit)
                || digit < 1 || digit > 4)
                return false;

            string prefix = s.Substring(0, end).Trim();
            if (prefix.Length == 0) return false;

            // 仅识别条码类点位名，避免误伤 Product1 之类的普通字段（那些仍走通用值）
            if (string.Equals(prefix, "SN", StringComparison.OrdinalIgnoreCase)
                || string.Equals(prefix, "CODE", StringComparison.OrdinalIgnoreCase)
                || string.Equals(prefix, "BARCODE", StringComparison.OrdinalIgnoreCase)
                || prefix.Contains("条码") || prefix.Contains("二维码"))
            {
                row = digit;
                return true;
            }
            return false;
        }

        private static bool IsResultName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            string low = name.ToLowerInvariant();
            return low.Contains("result") || (low.Contains("ok") && low.Contains("ng"));
        }

        private static bool IsQuantityName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            string low = name.ToLowerInvariant();
            return name.Contains("数量") || low.Contains("qty") || low.Contains("quantity");
        }

        /// <summary>现场五段模板：Model-Serial-JulianDate-DayTime--调整值</summary>
        private string StandardSn(int seq)
        {
            return "W275587-" + Serial(seq) + "-" + JulianDate() + "-" +
                   AppTime.Format(AppTime.Now, "HH:mm:ss") + "--0.44";
        }

        /// <summary>5 位序列号，随序号变化</summary>
        private static string Serial(int seq)
        {
            return (10040 + seq % 9000).ToString("00000", CultureInfo.InvariantCulture);
        }

        /// <summary>5 位儒略日：yy + 年内第几天（3 位），例如 2026-01-26 → 26026</summary>
        private static string JulianDate()
        {
            DateTime now = AppTime.Now;
            return now.ToString("yy", CultureInfo.InvariantCulture) +
                   now.DayOfYear.ToString("000", CultureInfo.InvariantCulture);
        }

        /// <summary>标签名：取字段名里 label 前面的词（如 "Manifold label" → Manifold），再加序号</summary>
        private static string LabelName(string name, int seq, StationConfig station)
        {
            string label = (name ?? "").Trim();
            int idx = label.IndexOf("label", StringComparison.OrdinalIgnoreCase);
            if (idx >= 0) label = label.Substring(0, idx).Trim();
            if (label.Length == 0 && station != null && !string.IsNullOrWhiteSpace(station.Name))
                label = station.Name.Trim();
            if (label.Length == 0) label = "SIM";
            return label + "-" + seq.ToString("000", CultureInfo.InvariantCulture);
        }

        /// <summary>按字段 Length 截断，避免模拟值超过 PLC 字段长度</summary>
        private static string Fit(DataField f, string value)
        {
            string s = value ?? "";
            if (f != null && f.Length > 0 && s.Length > f.Length) s = s.Substring(0, f.Length);
            return s;
        }
    }
}
