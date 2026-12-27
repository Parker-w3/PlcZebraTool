using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace PlcZebraTool
{
    /// <summary>PLC 存储区。DB=数据块，M=位存储区，I=输入区，Q=输出区</summary>
    public enum PlcArea { DB, M, I, Q }

    /// <summary>读取 PLC 数据时使用的数据类型</summary>
    public enum FieldType
    {
        /// <summary>西门子 STRING（前 2 字节是最大长度/实际长度，界面上“长度”填字符数）</summary>
        String,
        /// <summary>纯 ASCII 字节串（界面上“长度”填字节数，自动去掉结尾的空字符）</summary>
        Ascii,
        Byte,
        Int,
        DInt,
        Real,
        Bool
    }

    public enum PrinterMode { Driver, Network }

    /// <summary>PLC 连接参数</summary>
    public class PlcSettings
    {
        public string Ip { get; set; }
        public int Rack { get; set; }
        public int Slot { get; set; }
        /// <summary>S71200 / S71500 / S7300 / S7400 / S7200 / S7200Smart</summary>
        public string CpuType { get; set; }
        /// <summary>轮询周期（毫秒），越小响应越快，一般 50~200</summary>
        public int PollIntervalMs { get; set; }
        /// <summary>断线后重连间隔（毫秒）。只在用户点过【连接】之后才会起作用</summary>
        public int ReconnectIntervalMs { get; set; }
        /// <summary>连接超时（毫秒）。先用它快速探一下 102 端口，避免没连上时界面发愣</summary>
        public int ConnectTimeoutMs { get; set; }
        public bool AutoConnect { get; set; }

        public PlcSettings()
        {
            Ip = "192.168.0.1";
            Rack = 0;
            Slot = 1;
            CpuType = "S71200";
            PollIntervalMs = 100;
            ReconnectIntervalMs = 3000;
            ConnectTimeoutMs = 1500;
            AutoConnect = true;
        }
    }

    /// <summary>打印机参数</summary>
    public class PrinterConfig
    {
        public PrinterMode Mode { get; set; }
        /// <summary>Windows 里安装的打印机名称（驱动模式）</summary>
        public string PrinterName { get; set; }
        /// <summary>打印机 IP（网络模式）</summary>
        public string Ip { get; set; }
        public int Port { get; set; }
        public int TimeoutMs { get; set; }
        /// <summary>打印机分辨率 203 / 300 dots per inch，只用于预览换算毫米尺寸</summary>
        public int Dpi { get; set; }

        public PrinterConfig()
        {
            Mode = PrinterMode.Driver;
            PrinterName = "";
            Ip = "192.168.0.50";
            Port = 9100;
            TimeoutMs = 3000;
            Dpi = 203;
        }
    }

    /// <summary>一个“位”点位（如 DB100.DBX0.0）</summary>
    public class BitPoint
    {
        public string Name { get; set; }
        /// <summary>单位（A / V / L/min …）。只用于 CSV 表头，写成“字段名(单位)”，不参与 PLC 读写</summary>
        public string Unit { get; set; }
        public bool Enabled { get; set; }
        public PlcArea Area { get; set; }
        public int DbNumber { get; set; }
        public int ByteOffset { get; set; }
        public int BitOffset { get; set; }

        public BitPoint()
        {
            Name = "信号";
            Enabled = true;
            Area = PlcArea.DB;
            DbNumber = 100;
            ByteOffset = 0;
            BitOffset = 0;
        }

        public override string ToString()
        {
            if (Area == PlcArea.DB)
                return string.Format("DB{0}.DBX{1}.{2}", DbNumber, ByteOffset, BitOffset);
            return string.Format("{0}{1}.{2}", Area, ByteOffset, BitOffset);
        }
    }

    /// <summary>一个“数据”点位（条码段 / CSV 列都复用它）</summary>
    public class DataField
    {
        public string Name { get; set; }
        /// <summary>单位（A / V / L/min …）。只用于 CSV 表头，写成“字段名(单位)”，不参与 PLC 读写</summary>
        public string Unit { get; set; }
        public bool Enabled { get; set; }
        public PlcArea Area { get; set; }
        public int DbNumber { get; set; }
        public int ByteOffset { get; set; }
        public FieldType DataType { get; set; }
        /// <summary>String 时是字符数；Ascii 时是字节数；其它类型忽略</summary>
        public int Length { get; set; }
        /// <summary>只有 Bool 类型用得到</summary>
        public int BitOffset { get; set; }

        /// <summary>
        /// 换算系数：CSV 里存的是「PLC 原始值 × 系数」。
        /// 用来处理单位不同，比如 PLC 给的是 A、上位机要 mA，系数填 1000；填 1 表示原样保存。
        /// 只对数值类型（Byte/Int/DInt/Real）生效，String/Bool 忽略。
        /// </summary>
        public double Factor { get; set; }

        /// <summary>
        /// 第二站 excel 用：true = 这一列在本次记录块的多行间纵向合并成一个单元格；
        /// false = 只读一次，每一行都写入同一个值。第一站不使用，保持默认 false 即可。
        /// </summary>
        public bool MergeRows { get; set; }

        public DataField()
        {
            Name = "数据";
            Unit = "";
            Enabled = true;
            Area = PlcArea.DB;
            DbNumber = 100;
            ByteOffset = 0;
            DataType = FieldType.String;
            Length = 20;
            Factor = 1;
        }

        public override string ToString()
        {
            if (Area == PlcArea.DB)
                return string.Format("DB{0}.DBB{1} ({2}, {3})", DbNumber, ByteOffset, DataType, Length);
            return string.Format("{0}{1} ({2})", Area, ByteOffset, DataType);
        }
    }

    /// <summary>
    /// 一次握手的 4 个点：请求（PLC 写）/ 忙碌 / 完成（上位机写）/ 结果字（上位机写，0=成功）
    /// </summary>
    public class HandshakeSettings
    {
        public BitPoint Request { get; set; }
        public BitPoint Busy { get; set; }
        public BitPoint Done { get; set; }
        /// <summary>写一个 INT 结果码（0=成功），不用的话把它 Enabled 置 false</summary>
        public BitPoint ResultWord { get; set; }
        /// <summary>表格里额外添加的点位：未绑定固定角色，只保存不参与 PLC 握手逻辑</summary>
        public List<BitPoint> ExtraPoints { get; set; }

        public HandshakeSettings()
        {
            Request = new BitPoint { Name = "Request", ByteOffset = 0, BitOffset = 0 };
            Busy = new BitPoint { Name = "Busy", ByteOffset = 0, BitOffset = 1 };
            Done = new BitPoint { Name = "Done", ByteOffset = 0, BitOffset = 2 };
            ResultWord = new BitPoint { Name = "ResultWord", ByteOffset = 2, BitOffset = 0 };
            ExtraPoints = new List<BitPoint>();
        }

        public List<BitPoint> ToList()
        {
            return new List<BitPoint> { Request, Busy, Done, ResultWord };
        }
    }

    /// <summary>
    /// 功能二（现场 DB31「本地 MES」）的 6 个信号。除错误标志是 Bool 外，其余都是 Int（按字读写）。
    ///
    ///   i_heart            心跳      上位机 → PLC：定时写 0 / 1 取反，维持链路
    ///   homestart_singal   启动信号  PLC → 上位机：写 1 表示启动
    ///   homestart_result   启动完成  上位机 → PLC：收到启动后，先把 ReadError_add 清成正常值，再写 1
    ///   Readsignal         采集信号  PLC → 上位机：写 1 请求采集，采完上位机写 0 清掉
    ///   Readfinish_Done    采集完成  上位机 → PLC：暂不使用（Enabled = false）
    ///   ReadError_add      错误标志  上位机 → PLC：Bool，采集过程出错写 true，清除写 false
    /// </summary>
    public class MeterHandshake
    {
        public BitPoint Heartbeat { get; set; }
        public BitPoint StartSignal { get; set; }
        public BitPoint StartResult { get; set; }
        public BitPoint CollectSignal { get; set; }
        public BitPoint CollectDone { get; set; }
        public BitPoint ErrorFlag { get; set; }

        /// <summary>
        /// 条码打印专用：Labels 信号，值是标签模板名称（字符串）。
        /// 仅条码握手使用，采集握手的表格里不显示；配置里没有时保持 null，由 EnsureBarcodeHandshake 补默认（未启用）。
        /// </summary>
        public BitPoint LabelName { get; set; }

        /// <summary>心跳间隔（毫秒），0 = 不发心跳</summary>
        public int HeartbeatIntervalMs { get; set; }

        /// <summary>采集出错时写进错误标志的值。现场约定：出错写 true</summary>
        public bool ErrorValueOnFail { get; set; }

        /// <summary>清除错误标志时写的值（采集正常、以及收到 homestart_signal 时）：写 false</summary>
        public bool ErrorValueOnOk { get; set; }
        /// <summary>表格里额外添加的点位：未绑定固定角色，只保存不参与 PLC 握手逻辑</summary>
        public List<BitPoint> ExtraPoints { get; set; }

        // 下面四个是老版本条码握手的字段名（Request/Busy/Done/ResultWord）。
        // 条码握手已统一成这套 MeterHandshake 角色，但老 config.xml 里存的是这四个节点；
        // 保留它们只为反序列化时不丢数据，EnsureStationValid 里会把值搬到新角色后清空。
        [XmlElement("Request")]
        public BitPoint LegacyRequest { get; set; }
        [XmlElement("Busy")]
        public BitPoint LegacyBusy { get; set; }
        [XmlElement("Done")]
        public BitPoint LegacyDone { get; set; }
        [XmlElement("ResultWord")]
        public BitPoint LegacyResultWord { get; set; }
        public bool ShouldSerializeLegacyRequest() { return false; }
        public bool ShouldSerializeLegacyBusy() { return false; }
        public bool ShouldSerializeLegacyDone() { return false; }
        public bool ShouldSerializeLegacyResultWord() { return false; }

        public MeterHandshake()
        {
            Heartbeat = new BitPoint { Name = "i_heart", Enabled = true, ByteOffset = 0 };
            StartSignal = new BitPoint { Name = "homestart_singal", Enabled = true, ByteOffset = 2 };
            StartResult = new BitPoint { Name = "homestart_result", Enabled = true, ByteOffset = 4 };
            CollectSignal = new BitPoint { Name = "Readsignal", Enabled = true, ByteOffset = 6 };
            CollectDone = new BitPoint { Name = "Readfinish_Done", Enabled = false, ByteOffset = 8 };
            ErrorFlag = new BitPoint { Name = "ReadError_add", Enabled = true, ByteOffset = 10 };
            HeartbeatIntervalMs = 1000;
            ErrorValueOnFail = true;     // 出错写 true
            ErrorValueOnOk = false;       // 清除写 false
            ExtraPoints = new List<BitPoint>();
        }

        /// <summary>界面表格按这个顺序显示：心跳 → 启动 → 采集（采集握手用）</summary>
        public List<BitPoint> ToList()
        {
            return new List<BitPoint> { Heartbeat, StartSignal, StartResult, CollectSignal, CollectDone, ErrorFlag };
        }

        /// <summary>条码握手表格显示顺序：6 个公共角色 + Labels（标签模板名称信号）</summary>
        public List<BitPoint> ToBarcodeList()
        {
            var list = ToList();
            list.Add(LabelName);
            return list;
        }

        /// <summary>Int 信号按“字”显示，例如 DB31.DBW6（BitPoint.ToString() 是位写法 DB31.DBX6.0）</summary>
        public static string WordText(BitPoint p)
        {
            if (p == null) return "-";
            return p.Area == PlcArea.DB
                ? string.Format("DB{0}.DBW{1}", p.DbNumber, p.ByteOffset)
                : string.Format("{0}{1}", p.Area, p.ByteOffset);
        }
    }

    /// <summary>标签模板的两种用法</summary>
    public enum LabelMode
    {
        /// <summary>直接把一整套 ZPL 发给打印机（模板写在软件里，最通用）</summary>
        Inline,
        /// <summary>打印机里已经存好的格式（^DFE:xxx.ZPL），打印时用 ^XF 召回再填 ^FN 字段</summary>
        Stored
    }

    /// <summary>
    /// 字段映射里每个 ^FN 字段取什么值。
    /// Segment = 条码数据字段里的某一个（产品标签最常用：一个 ^FN 对应一个字段）；
    /// Barcode 仅为兼容旧配置保留（旧版“多字段拼完整条码”已取消，加载时自动迁移为 Segment，界面不再提供）。
    /// </summary>
    public enum LabelSource
    {
        /// <summary>条码数据字段里的某一个，具体是哪个见 LabelField.SegmentName</summary>
        Segment,
        /// <summary>旧版“拼好的完整条码”：已取消，仅用于读取旧配置，加载后迁移为 Segment</summary>
        Barcode,
        DateTime,
        Date,
        Time,
        Fixed
    }

    /// <summary>存储格式里的一个字段：^FN&lt;号&gt;^FD...^FS</summary>
    public class LabelField
    {
        /// <summary>^FN 后面的编号，从 1 开始</summary>
        public int Number { get; set; }
        public LabelSource Source { get; set; }
        /// <summary>Source = Segment 时取哪一段：填【条码数据段】里的段名</summary>
        public string SegmentName { get; set; }
        /// <summary>Source = Fixed 时填的固定文本</summary>
        public string Text { get; set; }

        public LabelField()
        {
            Number = 1;
            Source = LabelSource.Segment;
            SegmentName = "";
            Text = "";
        }

        public override string ToString()
        {
            string tail = "";
            if (Source == LabelSource.Fixed && !string.IsNullOrEmpty(Text)) tail = " (" + Text + ")";
            else if (Source == LabelSource.Segment && !string.IsNullOrEmpty(SegmentName)) tail = " (" + SegmentName + ")";
            return "^FN" + Number + " = " + Source + tail;
        }
    }

    /// <summary>
    /// 一套标签模板。现场有 ETI01 ~ ETI88 等多种标签，按产品/客户切换即可，
    /// 不用改代码；两种形态：
    ///   Inline —— 软件里存完整 ZPL，支持 {datetime} / {copies} 占位符和 ^FN 字段映射；
    ///   Stored —— 打印机 E: 盘里已经有这个格式（用 ^DF 定义过），打印时只发 ^XF 召回 + 字段值。
    /// </summary>
    public class LabelTemplate
    {
        public string Name { get; set; }
        public LabelMode Mode { get; set; }
        /// <summary>打印机里的格式名，例如 ETI01.ZPL（不带盘符默认 E:）</summary>
        public string StoredName { get; set; }
        /// <summary>Inline 用；Stored 时保留原始 .ZPL 原文，方便一键下发到打印机</summary>
        public string Zpl { get; set; }
        public List<LabelField> Fields { get; set; }

        public LabelTemplate()
        {
            Name = "Default";
            Mode = LabelMode.Inline;
            StoredName = "";
            Zpl = "";
            Fields = new List<LabelField>();
        }

        public override string ToString()
        {
            return Name;
        }

        public LabelTemplate Clone()
        {
            var t = new LabelTemplate
            {
                Name = Name,
                Mode = Mode,
                StoredName = StoredName,
                Zpl = Zpl
            };
            if (Fields != null)
                foreach (var f in Fields)
                {
                    if (f == null) continue;
                    t.Fields.Add(new LabelField { Number = f.Number, Source = f.Source, SegmentName = f.SegmentName ?? "", Text = f.Text });
                }
            return t;
        }
    }

    /// <summary>功能一：读 PLC 里的条码/标签字段 → 记下字段值 → 按模板打印标签（不写 CSV）</summary>
    public class BarcodeJob
    {
        public bool Enabled { get; set; }
        public MeterHandshake Handshake { get; set; }
        /// <summary>
        /// 条码数据字段：和“产品数据字段”一样，每个字段从 PLC 读一次。
        /// 读到的值记在 LastSegments，供标签模板的字段映射按字段名引用；不再拼接完整条码，也不写 CSV。
        /// </summary>
        public List<DataField> Segments { get; set; }
        /// <summary>老的单模板（兼容旧配置）；真正打印用 <see cref="ActiveLabel"/></summary>
        public string ZplTemplate { get; set; }
        public int Copies { get; set; }
        /// <summary>标签模板库：不同产品/客户用不同标签，切换 ActiveTemplate 就行</summary>
        public List<LabelTemplate> Templates { get; set; }
        /// <summary>当前模板名；找不到时用第一套</summary>
        public string ActiveTemplate { get; set; }
        /// <summary>上次导入 .ZPL 的目录，下次打开导入对话框直接落在这里</summary>
        public string LastTemplateDir { get; set; }

        public BarcodeJob()
        {
            Enabled = false;        // 现场默认只做数据采集：条码这块要在开关里打开才出现
            Handshake = new MeterHandshake();
            Segments = new List<DataField>();
            ZplTemplate = AppConfig.DefaultZpl;
            Copies = 1;
            Templates = new List<LabelTemplate>();
            ActiveTemplate = "";
            LastTemplateDir = "";
        }

        /// <summary>当前生效的模板；模板库为空时返回 null（调用方退回 ZplTemplate）</summary>
        [XmlIgnore]
        public LabelTemplate ActiveLabel
        {
            get
            {
                if (Templates == null || Templates.Count == 0) return null;
                foreach (var t in Templates)
                {
                    if (t != null && string.Equals(t.Name, ActiveTemplate, StringComparison.OrdinalIgnoreCase))
                        return t;
                }
                return Templates[0];
            }
        }
    }

    /// <summary>CSV 保存的公共设置（CsvJob 继承它）</summary>
    public class CsvSettings
    {
        public string CsvDirectory { get; set; }
        /// <summary>支持占位符 {yyyy} {MM} {dd} {HH} {mm} {ss}</summary>
        public string FileNamePattern { get; set; }
        /// <summary>true=追加到文件末尾，false=每次覆盖</summary>
        public bool Append { get; set; }
        public bool IncludeHeader { get; set; }
    }

    /// <summary>功能二：读若干产品数据 → 写入 CSV（握手用 DB31 的 Int 信号，见 <see cref="MeterHandshake"/>）</summary>
    public class CsvJob : CsvSettings
    {
        public bool Enabled { get; set; }
        public MeterHandshake Handshake { get; set; }
        public List<DataField> Fields { get; set; }

        /// <summary>
        /// 第二站专用：从 PLC 读一次“本次产品数量”(1~4)，决定本次写入几行。
        /// 读不到 / 为 0 / 大于 4 时按 4 行保存。第一站不使用，为 null 时不写进配置。
        /// </summary>
        public DataField QuantityField { get; set; }

        /// <summary>
        /// 第二站专用：第 1~4 行的 SN 点位，每行一条，按 PLC 地址实时读取。
        /// 第一站不使用，为 null 时不写进配置；第二站在 EnsureStationValid 里补齐为 4 条。
        /// </summary>
        public List<DataField> SnFields { get; set; }

        public CsvJob()
        {
            Enabled = true;
            Handshake = new MeterHandshake();
            Fields = new List<DataField>();
            CsvDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            FileNamePattern = "ProductData_{yyyy}{MM}{dd}.xlsx";
            Append = true;
            IncludeHeader = true;
        }
    }

    /// <summary>
    /// 一个工位（站）要用哪些功能。每台电脑的 config.xml 里选一个“当前站”，
    /// 软件就只启用这一站勾选的功能；其余功能的卡片、轮询、握手都不跑。
    /// </summary>
    public class StationConfig
    {
        /// <summary>站号，CurrentStation 按这个找</summary>
        public int No { get; set; }
        /// <summary>站名，只用于界面显示</summary>
        public string Name { get; set; }
        /// <summary>这一站要不要数据采集（Readsignal → 读产品字段 → 存 CSV）</summary>
        public bool Collect { get; set; }
        /// <summary>这一站要不要条码打印（条码请求 → 读字段 → 打印标签）</summary>
        public bool Barcode { get; set; }
        /// <summary>这一站自己的条码打印配置：握手点位、条码数据字段、CSV 设置、标签模板</summary>
        public BarcodeJob BarcodeConfig { get; set; }
        /// <summary>这一站自己的数据采集配置：握手点位、产品字段、CSV 设置</summary>
        public CsvJob CsvConfig { get; set; }

        public StationConfig()
        {
            No = 1;
            Name = "Station";
            Collect = true;
            Barcode = false;
        }
    }

    [XmlRoot("AppConfig")]
    public class AppConfig
    {
        /// <summary>默认 ZPL 模板：{datetime} 替换成当前时间；条码内容用 ^FN1 由字段映射填入</summary>
        public const string DefaultZpl =
            "^XA\r\n" +
            "^CI28\r\n" +
            "^PW812\r\n" +
            "^LL609\r\n" +
            "^FO40,30^A0N,40,40^FDPRODUCT LABEL^FS\r\n" +
            "^FO40,90^A0N,24,24^FDTIME {datetime}^FS\r\n" +
            "^FO40,140^BY3^BCN,140,Y,N,N^FN1^FS\r\n" +
            "^FO40,310^A0N,28,28^FDSN: ^FN1^FS\r\n" +
            "^XZ\r\n";

        public PlcSettings Plc { get; set; }
        public PrinterConfig Printer { get; set; }

        // ---- 旧版布局（条码 / 采集两套配置放在顶层）：只读不写，读到后搬进每一站 ----
        [XmlElement("Barcode")]
        public BarcodeJob LegacyBarcode { get; set; }
        [XmlElement("Csv")]
        public CsvJob LegacyCsv { get; set; }
        // 这两个方法让 XmlSerializer 不再把它们写回文件
        public bool ShouldSerializeLegacyBarcode() { return false; }
        public bool ShouldSerializeLegacyCsv() { return false; }

        /// <summary>本机所在的站号，对应 Stations 里某一项的 No</summary>
        public int CurrentStation { get; set; }
        /// <summary>
        /// 所有工位。每一站各自带一套条码打印配置（BarcodeConfig）和数据采集配置（CsvConfig），
        /// 所以一台电脑上可以把各站都配好，到现场只需切换“本机所在站”。
        /// </summary>
        public List<StationConfig> Stations { get; set; }
        /// <summary>界面语言：zh = 中文，en = 英文（界面上切换后自动保存）</summary>
        public string Language { get; set; }

        public AppConfig()
        {
            Plc = new PlcSettings();
            Printer = new PrinterConfig();
            CurrentStation = 1;
            Stations = new List<StationConfig>();
            Language = "zh";
        }

        /// <summary>当前站。找不到站号时退到第一站，再没有就给一个默认站，保证界面不空</summary>
        [XmlIgnore]
        public StationConfig Current
        {
            get
            {
                if (Stations == null) Stations = new List<StationConfig>();
                var s = Stations.Find(x => x.No == CurrentStation);
                if (s == null && Stations.Count > 0) s = Stations[0];
                if (s == null) { s = new StationConfig { No = 1 }; Stations.Add(s); }
                // 这里不创建 BarcodeConfig / CsvConfig：补齐和旧配置迁移统一在 EnsureStations 里做，
                // 否则会先给当前站塞一套空配置，旧配置就复制不到这一站了
                return s;
            }
        }

        /// <summary>当前站的条码打印配置（点位、字段、CSV 设置、标签模板）。代码里统一用这个，自动跟着“当前站”走</summary>
        [XmlIgnore]
        public BarcodeJob Barcode { get { return Current.BarcodeConfig; } }

        /// <summary>当前站的数据采集配置（握手点位、产品字段、CSV 设置）</summary>
        [XmlIgnore]
        public CsvJob Csv { get { return Current.CsvConfig; } }

        /// <summary>数据采集真正启用与否 = 当前站勾了采集 且 该站的 CSV 总开关开着</summary>
        [XmlIgnore]
        public bool CollectEnabled { get { return Current.Collect && Csv != null && Csv.Enabled; } }

        /// <summary>条码打印启用与否 = 当前站勾了条码（站点表那列是唯一开关）</summary>
        [XmlIgnore]
        public bool BarcodeEnabled { get { return Current.Barcode && Barcode != null; } }

        /// <summary>
        /// 站点表和每站的配置补齐：
        ///   ① 没有站点表（老配置）→ 按原来的两个总开关生成一站，行为和升级前一致；
        ///   ② 老配置把条码 / 采集两套放在顶层 → 复制给每一站（第一站用原对象，其余站深拷贝）；
        ///   ③ 某站缺配置 → 给一套默认。
        /// </summary>
        public void EnsureStations()
        {
            if (Stations == null) Stations = new List<StationConfig>();
            if (Stations.Count == 0)
            {
                Stations.Add(new StationConfig
                {
                    No = 1,
                    Name = "Station1",
                    Collect = LegacyCsv == null || LegacyCsv.Enabled,
                    Barcode = LegacyBarcode != null && LegacyBarcode.Enabled
                });
            }
            if (Stations.Find(x => x.No == CurrentStation) == null) CurrentStation = Stations[0].No;

            foreach (var s in Stations)
            {
                if (string.IsNullOrWhiteSpace(s.Name)) s.Name = "Station" + s.No;

                if (s.BarcodeConfig == null)
                    s.BarcodeConfig = LegacyBarcode != null ? Clone(LegacyBarcode) : new BarcodeJob();
                if (s.CsvConfig == null)
                    s.CsvConfig = LegacyCsv != null ? Clone(LegacyCsv) : new CsvJob();
            }

            // 旧布局已搬进各站，清掉引用，避免以后误用
            LegacyBarcode = null;
            LegacyCsv = null;
        }

        /// <summary>深拷贝一份配置（走 XML 往返，字段里所有类型都是可序列化的）</summary>
        private static T Clone<T>(T obj)
        {
            try
            {
                var ser = new XmlSerializer(typeof(T));
                using (var ms = new MemoryStream())
                {
                    ser.Serialize(ms, obj);
                    ms.Position = 0;
                    return (T)ser.Deserialize(ms);
                }
            }
            catch
            {
                return obj;   // 拷不动就共用原对象，总比没有强
            }
        }

        /// <summary>第一次运行时的示例配置（按现场实际点位改即可）</summary>
        public static AppConfig CreateDefault()
        {
            var cfg = new AppConfig();

            // 两个示例站：第一站只采集，第二站采集 + 条码打印。按现场增删改即可
            cfg.Stations = new List<StationConfig>
            {
                new StationConfig { No = 1, Name = "Station1", Collect = true,  Barcode = false },
                new StationConfig { No = 2, Name = "Station2", Collect = true,  Barcode = true  }
            };
            cfg.CurrentStation = 1;

            cfg.Barcode.Segments = new List<DataField>
            {
                new DataField { Name = "Prefix", Area = PlcArea.DB, DbNumber = 100, ByteOffset = 10, DataType = FieldType.String, Length = 8 },
                new DataField { Name = "Date", Area = PlcArea.DB, DbNumber = 100, ByteOffset = 20, DataType = FieldType.String, Length = 12 },
                new DataField { Name = "SerialNo",   Area = PlcArea.DB, DbNumber = 100, ByteOffset = 34, DataType = FieldType.String, Length = 10 }
            };

            // ------------------------------------------------------------------
            //  功能二（采集数据 → CSV）用现场 DB31「本地 MES」（CPU 1215C，非优化 DB）。
            //  下面的偏移就是博途里“偏移量”那一列的数字，现场核过之后原样抄过来即可。
            //     0.0  i_heart            Int     上位机 → PLC 心跳（0/1 取反）
            //     2.0  homestart_signal   Int     PLC → 上位机 启动信号
            //     4.0  homestart_result   Int     上位机 → PLC 启动完成
            //     6.0  Readsignal         Int     PLC → 上位机 采集请求（上位机采完清 0）
            //     8.0  Readfinish_Done    Int     上位机 → PLC 采集完成（暂不用）
            //    10.0  ReadError_add      Bool    上位机 → PLC 错误标志（出错写 true，清除写 false）
            //    12.0  产品名称   String[254]  占 12~267
            //   268.0  SN         String[254]  占 268~523
            //   524.0  电流值     Real
            //   528.0  电压值     Real
            //   532.0  流量值     Real
            //   536.0  内泄漏泄漏值   Real
            //   540.0  内泄漏压力值   Real
            //   544.0  外泄漏泄漏值   Real
            //   548.0  外泄漏压力值   Real
            //   552.0  OK/NG结果  Int
            //   554.0  HMI_MES屏蔽 Bool（HMI 侧用，不采集）
            // ------------------------------------------------------------------
            cfg.Csv.Handshake = new MeterHandshake
            {
                Heartbeat = new BitPoint { Name = "i_heart", Enabled = true, DbNumber = 31, ByteOffset = 0 },
                StartSignal = new BitPoint { Name = "homestart_signal", Enabled = true, DbNumber = 31, ByteOffset = 2 },
                StartResult = new BitPoint { Name = "homestart_result", Enabled = true, DbNumber = 31, ByteOffset = 4 },
                CollectSignal = new BitPoint { Name = "Readsignal", Enabled = true, DbNumber = 31, ByteOffset = 6 },
                CollectDone = new BitPoint { Name = "Readfinish_Done", Enabled = false, DbNumber = 31, ByteOffset = 8 },
                ErrorFlag = new BitPoint { Name = "ReadError_add", Enabled = true, DbNumber = 31, ByteOffset = 10 },
                HeartbeatIntervalMs = 1000,
                ErrorValueOnFail = true,       // 出错写 true
                ErrorValueOnOk = false      // 清除写 false
            };

            cfg.Csv.Fields = new List<DataField>
            {
                new DataField { Name = "Product name", Area = PlcArea.DB, DbNumber = 31, ByteOffset = 12,  DataType = FieldType.String, Length = 254 },
                new DataField { Name = "SN",           Area = PlcArea.DB, DbNumber = 31, ByteOffset = 268, DataType = FieldType.String, Length = 254 },
                new DataField { Name = "Current",      Area = PlcArea.DB, DbNumber = 31, ByteOffset = 524, DataType = FieldType.Real,   Length = 0, Unit = "mA", Factor = 1000 },
                new DataField { Name = "Voltage",      Area = PlcArea.DB, DbNumber = 31, ByteOffset = 528, DataType = FieldType.Real,   Length = 0, Unit = "V" },
                new DataField { Name = "Flow",         Area = PlcArea.DB, DbNumber = 31, ByteOffset = 532, DataType = FieldType.Real,   Length = 0, Unit = "kg/h" },
                new DataField { Name = "Internal Leak",   Area = PlcArea.DB, DbNumber = 31, ByteOffset = 536, DataType = FieldType.Real,   Length = 0, Unit = "ml/h" },
                new DataField { Name = "Internal Leak P", Area = PlcArea.DB, DbNumber = 31, ByteOffset = 540, DataType = FieldType.Real,   Length = 0, Unit = "bar" },
                new DataField { Name = "External Leak",   Area = PlcArea.DB, DbNumber = 31, ByteOffset = 544, DataType = FieldType.Real,   Length = 0, Unit = "ml/h" },
                new DataField { Name = "External Leak P", Area = PlcArea.DB, DbNumber = 31, ByteOffset = 548, DataType = FieldType.Real,   Length = 0, Unit = "bar" },
                new DataField { Name = "Accepted (1) / Rejected (0)",       Area = PlcArea.DB, DbNumber = 31, ByteOffset = 552, DataType = FieldType.Int,    Length = 0, Unit = "" }
            };

            // 第二站先复制第一站的配置，用户再按需改（第二站多了条码功能）
            cfg.Stations[1].BarcodeConfig = Clone(cfg.Stations[0].BarcodeConfig);
            cfg.Stations[1].CsvConfig = Clone(cfg.Stations[0].CsvConfig);

            return cfg;
        }

        /// <summary>配置读写出问题时的提示出口（主窗体挂日志用）</summary>
        public static Action<string> LoadWarning;

        private static void Warn(string message)
        {
            try { if (LoadWarning != null) LoadWarning(message); } catch { }
        }

        public static AppConfig LoadOrCreate(string path)
        {
            if (File.Exists(path))
            {
                AppConfig cfg = TryRead(path, false);

                // 读不动先别急着判死：ZPL 里夹了 NUL 之类的非法字符很常见，
                // 洗一遍再读，29 套标签和现场点位都能救回来
                bool repaired = false;
                if (cfg == null)
                {
                    cfg = TryRead(path, true);
                    repaired = cfg != null;
                }

                if (cfg != null)
                {
                    cfg.EnsureValid();

                    if (repaired) Warn(Lang.F("log.cfgRepaired", path));
                    // 只在文件损坏、被修复过时回写；正常加载不再自动改写用户的 config.xml
                    if (repaired)
                    {
                        try { cfg.Save(path); } catch { }
                    }
                    return cfg;
                }

                // 真的坏了：留底再回默认，别让文件悄悄消失
                try { File.Copy(path, path + ".broken-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), true); }
                catch { }
                Warn(Lang.F("log.cfgBroken", path));
            }

            var def = CreateDefault();
            def.EnsureValid();                  // 补齐默认标签模板等，别把空壳存进文件
            try { def.Save(path); } catch { }
            return def;
        }

        /// <summary>读配置。stripInvalid = true 时先把 XML 不允许的字符（NUL 等）清掉再反序列化。</summary>
        private static AppConfig TryRead(string path, bool stripInvalid)
        {
            try
            {
                var ser = new XmlSerializer(typeof(AppConfig));

                if (!stripInvalid)
                {
                    using (var fs = File.OpenRead(path))
                        return ser.Deserialize(fs) as AppConfig;
                }

                string text = File.ReadAllText(path);
                text = StripInvalidXmlChars(text);
                text = StripInvalidCharRefs(text);
                using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(text)))
                    return ser.Deserialize(ms) as AppConfig;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 去掉 XML 1.0 不认的字符。ZPL 文件（尤其 ETI 系列）末尾常有 0x00 补零，
        /// 原样存进 config.xml 会让下次启动整个配置都读不回来 —— 那才是“模板保存了又没了”的真凶。
        /// </summary>
        public static string StripInvalidXmlChars(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;

            int bad = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (IsInvalidXmlChar(c)) { bad++; break; }
            }
            if (bad == 0) return s;

            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
                if (!IsInvalidXmlChar(c)) sb.Append(c);
            return sb.ToString();
        }

        /// <summary>
        /// 清掉 &#x0; 这类字符引用。XmlSerializer 写 NUL 时会写成字符引用，
        /// 文件本身看着“天衣无缝”，但再读时 XML 解析器直接判死刑 —— 这也是必须防的一环。
        /// </summary>
        public static string StripInvalidCharRefs(string xml)
        {
            if (string.IsNullOrEmpty(xml) || xml.IndexOf("&#", StringComparison.Ordinal) < 0) return xml;

            return Regex.Replace(xml, @"&#(x[0-9a-fA-F]+|[0-9]+);", delegate(Match m)
            {
                string v = m.Groups[1].Value;
                int code;
                bool ok = v[0] == 'x' || v[0] == 'X'
                    ? int.TryParse(v.Substring(1), System.Globalization.NumberStyles.HexNumber, null, out code)
                    : int.TryParse(v, out code);

                if (!ok) return m.Value;
                if (code < 0x20 && code != 9 && code != 10 && code != 13) return "";
                if (code == 0xFFFE || code == 0xFFFF) return "";
                return m.Value;
            });
        }

        private static bool IsInvalidXmlChar(char c)
        {
            if (c == '\t' || c == '\n' || c == '\r') return false;
            if (c < 0x20) return true;
            if (c == 0xFFFE || c == 0xFFFF) return true;
            return false;
        }

        private static void NormalizeLength(DataField f)
        {
            if (f == null) return;
            if (f.DataType != FieldType.String && f.DataType != FieldType.Ascii) f.Length = 0;
        }

        /// <summary>统一换行符。XML 读回来后换行会变成 \n，WinForm 的文本框和 ZPL 都需要 \r\n</summary>
        public static string NormalizeNewLines(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n");
        }

        public void Save(string path)
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            Sanitize();

            var ser = new XmlSerializer(typeof(AppConfig));
            string tmp = path + ".tmp";

            // 先写临时文件：万一序列化中途出错，原配置还在，不会被写成半截
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write))
            {
                ser.Serialize(fs, this);
            }

            if (File.Exists(path)) File.Replace(tmp, path, null);
            else File.Move(tmp, path);
        }

        /// <summary>把会写进 XML 的文本字段统一洗一遍，避免一个 NUL 把整份配置废掉（每一站都要洗）</summary>
        private void Sanitize()
        {
            EnsureStations();
            int cur = CurrentStation;
            foreach (var s in Stations)
            {
                CurrentStation = s.No;
                SanitizeStation();
            }
            CurrentStation = cur;
        }

        private void SanitizeStation()
        {
            if (Barcode != null)
            {
                Barcode.ZplTemplate = StripInvalidXmlChars(Barcode.ZplTemplate);
                Barcode.ActiveTemplate = StripInvalidXmlChars(Barcode.ActiveTemplate);
                Barcode.LastTemplateDir = StripInvalidXmlChars(Barcode.LastTemplateDir);

                if (Barcode.Templates != null)
                {
                    foreach (var t in Barcode.Templates)
                    {
                        if (t == null) continue;
                        t.Name = StripInvalidXmlChars(t.Name);
                        t.StoredName = StripInvalidXmlChars(t.StoredName);
                        t.Zpl = StripInvalidXmlChars(t.Zpl);

                        if (t.Fields != null)
                            foreach (var f in t.Fields)
                            {
                                if (f == null) continue;
                                f.Text = StripInvalidXmlChars(f.Text);
                            }
                    }
                }

                if (Barcode.Segments != null)
                    foreach (var f in Barcode.Segments)
                    {
                        if (f == null) continue;
                        f.Name = StripInvalidXmlChars(f.Name);
                        f.Unit = StripInvalidXmlChars(f.Unit);
                    }
            }

            if (Csv != null)
            {
                Csv.CsvDirectory = StripInvalidXmlChars(Csv.CsvDirectory);
                Csv.FileNamePattern = StripInvalidXmlChars(Csv.FileNamePattern);
                if (!string.IsNullOrWhiteSpace(Csv.FileNamePattern)) Csv.FileNamePattern = NormalizeExcelFileName(Csv.FileNamePattern);

                if (Csv.Fields != null)
                    foreach (var f in Csv.Fields)
                    {
                        if (f == null) continue;
                        f.Name = StripInvalidXmlChars(f.Name);
                        f.Unit = StripInvalidXmlChars(f.Unit);
                    }

                if (Csv.QuantityField != null)
                {
                    Csv.QuantityField.Name = StripInvalidXmlChars(Csv.QuantityField.Name);
                    Csv.QuantityField.Unit = StripInvalidXmlChars(Csv.QuantityField.Unit);
                }
                if (Csv.SnFields != null)
                    foreach (var f in Csv.SnFields)
                    {
                        if (f == null) continue;
                        f.Name = StripInvalidXmlChars(f.Name);
                        f.Unit = StripInvalidXmlChars(f.Unit);
                    }
            }
        }

        public void EnsureValid()
        {
            if (Plc == null) Plc = new PlcSettings();
            if (Printer == null) Printer = new PrinterConfig();
            if (string.IsNullOrWhiteSpace(Language)) Language = "zh";
            EnsureStations();

            // 每一站的配置各自补齐；补的时候把 CurrentStation 指到那一站，Barcode / Csv 属性就会落到它身上
            int cur = CurrentStation;
            foreach (var s in Stations)
            {
                CurrentStation = s.No;
                EnsureStationValid();
            }
            CurrentStation = cur;

            if (Plc.PollIntervalMs < 20) Plc.PollIntervalMs = 20;
            if (Plc.ReconnectIntervalMs < 500) Plc.ReconnectIntervalMs = 500;
            if (Plc.ConnectTimeoutMs < 300 || Plc.ConnectTimeoutMs > 10000) Plc.ConnectTimeoutMs = 1500;
            if (Printer.Port <= 0 || Printer.Port > 65535) Printer.Port = 9100;
            if (Printer.TimeoutMs <= 0) Printer.TimeoutMs = 3000;
        }

        /// <summary>
        /// 条码握手点位补齐：老配置从 Request/Busy/Done/ResultWord 四个角色迁到六个角色，
        /// 额外点位里借名放的角色认领回来，缺的角色补默认 DB100 点位。
        /// </summary>
        private static void EnsureBarcodeHandshake(MeterHandshake bhs)
        {
            // 老配置迁移：条码握手从 Request/Busy/Done/ResultWord 四个角色
            // 改成和采集一样的六个角色。优先用新角色已有的值（新配置），
            // 否则从旧的四个节点搬过来，保住现场已经配好的点位。
            if (bhs.LegacyRequest != null || bhs.LegacyBusy != null || bhs.LegacyDone != null || bhs.LegacyResultWord != null)
            {
                // 现场曾把四个旧槽位“改名”成采集角色名来借用，所以按名字匹配新角色最可靠；
                // 名字对不上的（还是 Request/Busy 等默认名）再按槽位顺序兜底。
                var legacy = new List<BitPoint> { bhs.LegacyRequest, bhs.LegacyBusy, bhs.LegacyDone, bhs.LegacyResultWord };
                foreach (var lp in legacy)
                {
                    if (lp == null) continue;
                    string n = (lp.Name ?? "").Trim().ToLowerInvariant();
                    if (n == "i_heart" && bhs.Heartbeat == null) bhs.Heartbeat = lp;
                    else if (n == "homestart_signal" && bhs.StartSignal == null) bhs.StartSignal = lp;
                    else if (n == "homestart_result" && bhs.StartResult == null) bhs.StartResult = lp;
                    else if (n == "readsignal" && bhs.CollectSignal == null) bhs.CollectSignal = lp;
                    else if (n == "readfinish_done" && bhs.CollectDone == null) bhs.CollectDone = lp;
                    else if (n == "readerror_add" && bhs.ErrorFlag == null) bhs.ErrorFlag = lp;
                }
                // 名字没匹配上的默认名槽位：Request→CollectSignal（老逻辑的请求位），其余丢弃
                if (bhs.CollectSignal == null && bhs.LegacyRequest != null) bhs.CollectSignal = bhs.LegacyRequest;
                bhs.LegacyRequest = bhs.LegacyBusy = bhs.LegacyDone = bhs.LegacyResultWord = null;
            }

            // 旧配置没有额外点位列表：补空表，避免界面绑定时空引用
            if (bhs.ExtraPoints == null) bhs.ExtraPoints = new List<BitPoint>();
            bhs.ExtraPoints.RemoveAll(p => p == null);

            // 现场曾把缺失的角色（如 Readfinish_Done / ReadError_add）加在额外行里：
            // 若对应角色还没有点位，就从额外点位认领过来，认领后从额外列表移除。
            for (int i = bhs.ExtraPoints.Count - 1; i >= 0; i--)
            {
                var ep = bhs.ExtraPoints[i];
                string n = (ep.Name ?? "").Trim().ToLowerInvariant();
                BitPoint slot = null;
                if (n == "i_heart" && bhs.Heartbeat == null) slot = bhs.Heartbeat = ep;
                else if (n == "homestart_signal" && bhs.StartSignal == null) slot = bhs.StartSignal = ep;
                else if (n == "homestart_result" && bhs.StartResult == null) slot = bhs.StartResult = ep;
                else if (n == "readsignal" && bhs.CollectSignal == null) slot = bhs.CollectSignal = ep;
                else if (n == "readfinish_done" && bhs.CollectDone == null) slot = bhs.CollectDone = ep;
                else if (n == "readerror_add" && bhs.ErrorFlag == null) slot = bhs.ErrorFlag = ep;
                else if ((n == "labels" || n == "labelname" || n == "label_name") && bhs.LabelName == null)
                    slot = bhs.LabelName = ep;
                if (slot != null) bhs.ExtraPoints.RemoveAt(i);
            }
            foreach (var p in bhs.ExtraPoints) if (p.DbNumber <= 0) p.DbNumber = 100;

            if (bhs.Heartbeat == null) bhs.Heartbeat = new BitPoint { Name = "i_heart", DbNumber = 100, ByteOffset = 0 };
            if (bhs.StartSignal == null) bhs.StartSignal = new BitPoint { Name = "homestart_signal", DbNumber = 100, ByteOffset = 2 };
            if (bhs.StartResult == null) bhs.StartResult = new BitPoint { Name = "homestart_result", DbNumber = 100, ByteOffset = 4 };
            if (bhs.CollectSignal == null) bhs.CollectSignal = new BitPoint { Name = "Readsignal", DbNumber = 100, ByteOffset = 6 };
            if (bhs.CollectDone == null) bhs.CollectDone = new BitPoint { Name = "Readfinish_Done", Enabled = false, DbNumber = 100, ByteOffset = 8 };
            if (bhs.ErrorFlag == null) bhs.ErrorFlag = new BitPoint { Name = "ReadError_add", DbNumber = 100, ByteOffset = 10 };
            // Labels：条码打印专用的“标签模板名称”信号，默认不启用；现场不配它就用当前设置的模板
            if (bhs.LabelName == null) bhs.LabelName = new BitPoint { Name = "Labels", Enabled = false, DbNumber = 100, ByteOffset = 12 };
            FillPointName(bhs.LabelName, "Labels");
            if (bhs.HeartbeatIntervalMs < 0) bhs.HeartbeatIntervalMs = 1000;
            foreach (var p in bhs.ToBarcodeList()) if (p.DbNumber <= 0) p.DbNumber = 100;
        }

        /// <summary>采集握手点位补齐：缺的角色补默认 DB31 点位，额外点位补空表并修正 DB 号</summary>
        private static void EnsureCollectHandshake(MeterHandshake hs)
        {
            // 旧版本配置里存的是 Request/Busy/Done/ResultWord，读进来会缺字段，这里补齐
            if (hs.Heartbeat == null) hs.Heartbeat = new BitPoint { Name = "i_heart", DbNumber = 31, ByteOffset = 0 };
            if (hs.StartSignal == null) hs.StartSignal = new BitPoint { Name = "homestart_signal", DbNumber = 31, ByteOffset = 2 };
            if (hs.StartResult == null) hs.StartResult = new BitPoint { Name = "homestart_result", DbNumber = 31, ByteOffset = 4 };
            if (hs.CollectSignal == null) hs.CollectSignal = new BitPoint { Name = "Readsignal", DbNumber = 31, ByteOffset = 6 };
            if (hs.CollectDone == null) hs.CollectDone = new BitPoint { Name = "Readfinish_Done", Enabled = false, DbNumber = 31, ByteOffset = 8 };
            if (hs.ErrorFlag == null) hs.ErrorFlag = new BitPoint { Name = "ReadError_add", DbNumber = 31, ByteOffset = 10 };
            if (hs.HeartbeatIntervalMs < 0) hs.HeartbeatIntervalMs = 1000;

            // 旧配置文件里这几个点位没有 DB 号（或本来就是空），统一补成现场 DB31
            foreach (var p in hs.ToList())
                if (p.DbNumber <= 0) p.DbNumber = 31;
            // 额外点位同理：旧配置没有这个列表就补空表
            if (hs.ExtraPoints == null) hs.ExtraPoints = new List<BitPoint>();
            hs.ExtraPoints.RemoveAll(p => p == null);
            foreach (var p in hs.ExtraPoints) if (p.DbNumber <= 0) p.DbNumber = 31;
        }

        /// <summary>当前站的条码 / 采集配置补齐（缺的给默认值，旧的做迁移）</summary>
        private void EnsureStationValid()
        {
            if (Barcode.Handshake == null) Barcode.Handshake = new MeterHandshake();
            if (Csv.Handshake == null) Csv.Handshake = new MeterHandshake();
            if (Barcode.Segments == null) Barcode.Segments = new List<DataField>();
            if (Csv.Fields == null) Csv.Fields = new List<DataField>();

            // 长度只对 String / Ascii 有意义，其它类型清 0，界面上不至于让人误会
            // 字段名、类型、长度、点位都按配置文件原样保留，不在这里“修正”。
            // 旧配置里没有 <Unit>，补成空串，界面上表格才不会出现空引用
            foreach (var f in Barcode.Segments) if (f != null && f.Unit == null) f.Unit = "";
            foreach (var f in Csv.Fields) if (f != null && f.Unit == null) f.Unit = "";

            // 旧配置里没有 <Factor>，反序列化会是 0；0 或负数一律按 1 处理，否则整列数据全变 0
            foreach (var f in Barcode.Segments) if (f != null && f.Factor <= 0) f.Factor = 1;
            foreach (var f in Csv.Fields) if (f != null && f.Factor <= 0) f.Factor = 1;

            // 第二站专用字段：数量点位 + 4 行 SN 点位。第一站不创建，避免给第一站配置平白多出节点。
            if (Current != null && Current.No == 2)
            {
                if (Csv.QuantityField == null)
                {
                    Csv.QuantityField = new DataField
                    {
                        Name = "Quantity", Unit = "", Enabled = true, Area = PlcArea.DB,
                        DbNumber = 100, ByteOffset = 0, DataType = FieldType.Int,
                        Length = 2, BitOffset = 0, Factor = 1
                    };
                }
                else
                {
                    // 表格里“条码名称”列直接显示字段名：产品数量统一显示英文 Quantity（兼容旧配置里的中文默认名）
                    if (string.IsNullOrWhiteSpace(Csv.QuantityField.Name)
                        || string.Equals(Csv.QuantityField.Name.Trim(), "产品数量", StringComparison.Ordinal))
                        Csv.QuantityField.Name = "Quantity";
                    if (Csv.QuantityField.Unit == null) Csv.QuantityField.Unit = "";
                    if (Csv.QuantityField.Factor <= 0) Csv.QuantityField.Factor = 1;
                }

                if (Csv.SnFields == null) Csv.SnFields = new List<DataField>();
                Csv.SnFields.RemoveAll(f => f == null);
                // 第二站 SN 点位必须由用户在【数据采集】表格里填写：
                // 这里只补空行占位（不沿用条码打印字段，也不写默认 DB/地址），未填写的行默认不启用。
                while (Csv.SnFields.Count < 4)
                {
                    int no = Csv.SnFields.Count + 1;
                    Csv.SnFields.Add(new DataField
                    {
                        Name = "SN" + no, Unit = "", Enabled = false, Area = PlcArea.DB,
                        DbNumber = 0, ByteOffset = 0, DataType = FieldType.String,
                        Length = 254, BitOffset = 0, Factor = 1
                    });
                }
                if (Csv.SnFields.Count > 4) Csv.SnFields.RemoveRange(4, Csv.SnFields.Count - 4);
                for (int i = 0; i < Csv.SnFields.Count; i++)
                {
                    var f = Csv.SnFields[i];
                    if (string.IsNullOrWhiteSpace(f.Name)) f.Name = "SN" + (i + 1);
                    if (f.Unit == null) f.Unit = "";
                    if (f.Factor <= 0) f.Factor = 1;
                }
            }

            EnsureBarcodeHandshake(Barcode.Handshake);

            EnsureCollectHandshake(Csv.Handshake);

            if (string.IsNullOrWhiteSpace(Barcode.ZplTemplate)) Barcode.ZplTemplate = DefaultZpl;

            // Enabled 只是旧配置的兼容字段，不再当开关用：始终跟随站点表的能力列
            if (Barcode != null) Barcode.Enabled = Current.Barcode;

            // 旧配置没有模板库：用 ZplTemplate 生成一套“默认标签”，行为与原来完全一致
            if (Barcode.Templates == null) Barcode.Templates = new List<LabelTemplate>();
            Barcode.Templates.RemoveAll(t => t == null);
            if (Barcode.Templates.Count == 0)
            {
                Barcode.Templates.Add(new LabelTemplate
                {
                    Name = "Default",
                    Mode = LabelMode.Inline,
                    Zpl = Barcode.ZplTemplate,
                    Fields = new List<LabelField>()
                });
            }
            foreach (var t in Barcode.Templates)
            {
                if (string.IsNullOrWhiteSpace(t.Name)) t.Name = "Template";
                if (t.Fields == null) t.Fields = new List<LabelField>();
                t.Fields.RemoveAll(f => f == null || f.Number <= 0);
                // 旧版“完整条码”（多字段拼接）已取消：迁移成条码字段留空，
                // 界面里重新选具体字段；未选字段时打印前校验会拦下来，不会打出拼接值。
                foreach (var f in t.Fields)
                {
                    if (f.Source == LabelSource.Barcode)
                    {
                        f.Source = LabelSource.Segment;
                        f.SegmentName = "";
                    }
                }
                if (t.Mode == LabelMode.Stored && string.IsNullOrWhiteSpace(t.Zpl)) t.Zpl = "";
            }
            if (Barcode.LastTemplateDir == null) Barcode.LastTemplateDir = "";
            if (string.IsNullOrWhiteSpace(Barcode.ActiveTemplate) || Barcode.ActiveLabel == null)
                Barcode.ActiveTemplate = Barcode.Templates[0].Name;            Barcode.ZplTemplate = NormalizeNewLines(Barcode.ZplTemplate);
            if (Barcode.Copies < 1) Barcode.Copies = 1;

            if (string.IsNullOrWhiteSpace(Csv.FileNamePattern)) Csv.FileNamePattern = "ProductData_{yyyy}{MM}{dd}.xlsx";
            else Csv.FileNamePattern = NormalizeExcelFileName(Csv.FileNamePattern);
            if (string.IsNullOrWhiteSpace(Csv.CsvDirectory)) Csv.CsvDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

            // 只统一握手信号名；产品字段 / 条码字段一律按配置文件原样读取，不做任何改名、改点位、补字段
            NormalizeHandshakeNames();
        }

        /// <summary>
        /// 握手点位的名称以配置文件为准，用户在设置页里改过的名字不会被覆盖；
        /// 这里只给空名称补上默认英文名。
        /// </summary>
        private void NormalizeHandshakeNames()
        {
            var hs = Csv != null ? Csv.Handshake : null;
            if (hs == null) return;

            FillPointName(hs.Heartbeat, "i_heart");
            FillPointName(hs.StartSignal, "homestart_signal");
            FillPointName(hs.StartResult, "homestart_result");
            FillPointName(hs.CollectSignal, "Readsignal");
            FillPointName(hs.CollectDone, "Readfinish_Done");
            FillPointName(hs.ErrorFlag, "ReadError_add");
        }

        private static void FillPointName(BitPoint p, string name)
        {
            if (p != null && string.IsNullOrWhiteSpace(p.Name)) p.Name = name;
        }

        /// <summary>数据文件名统一为 Excel(.xlsx)：旧配置里的 .csv / .xls 后缀自动换掉，没写后缀就补上</summary>
        private static string NormalizeExcelFileName(string pattern)
        {
            string p = (pattern ?? "").Trim();
            if (p.Length == 0) return "ProductData_{yyyy}{MM}{dd}.xlsx";
            if (p.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) return p;
            if (p.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ||
                p.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
                return p.Substring(0, p.Length - 4) + ".xlsx";
            return p + ".xlsx";
        }
    }
}
