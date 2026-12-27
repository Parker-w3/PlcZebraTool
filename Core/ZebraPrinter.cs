using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;

namespace PlcZebraTool
{
    /// <summary>
    /// Zebra 打印机：直接把 ZPL 指令原样发送给打印机（不经过驱动的排版，最稳定）。
    /// 支持两种方式：Windows 驱动（USB / 并口 / 已安装驱动的网络打印机）和网络直连（TCP 9100）。
    /// </summary>
    public class ZebraPrinter
    {
        public PrinterMode Mode { get; set; }
        public string PrinterName { get; set; }
        public string Ip { get; set; }
        public int Port { get; set; }
        public int TimeoutMs { get; set; }

        public ZebraPrinter()
        {
            Mode = PrinterMode.Driver;
            PrinterName = "";
            Ip = "192.168.0.50";
            Port = 9100;
            TimeoutMs = 3000;
        }

        public static ZebraPrinter FromConfig(PrinterConfig c)
        {
            return new ZebraPrinter
            {
                Mode = c.Mode,
                PrinterName = c.PrinterName,
                Ip = c.Ip,
                Port = c.Port <= 0 ? 9100 : c.Port,
                TimeoutMs = c.TimeoutMs <= 0 ? 3000 : c.TimeoutMs
            };
        }

        /// <summary>
        /// 按标签模板打印。segments 是各条码字段的值（字段名 → 值），
        /// 字段映射里选了 Segment 的 ^FN 就从这里按字段名取值。
        /// </summary>
        public void PrintTemplate(LabelTemplate tpl, int copies,
            IDictionary<string, string> segments, DateTime time)
        {
            SendRaw(BuildTemplateZpl(tpl, copies, segments, time));
        }

        /// <summary>把一段 ZPL 原样发给打印机（下发标签格式、测试打印都走这里）</summary>
        public void SendRaw(string zpl)
        {
            string s = zpl ?? "";
            s = s.Replace("\r\n", "\n").Replace("\r", "\n");
            s = s.Replace("\n", "\r\n");
            if (!s.EndsWith("\r\n")) s += "\r\n";

            byte[] data = Encoding.UTF8.GetBytes(s);
            if (Mode == PrinterMode.Network) SendByTcp(data);
            else SendByDriver(data);
        }

        /// <summary>
        /// 生成最终要发送的 ZPL。segments 是各条码字段的值（字段名 → 值）。
        /// Stored 模式生成的是：^XA ^XF E:xxx.ZPL ^FS ^FN1^FD...^FS ... ^PQ n ^XZ
        /// 也就是说标签版式还在打印机里，上位机每次只送变化的部分。
        /// Inline 模式：先替换 {datetime} 等占位符，再把模板里没带数据的 ^FN 按字段映射补上 ^FD。
        /// </summary>
        public static string BuildTemplateZpl(LabelTemplate tpl, int copies,
            IDictionary<string, string> segments, DateTime time)
        {
            if (tpl == null) return BuildZpl(AppConfig.DefaultZpl, copies, time);

            // 所有 ^FN 的值统一由 LabelValues 计算，预览也用同一份规则
            var fields = LabelValues.Build(tpl, segments, time);

            if (tpl.Mode == LabelMode.Stored)
            {
                string stored = (tpl.StoredName ?? "").Trim();
                if (stored.Length == 0)
                    throw new InvalidOperationException("存储格式名没有填，例如 ETI01.ZPL");

                // 允许填 ETI01.ZPL / E:ETI01.ZPL / ^XFE:ETI01.ZPL 三种写法
                if (!stored.StartsWith("^", StringComparison.Ordinal))
                {
                    if (stored.IndexOf(':') < 0) stored = "E:" + stored;
                    stored = "^XF" + stored;
                }

                var sb = new StringBuilder();
                sb.Append("^XA");
                sb.Append(stored).Append("^FS");
                if (tpl.Fields != null)
                {
                    foreach (var f in tpl.Fields)
                    {
                        if (f == null || f.Number <= 0) continue;
                        sb.Append("^FN").Append(f.Number)
                          .Append("^FD").Append(EscapeFd(fields[f.Number])).Append("^FS");
                    }
                }
                if (copies > 1) sb.Append("^PQ").Append(copies);
                sb.Append("^XZ");
                return sb.ToString();
            }

            string zpl = BuildZpl(tpl.Zpl, copies, time);
            return LabelValues.FillInlineFn(zpl, fields);
        }

        /// <summary>^FD 里的 ^ 和 ~ 是控制符，出现在条码内容里必须转义</summary>
        internal static string EscapeFd(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("^", "^^").Replace("~", "~~");
        }

        /// <summary>把模板里的占位符替换成实际内容，并补齐 ^PQ 份数</summary>
        public static string BuildZpl(string template, int copies, DateTime time)
        {
            string s = string.IsNullOrWhiteSpace(template) ? AppConfig.DefaultZpl : template;

            s = s.Replace("\r\n", "\n").Replace("\r", "\n");
            s = s.Replace("{datetime}", AppTime.Format(time, "yyyy-MM-dd HH:mm:ss"));

            if (copies < 1) copies = 1;
            s = s.Replace("{copies}", copies.ToString());

            // 模板里没写 ^PQ 时，多份打印自动补上
            if (copies > 1 && s.IndexOf("^PQ", StringComparison.OrdinalIgnoreCase) < 0)
            {
                int idx = s.LastIndexOf("^XZ", StringComparison.OrdinalIgnoreCase);
                if (idx >= 0) s = s.Substring(0, idx) + "^PQ" + copies + "\n" + s.Substring(idx);
                else s = s + "\n^PQ" + copies + "\n^XZ\n";
            }

            s = s.Replace("\n", "\r\n");
            if (!s.EndsWith("\r\n")) s += "\r\n";
            return s;
        }

        /// <summary>网络直连：把 ZPL 字节直接怼到打印机的 9100 端口</summary>
        private void SendByTcp(byte[] data)
        {
            if (string.IsNullOrWhiteSpace(Ip)) throw new InvalidOperationException("打印机 IP 未配置");

            using (var client = new TcpClient())
            {
                var ar = client.BeginConnect(Ip, Port, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(TimeoutMs))
                    throw new TimeoutException("连接打印机超时：" + Ip + ":" + Port);

                client.EndConnect(ar);

                using (var ns = client.GetStream())
                {
                    ns.WriteTimeout = TimeoutMs;
                    ns.Write(data, 0, data.Length);
                    ns.Flush();
                }
            }
        }

        /// <summary>打印目标（界面上用来告诉操作工“往哪儿打”）</summary>
        public string Target
        {
            get
            {
                return Mode == PrinterMode.Network
                    ? (Ip ?? "") + " : " + Port
                    : (PrinterName ?? "");
            }
        }

        /// <summary>
        /// 只测通路、不出纸。网络模式试连 TCP，驱动模式查系统里有没有这台打印机。
        /// 返回空字符串表示成功，否则是失败原因。
        /// </summary>
        public string TestConnection(out int elapsedMs)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                if (Mode == PrinterMode.Network)
                {
                    if (string.IsNullOrWhiteSpace(Ip)) { elapsedMs = 0; return "IP 未填写"; }

                    using (var client = new TcpClient())
                    {
                        var ar = client.BeginConnect(Ip, Port, null, null);
                        if (!ar.AsyncWaitHandle.WaitOne(Math.Max(500, TimeoutMs)))
                        {
                            elapsedMs = (int)sw.ElapsedMilliseconds;
                            return "连接超时（" + Ip + " : " + Port + "）";
                        }
                        client.EndConnect(ar);
                    }

                    elapsedMs = (int)sw.ElapsedMilliseconds;
                    return "";
                }

                if (string.IsNullOrWhiteSpace(PrinterName)) { elapsedMs = 0; return "未选择打印机"; }

                foreach (string name in PrinterSettings.InstalledPrinters)
                {
                    if (string.Equals(name, PrinterName, StringComparison.OrdinalIgnoreCase))
                    {
                        elapsedMs = (int)sw.ElapsedMilliseconds;
                        return "";
                    }
                }

                elapsedMs = (int)sw.ElapsedMilliseconds;
                return "系统里找不到这台打印机";
            }
            catch (Exception ex)
            {
                elapsedMs = (int)sw.ElapsedMilliseconds;
                return ex.Message;
            }
        }

        /// <summary>
        /// 内置测试标签：和标签模板完全无关，专门用来判断“打印机本身通不通”。
        /// 打出来就是 PRINTER OK + 打印目标 + 一条 Code128 + 时间。
        /// </summary>
        public static string BuildSelfTestZpl(string target, DateTime time)
        {
            return "^XA" +
                   "^FO40,40^A0N,50,50^FDPRINTER OK^FS" +
                   "^FO40,110^A0N,26,26^FD" + EscapeFd(target) + "^FS" +
                   "^FO40,155^BY3^BCN,110,Y,N,N^FDW" + AppTime.Format(time, "yyMMddHHmmss") + "^FS" +
                   "^FO40,295^A0N,24,24^FD" + EscapeFd(AppTime.Format(time, "yyyy-MM-dd HH:mm:ss")) + "^FS" +
                   "^XZ";
        }

        /// <summary>发一张内置测试标签</summary>
        public void PrintSelfTest(DateTime time)
        {
            SendRaw(BuildSelfTestZpl(Target, time));
        }

        /// <summary>驱动方式：用 RAW 方式把 ZPL 交给 Windows 打印队列</summary>
        private void SendByDriver(byte[] data)
        {
            if (string.IsNullOrWhiteSpace(PrinterName)) throw new InvalidOperationException("未选择打印机");

            string err;
            if (!RawPrinterHelper.SendBytes(PrinterName, data, "ZPL Label", out err))
                throw new InvalidOperationException("发送到打印机失败：" + err);
        }
    }

    /// <summary>通过 Windows 打印后台（spooler）以 RAW 方式发送原始字节</summary>
    internal static class RawPrinterHelper
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private class DOCINFOA
        {
            [MarshalAs(UnmanagedType.LPWStr)] public string pDocName;
            [MarshalAs(UnmanagedType.LPWStr)] public string pOutputFile;
            [MarshalAs(UnmanagedType.LPWStr)] public string pDataType;
        }

        [DllImport("winspool.drv", EntryPoint = "OpenPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool OpenPrinter(string src, out IntPtr hPrinter, IntPtr pd);

        [DllImport("winspool.drv", EntryPoint = "ClosePrinter", SetLastError = true)]
        private static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", EntryPoint = "StartDocPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool StartDocPrinter(IntPtr hPrinter, int level,
            [In, MarshalAs(UnmanagedType.LPStruct)] DOCINFOA di);

        [DllImport("winspool.drv", EntryPoint = "EndDocPrinter", SetLastError = true)]
        private static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", EntryPoint = "StartPagePrinter", SetLastError = true)]
        private static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", EntryPoint = "EndPagePrinter", SetLastError = true)]
        private static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", EntryPoint = "WritePrinter", SetLastError = true)]
        private static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

        public static bool SendBytes(string printerName, byte[] bytes, string docName, out string error)
        {
            error = "";
            IntPtr hPrinter = IntPtr.Zero;
            IntPtr pBuf = IntPtr.Zero;
            bool started = false, pageStarted = false;

            try
            {
                if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
                {
                    error = "打开打印机失败（Win32 错误 " + Marshal.GetLastWin32Error() + "），请确认打印机名称正确";
                    return false;
                }

                var di = new DOCINFOA { pDocName = docName, pDataType = "RAW" };
                if (!StartDocPrinter(hPrinter, 1, di))
                {
                    error = "创建打印任务失败（Win32 错误 " + Marshal.GetLastWin32Error() + "）";
                    return false;
                }
                started = true;

                if (!StartPagePrinter(hPrinter))
                {
                    error = "开始打印页失败（Win32 错误 " + Marshal.GetLastWin32Error() + "）";
                    return false;
                }
                pageStarted = true;

                pBuf = Marshal.AllocCoTaskMem(bytes.Length);
                Marshal.Copy(bytes, 0, pBuf, bytes.Length);

                int written;
                if (!WritePrinter(hPrinter, pBuf, bytes.Length, out written))
                {
                    error = "写入打印机失败（Win32 错误 " + Marshal.GetLastWin32Error() + "）";
                    return false;
                }
                if (written != bytes.Length)
                {
                    error = "数据未完整写入，期望 " + bytes.Length + " 字节，实际 " + written + " 字节";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                if (pBuf != IntPtr.Zero) Marshal.FreeCoTaskMem(pBuf);
                if (pageStarted) try { EndPagePrinter(hPrinter); } catch { }
                if (started) try { EndDocPrinter(hPrinter); } catch { }
                if (hPrinter != IntPtr.Zero) try { ClosePrinter(hPrinter); } catch { }
            }
        }
    }
}
