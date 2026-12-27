using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace PlcZebraTool
{
    /// <summary>
    /// 独立的设置窗口：PLC 连接参数、打印机、条码数据段、产品数据字段、ZPL 模板、CSV 保存、调试工具。
    /// 界面布局在 SettingsForm.Designer.cs（VS 设计器里直接拖），这里只放逻辑。
    ///
    /// 和主窗体的关系很简单：
    ///   配置对象是同一个实例（主窗体传进来），保存时写 config.xml 并通知主窗体刷新运行页；
    ///   窗口是非模态的，开着设置也能回主窗体点【连接】或看日志。
    /// </summary>
    public partial class SettingsForm : Form
    {
        private readonly MainForm _owner;
        private AppConfig _config;
        private bool _applyingLang;
        private bool _syncingSim;      // 强制同步模拟勾选框时抑制事件，避免反向写回 worker
        private BindingList<DataField> _segments;
        private BindingList<DataField> _fields;
        private BindingList<DataField> _snFields;
        private BindingList<StationConfig> _stations;
        private bool _syncingStation;

        // 握手表的“额外”哨兵值：显示文字随语言切换，但比较时统一从这里取
        private static string ExtraRoleLabel { get { return Lang.T("hs.extraRole"); } }

        public SettingsForm(MainForm owner)
        {
            _owner = owner;
            _config = owner.Config;

            InitializeComponent();
            this.FormClosed += delegate { ForceSimOff(); };   // 关掉窗口就退出模拟，避免主界面残留“模拟中”

            InitEnumColumns();
            LoadConfigToUi();
            ApplyLanguage();
            StyleButtons();
            SetSimPanel(false);          // 调试页默认不挂载，界面只有三个配置页
            _tabs.SelectedIndex = 0;
            UpdateSimButtons();
        }

        // ======================================================================
        //  给主窗体用的两个入口
        // ======================================================================

        /// <summary>主窗体切中英文时调用</summary>
        public void ApplyLang()
        {
            ApplyLanguage();
        }

        /// <summary>把界面上还没保存的改动写进内存配置（不写文件），主窗体连接 / 手动操作前会调一次</summary>
        private int _prnState;              // 打印机自检结果：0 未测 / 1 通过 / 2 失败
        private string _prnDetail = "";

        public void CommitToModel()
        {
            CommitUiToModel();
        }

        /// <summary>
        /// 把界面上的改动写回配置对象。改之前让后台轮询先把当前这一轮跑完（最多等 2 秒），
        /// 避免 worker 正在读字段列表 / 握手点位时配置被改到一半。
        /// </summary>
        private void CommitUiToModel()
        {
            var worker = _owner != null ? _owner.Worker : null;
            if (worker != null) worker.RunExclusive(ApplyUiToConfig);
            else ApplyUiToConfig();
        }

        // ======================================================================
        //  配置 ←→ 界面
        // ======================================================================

        private void InitEnumColumns()
        {
            _colSegArea.DataSource = Enum.GetValues(typeof(PlcArea));
            _colSegType.DataSource = Enum.GetValues(typeof(FieldType));
            _colSegHsArea.DataSource = Enum.GetValues(typeof(PlcArea));
            _colFldArea.DataSource = Enum.GetValues(typeof(PlcArea));
            _colFldType.DataSource = Enum.GetValues(typeof(FieldType));
            _colCsvHsArea.DataSource = Enum.GetValues(typeof(PlcArea));
            _colSnArea.DataSource = Enum.GetValues(typeof(PlcArea));
            _colSnType.DataSource = Enum.GetValues(typeof(FieldType));
        }

        /// <summary>
        /// 第二站：把“产品数量”和 4 条条码行合并到同一张表里，数量固定占第 1 行。
        /// 表格绑定 DataField 列表，列名直接显示 DataField.Name（Quantity / SN1~SN4）。
        /// </summary>
        private void LoadSnGridFromConfig()
        {
            var list = new List<DataField>();
            if (_config != null && _config.Current != null && _config.Current.No == 2)
            {
                var q = _config.Csv.QuantityField;
                if (q == null)
                {
                    q = new DataField
                    {
                        Name = "Quantity", Unit = "", Enabled = true, Area = PlcArea.DB,
                        DbNumber = 100, ByteOffset = 0, DataType = FieldType.Int,
                        Length = 2, BitOffset = 0, Factor = 1
                    };
                    _config.Csv.QuantityField = q;
                }
                if (string.IsNullOrWhiteSpace(q.Name) || string.Equals(q.Name.Trim(), "产品数量", StringComparison.Ordinal))
                    q.Name = "Quantity";
                list.Add(q);

                var sns = new List<DataField>();
                if (_config.Csv.SnFields != null)
                    foreach (var f in _config.Csv.SnFields) if (f != null) sns.Add(f);
                while (sns.Count < 4)
                {
                    int no = sns.Count + 1;
                    // SN 点位必须从数据采集表格里填写：这里只建未启用的空占位行，不套用条码打印或默认地址
                    sns.Add(new DataField
                    {
                        Name = "SN" + no, Unit = "", Enabled = false, Area = PlcArea.DB,
                        DbNumber = 0, ByteOffset = 0, DataType = FieldType.String,
                        Length = 254, BitOffset = 0, Factor = 1
                    });
                }
                if (sns.Count > 4) sns.RemoveRange(4, sns.Count - 4);
                _config.Csv.SnFields = sns;
                list.AddRange(sns);
            }
            else if (_config != null && _config.Csv != null && _config.Csv.SnFields != null)
            {
                foreach (var f in _config.Csv.SnFields) if (f != null) list.Add(f);
            }

            _snFields = new BindingList<DataField>(list);
            _gridSnPoints.DataSource = _snFields;
        }

        private void LoadConfigToUi()
        {
            _txtIp.Text = _config.Plc.Ip;
            SetNum(_numRack, _config.Plc.Rack);
            SetNum(_numSlot, _config.Plc.Slot);
            _cboCpu.SelectedItem = _config.Plc.CpuType;
            if (_cboCpu.SelectedIndex < 0 && _cboCpu.Items.Count > 0) _cboCpu.SelectedIndex = 0;
            _chkAutoConnect.Checked = _config.Plc.AutoConnect;

            _cboPrintMode.SelectedIndex = _config.Printer.Mode == PrinterMode.Network ? 1 : 0;
            SetNum(_numPort, _config.Printer.Port <= 0 ? 9100 : _config.Printer.Port);
            _cboPrinter.Text = _config.Printer.Mode == PrinterMode.Network
                ? _config.Printer.Ip
                : _config.Printer.PrinterName;
            RefreshPrinterList();

            // 条码启用只看站点表的"条码打印"列，这里没有独立开关
            _txtCsvDir.Text = _config.Csv.CsvDirectory;
            _txtCsvName.Text = _config.Csv.FileNamePattern;
            _chkAppend.Checked = _config.Csv.Append;
            _chkHeader.Checked = _config.Csv.IncludeHeader;

            _segments = new BindingList<DataField>(_config.Barcode.Segments);
            _gridSegments.DataSource = _segments;

            _fields = new BindingList<DataField>(_config.Csv.Fields);
            _gridFields.DataSource = _fields;

            LoadSnGridFromConfig();

            LoadStations();

            BindHandshakeGrid(_gridSegHs, _config.Barcode.Handshake.ToBarcodeList(), _config.Barcode.Handshake.ExtraPoints,
                SegHandshakeNames, SegHandshakeNames);
            BindHandshakeGrid(_gridCsvHs, _config.Csv.Handshake.ToList(), _config.Csv.Handshake.ExtraPoints,
                CsvHandshakeNames, CsvHandshakeNames);

            // 心跳开关由握手信号页 i_heart 行的“启用”决定；这里只加载轮询间隔
            SetNum(_numHeartInt, _config.Csv.Handshake.HeartbeatIntervalMs);

            ApplyStationCapability();
            ApplyCollectStationUi();
        }

        private void ApplyUiToConfig()
        {
            _gridSegments.EndEdit();
            _gridFields.EndEdit();
            _gridSnPoints.EndEdit();
            _gridSegHs.EndEdit();
            _gridCsvHs.EndEdit();
            _gridStations.EndEdit();

            // 表格在界面里是 BindingList 拷贝（不是配置里的原列表）：新增 / 删除 / 排序必须写回配置，
            // 否则保存后一重开就丢。写回的是新列表对象，后台轮询正在用的旧列表不受影响。
            if (_stations != null) _config.Stations = _stations.ToList();
            if (_segments != null) _config.Barcode.Segments = _segments.ToList();
            if (_fields != null) _config.Csv.Fields = _fields.ToList();
            if (_config.Current != null && _config.Current.No == 2 && _snFields != null && _snFields.Count > 0)
            {
                _config.Csv.QuantityField = _snFields[0];
                _config.Csv.SnFields = _snFields.Skip(1).ToList();
            }
            _config.EnsureValid();   // 新加的站补齐默认配置，避免后台轮询读到空对象

            var segExtra = _config.Barcode.Handshake.ExtraPoints;
            WriteBackHandshake(_gridSegHs, _config.Barcode.Handshake.ToBarcodeList(), SegHandshakeNames, ref segExtra);
            _config.Barcode.Handshake.ExtraPoints = segExtra;
            var csvExtra = _config.Csv.Handshake.ExtraPoints;
            WriteBackHandshake(_gridCsvHs, _config.Csv.Handshake.ToList(), CsvHandshakeNames, ref csvExtra);
            _config.Csv.Handshake.ExtraPoints = csvExtra;

            // 注意：这里不改 CurrentStation。切换站在下拉事件里做（先把当前站的改动写回，再换站、再重载界面）

            _config.Plc.Ip = _txtIp.Text.Trim();
            _config.Plc.Rack = (int)_numRack.Value;
            _config.Plc.Slot = (int)_numSlot.Value;
            _config.Plc.CpuType = Convert.ToString(_cboCpu.SelectedItem ?? "S71200");
            _config.Plc.AutoConnect = _chkAutoConnect.Checked;

            _config.Printer.Mode = _cboPrintMode.SelectedIndex == 1 ? PrinterMode.Network : PrinterMode.Driver;
            if (_config.Printer.Mode == PrinterMode.Network) _config.Printer.Ip = _cboPrinter.Text.Trim();
            else _config.Printer.PrinterName = _cboPrinter.Text.Trim();
            _config.Printer.Port = (int)_numPort.Value;

            _config.Csv.CsvDirectory = _txtCsvDir.Text.Trim();
            _config.Csv.FileNamePattern = _txtCsvName.Text.Trim();
            _config.Csv.Append = _chkAppend.Checked;
            _config.Csv.IncludeHeader = _chkHeader.Checked;

            // 心跳 Enabled 由握手表 i_heart 行写回，此处只写间隔
            _config.Csv.Handshake.HeartbeatIntervalMs = (int)_numHeartInt.Value;

            _config.Language = Lang.Code;
        }

        private static void SetNum(NumericUpDown n, int value)
        {
            if (value < n.Minimum) value = (int)n.Minimum;
            if (value > n.Maximum) value = (int)n.Maximum;
            n.Value = value;
        }

        /// <summary>
        /// 条码握手角色：6 个公共角色 + Labels（Labels 信号里的标签模板名称），
        /// 顺序必须与 MeterHandshake.ToBarcodeList() 一致，写回时按这个顺序映射属性。
        /// </summary>
        private static readonly string[] SegHandshakeNames =
        {
            "i_heart", "homestart_signal", "homestart_result",
            "Readsignal", "Readfinish_Done", "ReadError_add", "Labels"
        };

        /// <summary>采集握手（DB31）六个信号的默认英文名，顺序与 MeterHandshake 的属性顺序一致</summary>
        private static readonly string[] CsvHandshakeNames =
        {
            "i_heart", "homestart_signal", "homestart_result",
            "Readsignal", "Readfinish_Done", "ReadError_add"
        };

        /// <summary>握手表的显示行：角色绑定 + 名称和点位都可改，由 WriteBackHandshake 写回配置</summary>
        internal sealed class HandshakeRow
        {
            /// <summary>绑定的代码角色（如 i_heart / Readsignal）；空 = 额外点位，只保存不参与逻辑</summary>
            public string Role { get; set; }
            public string Name { get; set; }
            public bool Enabled { get; set; }
            public PlcArea Area { get; set; }
            public int DbNumber { get; set; }
            public int ByteOffset { get; set; }
            public int BitOffset { get; set; }
        }

        private static HandshakeRow MakeRow(string role, BitPoint p, string defaultName)
        {
            string name = p.Name != null ? p.Name.Trim() : "";
            return new HandshakeRow
            {
                Role = string.IsNullOrEmpty(role) ? ExtraRoleLabel : role,
                Name = name.Length > 0 ? name : defaultName,
                Enabled = p.Enabled,
                Area = p.Area,
                DbNumber = p.DbNumber,
                ByteOffset = p.ByteOffset,
                BitOffset = p.BitOffset
            };
        }

        /// <summary>
        /// 绑定握手点位表。前 N 行是代码固定角色（roleNames），后面是额外点位（Role 为空）。
        /// 角色 / 名称 / 启用 / 区域 / DB 号 / 字节 / 位都可改，改完点【保存配置】。
        /// </summary>
        private static void BindHandshakeGrid(DataGridView grid, IList<BitPoint> points,
            IList<BitPoint> extra, string[] roleNames, string[] displayNames)
        {
            var rows = new List<HandshakeRow>();
            for (int i = 0; i < points.Count; i++)
                rows.Add(MakeRow(i < roleNames.Length ? roleNames[i] : "", points[i],
                    i < displayNames.Length ? displayNames[i] : ""));
            if (extra != null)
                foreach (BitPoint p in extra)
                    rows.Add(MakeRow("", p, Lang.T("hs.customName")));

            // 角色列给固定角色 + "（额外）"两个下拉选项；其余列开放可配
            grid.ReadOnly = false;
            var roleCol = grid.Columns["_colSegHsRole"] ?? grid.Columns["_colCsvHsRole"];
            if (roleCol is DataGridViewComboBoxColumn)
            {
                var cb = (DataGridViewComboBoxColumn)roleCol;
                cb.Items.Clear();
                cb.Items.Add(ExtraRoleLabel);
                foreach (string rn in roleNames)
                    if (!cb.Items.Contains(rn)) cb.Items.Add(rn);
            }
            foreach (DataGridViewColumn col in grid.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            grid.DataSource = new BindingList<HandshakeRow>(rows);
        }

        /// <summary>
        /// 把握手表写回配置：带固定角色的行写回对应属性；Role 为空的行收进 extra（只保存不参与逻辑）。
        /// </summary>
        private static void WriteBackHandshake(DataGridView grid, IList<BitPoint> points,
            string[] roleNames, ref List<BitPoint> extra)
        {
            var rows = grid.DataSource as BindingList<HandshakeRow>;
            if (rows == null) return;

            var fixedByName = new Dictionary<string, BitPoint>();
            for (int i = 0; i < points.Count && i < roleNames.Length; i++)
                fixedByName[roleNames[i]] = points[i];

            var extras = new List<BitPoint>();
            foreach (HandshakeRow r in rows)
            {
                string role = r.Role != null ? r.Role.Trim() : "";
                if (role == ExtraRoleLabel) role = "";
                string name = r.Name != null ? r.Name.Trim() : "";
                BitPoint target = null;
                if (role.Length > 0 && fixedByName.ContainsKey(role))
                    target = fixedByName[role];   // 绑定到固定角色 → 写回该属性
                else
                {
                    target = new BitPoint();       // 额外点位 → 存进 extra
                    extras.Add(target);
                }

                target.Name = name.Length > 0 ? name : (target.Name ?? "");
                target.Enabled = r.Enabled;
                target.Area = r.Area;
                target.DbNumber = r.DbNumber;
                target.ByteOffset = r.ByteOffset;
                target.BitOffset = r.BitOffset;
            }
            extra = extras;
        }

        /// <summary>握手表新增一行：默认未绑定角色（额外点位），给一套安全默认值</summary>
        private static void AddHandshakeRow(DataGridView grid)
        {
            var rows = grid.DataSource as BindingList<HandshakeRow>;
            if (rows == null) return;
            rows.Add(new HandshakeRow
            {
                Role = ExtraRoleLabel,
                Name = Lang.T("hs.customName"),
                Enabled = true,
                Area = PlcArea.DB,
                DbNumber = 31,
                ByteOffset = 0,
                BitOffset = 0
            });
        }

        /// <summary>握手表删除选中行：固定角色行（前 N 行，Role 非空）不允许删，避免 PLC 找不到点位</summary>
        private static void DeleteHandshakeRow(DataGridView grid)
        {
            if (grid.CurrentRow == null) return;
            int i = grid.CurrentRow.Index;
            var rows = grid.DataSource as BindingList<HandshakeRow>;
            if (rows == null || i < 0 || i >= rows.Count) return;
            string role = rows[i].Role ?? "";
            if (role.Length > 0 && role != ExtraRoleLabel)
            {
                // 固定角色是 PLC 握手必需的，删掉会让逻辑不完整。现场没这个信号就把"启用"取消勾选，程序会自动跳过。
                MessageBox.Show(Lang.F("hs.cannotDelete", role),
                    Lang.T("hs.cannotDeleteTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 自己新增的"（额外）"行可以自由删除，保存后不再写回配置
            rows.RemoveAt(i);
        }

        /// <summary>条码 / 采集两页右上角的“当前站”：让配置 PLC 字段时清楚在改哪一站</summary>
        private void UpdateStationLabels()
        {
            if (_config == null || _config.Current == null) return;
            string t = Lang.F("set.curStation", _config.Current.No, _config.Current.Name ?? "");
            _lblBcStation.Text = t;
            _lblCsvStation.Text = t;
        }

        // ======================================================================
        //  表格增删改
        // ======================================================================

        private void AddSegment()
        {
            _segments.Add(new DataField
            {
                Name = "Seg" + (_segments.Count + 1),
                Area = PlcArea.DB,
                DbNumber = 100,
                ByteOffset = 0,
                DataType = FieldType.String,
                Length = 20,
                Enabled = true
            });
        }

        private void DeleteSegment()
        {
            if (_gridSegments.CurrentRow == null) return;
            int i = _gridSegments.CurrentRow.Index;
            if (i >= 0 && i < _segments.Count) _segments.RemoveAt(i);
        }

        private void AddField()
        {
            _fields.Add(new DataField
            {
                Name = "Field" + (_fields.Count + 1),
                Area = PlcArea.DB,
                DbNumber = 101,
                ByteOffset = 0,
                DataType = FieldType.String,
                Length = 20,
                Enabled = true
            });
        }

        private void DeleteField()
        {
            if (_gridFields.CurrentRow == null) return;
            int i = _gridFields.CurrentRow.Index;
            if (i >= 0 && i < _fields.Count) _fields.RemoveAt(i);
        }

        private void btnAddSeg_Click(object sender, EventArgs e) { AddSegment(); }
        private void btnDelSeg_Click(object sender, EventArgs e) { DeleteSegment(); }
        private void btnAddSegHs_Click(object sender, EventArgs e) { AddHandshakeRow(_gridSegHs); }
        private void btnDelSegHs_Click(object sender, EventArgs e) { DeleteHandshakeRow(_gridSegHs); }
        private void btnAddCsvHs_Click(object sender, EventArgs e) { AddHandshakeRow(_gridCsvHs); }
        private void btnDelCsvHs_Click(object sender, EventArgs e) { DeleteHandshakeRow(_gridCsvHs); }
        private void btnUp_Click(object sender, EventArgs e) { MoveField(-1); }
        private void btnDown_Click(object sender, EventArgs e) { MoveField(1); }
        private void btnAddFld_Click(object sender, EventArgs e) { AddField(); }
        private void btnDelFld_Click(object sender, EventArgs e) { DeleteField(); }

        // ======================================================================
        //  打印机
        // ======================================================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshPrinterList();
        }

        private void cboPrintMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_applyingLang) return;
            RefreshPrinterList();
            SyncPrintMode();
            SetPrnStatus(0, null);      // 换了方式，上次的测试结果就不作数了
        }

        /// <summary>
        /// 网络模式只关心 IP + 端口，驱动模式只关心打印机名字，
        /// 不用的控件藏起来，别让操作工猜该填哪个框。
        /// </summary>
        private void SyncPrintMode()
        {
            bool net = _cboPrintMode.SelectedIndex == 1;

            _lblPort.Visible = net;
            _numPort.Visible = net;
            _btnRefresh.Visible = !net;                                  // 刷新只对驱动列表有意义
            _cboPrinter.DropDownStyle = net ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList;
            _lblPrinter.Text = Lang.T(net ? "lblPrinterIp" : "lblPrinterName");
        }

        /// <summary>state：0 未测试 / 1 通过 / 2 失败</summary>
        private void SetPrnStatus(int state, string detail)
        {
            _prnState = state;
            _prnDetail = detail ?? "";
            if (_lblPrnStatus == null) return;

            if (state == 1)
            {
                _lblPrnStatus.ForeColor = Color.FromArgb(22, 140, 60);
                _lblPrnStatus.Text = "● " + Lang.T("prn.ok") + (_prnDetail.Length > 0 ? "  " + _prnDetail : "");
            }
            else if (state == 2)
            {
                _lblPrnStatus.ForeColor = Color.FromArgb(190, 40, 40);
                _lblPrnStatus.Text = "● " + Lang.T("prn.fail") + (_prnDetail.Length > 0 ? "：" + _prnDetail : "");
            }
            else
            {
                _lblPrnStatus.ForeColor = Color.FromArgb(120, 126, 136);
                _lblPrnStatus.Text = Lang.T("prn.idle");
            }
        }

        /// <summary>只测通路，不出纸</summary>
        private void btnTestConn_Click(object sender, EventArgs e)
        {
            CommitUiToModel();      // 先让界面上的 IP / 端口生效，保证测的就是眼前填的
            try
            {
                var printer = ZebraPrinter.FromConfig(_config.Printer);
                int ms;
                string err = printer.TestConnection(out ms);
                if (err.Length == 0) SetPrnStatus(1, printer.Target + "   " + ms + "ms");
                else SetPrnStatus(2, err);
            }
            catch (Exception ex)
            {
                SetPrnStatus(2, ex.Message);
            }
        }

        /// <summary>打一张内置测试标签：不依赖当前模板，用来判断打印机本身通不通</summary>
        private void btnTestPrint_Click(object sender, EventArgs e)
        {
            CommitUiToModel();
            try
            {
                var printer = ZebraPrinter.FromConfig(_config.Printer);
                printer.PrintSelfTest(AppTime.Now);
                SetPrnStatus(1, printer.Target);
                _owner.WriteLog(Lang.F("log.selfTest", printer.Target), false);
            }
            catch (Exception ex)
            {
                SetPrnStatus(2, ex.Message);
                _owner.WriteLog(Lang.F("log.testPrintFail", ex.Message), true);
            }
        }

        private void RefreshPrinterList()
        {
            try
            {
                string current = _cboPrinter.Text;
                _cboPrinter.Items.Clear();

                if (_cboPrintMode.SelectedIndex == 1)
                {
                    if (string.IsNullOrWhiteSpace(current)) _cboPrinter.Text = _config.Printer.Ip;
                }
                else
                {
                    foreach (string name in PrinterSettings.InstalledPrinters)
                        _cboPrinter.Items.Add(name);

                    if (!string.IsNullOrWhiteSpace(current)) _cboPrinter.Text = current;
                    else if (_cboPrinter.Items.Count > 0) _cboPrinter.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                _owner.WriteLog(Lang.F("log.printerListFail", ex.Message), true);
            }
        }

        // ======================================================================
        //  CSV 目录
        // ======================================================================

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = Lang.T("folder.csv");
                if (Directory.Exists(_txtCsvDir.Text)) dlg.SelectedPath = _txtCsvDir.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK) _txtCsvDir.Text = dlg.SelectedPath;
            }
        }

        // ======================================================================
        //  保存 / 重新加载
        // ======================================================================

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                CommitUiToModel();
                _config.Save(_owner.ConfigPath);

                _owner.WriteLog(Lang.F("log.saved", _owner.ConfigPath), false);
                _owner.AfterSettingsSaved();

                _lblSaveHint.ForeColor = Theme.Success;
                _lblSaveHint.Text = Lang.F("setup.savedAt", AppTime.Format(AppTime.Now, "HH:mm:ss"));
            }
            catch (Exception ex)
            {
                _owner.WriteLog(Lang.F("log.saveFail", ex.Message), true);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            try
            {
                _config = _owner.ReloadConfigFromDisk();
                LoadConfigToUi();
                ApplyLanguage();
                ResetSaveHint();
            }
            catch (Exception ex)
            {
                _owner.WriteLog(Lang.F("log.reloadFail", ex.Message), true);
            }
        }

        /// <summary>底部提示：改完请保存</summary>
        private void ResetSaveHint()
        {
            _lblSaveHint.ForeColor = System.Drawing.Color.FromArgb(230, 126, 34);
            _lblSaveHint.Text = Lang.T("lblSaveHint");
        }

        // ======================================================================
        //  调试工具：模拟测试面板（默认收起，正常使用看不到）
        // ======================================================================

        private void btnDebug_Click(object sender, EventArgs e)
        {
            // 调试页签平时不挂在 TabControl 里，点【调试工具】才挂上去并切过去，再点一次摘掉
            SetSimPanel(!_tabs.TabPages.Contains(_tabSim));
        }

        /// <summary>显示/隐藏「调试」页签。收起时顺带退出模拟模式，现场界面上看不到调试入口。</summary>
        private void SetSimPanel(bool show)
        {
            if (!show) ForceSimOff();   // 收起调试页就退出模拟模式（必须与 worker 双向同步）

            bool present = _tabs.TabPages.Contains(_tabSim);
            if (show && !present) _tabs.TabPages.Add(_tabSim);
            else if (!show && present) _tabs.TabPages.Remove(_tabSim);

            _btnDebug.Text = Lang.T(show ? "btnDebugHide" : "btnDebug");
            if (show) _tabs.SelectedTab = _tabSim;
        }

        /// <summary>
        /// 设备连接页：把原本挤在一个卡片里的 PLC / 打印机参数拆成两个带标题边框的分组框，
        /// 同时压缩底部使用说明的高度（说明文字已精简）。
        /// </summary>

        /// <summary>
        /// 把模拟模式强制复位为“关”，并让勾选框与 worker 一起回到一致状态。
        /// 勾选框只是 UI，worker.SimulationMode 才是真相源：窗口被关掉重建时勾选框默认 false，
        /// 不会触发 CheckedChanged，若不显式同步，worker 里的模拟态就会残留，
        /// 表现为“勾选框没勾，主界面却还是模拟中”。
        /// </summary>
        private void ForceSimOff()
        {
            var worker = _owner != null ? _owner.Worker : null;
            if (worker == null) return;

            _syncingSim = true;
            try
            {
                if (_chkSim != null && _chkSim.Checked) _chkSim.Checked = false;
                if (_chkSimPrint != null && _chkSimPrint.Checked) _chkSimPrint.Checked = false;
                if (worker.SimulationMode) worker.SimulationMode = false;
                worker.SimPrintEnabled = false;
            }
            finally { _syncingSim = false; }

            UpdateSimButtons();
            if (_owner != null) _owner.RefreshRunPage();
        }

        private void chkSim_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncingSim) return;
            var worker = _owner.Worker;
            if (worker == null || _applyingLang) return;

            worker.SimulationMode = _chkSim.Checked;
            if (_chkSim.Checked && !_chkSimPrint.Checked) worker.SimPrintEnabled = false;
            else worker.SimPrintEnabled = _chkSimPrint.Checked;

            UpdateSimButtons();
            _owner.RefreshRunPage();
        }

        private void chkSimPrint_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncingSim) return;
            var worker = _owner.Worker;
            if (worker == null) return;
            worker.SimPrintEnabled = _chkSimPrint.Checked;
        }

        private void btnSimStart_Click(object sender, EventArgs e) { RunSim(_owner.Worker.SimulateStart); }

        private void btnSimCollect_Click(object sender, EventArgs e) { RunSim(_owner.Worker.SimulateCollect); }

        private void btnSimBarcode_Click(object sender, EventArgs e) { RunSim(_owner.Worker.SimulateBarcode); }
        private void btnSimStartReset_Click(object sender, EventArgs e) { RunSim(_owner.Worker.SimulateStartReset); }
        private void btnSimHeartbeat_Click(object sender, EventArgs e) { RunSim(_owner.Worker.SimulateHeartbeat); }
        private void btnSimCollectFail_Click(object sender, EventArgs e) { RunSim(_owner.Worker.SimulateCollectFail); }
        private void btnSimBarcodeFail_Click(object sender, EventArgs e) { RunSim(_owner.Worker.SimulateBarcodeFail); }
        private void btnSimResetData_Click(object sender, EventArgs e) { RunSim(_owner.Worker.ResetSimData); }
        private void btnSimManualCollect_Click(object sender, EventArgs e)
        {
            RunSim(delegate
            {
                string err;
                _owner.Worker.ManualCsv(out err);
                if (err != null) _owner.WriteLog(Lang.F("w.simManualFail", err), true);
            });
        }

        /// <summary>采集字段上移/下移：改界面绑定的列表（保存时由 ApplyUiToConfig 写回配置）</summary>
        private void MoveField(int direction)
        {
            if (_gridFields.CurrentRow == null || _fields == null) return;
            int i = _gridFields.CurrentRow.Index;
            int j = i + direction;
            var list = _fields;
            if (i < 0 || j < 0 || i >= list.Count || j >= list.Count) return;

            var tmp = list[i];
            list[i] = list[j];
            list[j] = tmp;

            _fields.ResetBindings();
            if (j < _gridFields.Rows.Count)
                _gridFields.CurrentCell = _gridFields.Rows[j].Cells[1];
        }

        // 数据采集表格列宽：设计器里是固定像素（AutoSizeColumnsMode=None），手动拖列宽才能 1:1 跟手；
        // 窗体缩放时由这里按“初始列宽基准”把各列重新铺满，避免右侧留白或一直出横向滚动条。
        // 用基准而不是当前列宽来算，是为了避免每次 Resize 都拿上一次缩放后的宽度再算，误差越乘越大。
        private bool _scalingFieldCols;
        private bool _fieldManualWidths;   // 用户手动拖过列宽：不再自动铺满，只按需显示横向滚动条
        private bool _adjustingFieldScroll;
        private int[] _fieldColBase;

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            if (_gridFields != null)
            {
                if (_fieldColBase == null || _fieldColBase.Length != _gridFields.Columns.Count)
                {
                    _fieldColBase = new int[_gridFields.Columns.Count];
                    for (int i = 0; i < _fieldColBase.Length; i++) _fieldColBase[i] = _gridFields.Columns[i].Width;
                }
                // 行数变化导致竖向滚动条出现 / 消失时，表格控件尺寸不变、Resize 不触发，靠 Layout 补一次
                _gridFields.Layout += gridFields_Layout;
                _gridFields.ColumnWidthChanged += gridFields_ColumnWidthChanged;
            }
            ScaleFieldColumns();
        }

        private void gridFields_Resize(object sender, EventArgs e)
        {
            if (_adjustingFieldScroll) return;
            if (_fieldManualWidths) UpdateFieldScrollBars();
            else ScaleFieldColumns();
        }

        private void gridFields_Layout(object sender, EventArgs e)
        {
            if (_adjustingFieldScroll) return;
            if (_fieldManualWidths) UpdateFieldScrollBars();
            else ScaleFieldColumns();
        }

        private void gridFields_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
        {
            if (_scalingFieldCols) return;
            _fieldManualWidths = true;
            UpdateFieldScrollBars();
        }

        private void ScaleFieldColumns()
        {
            if (_scalingFieldCols || _gridFields == null) return;
            var cols = _gridFields.Columns;
            if (cols.Count == 0) return;

            if (_fieldColBase == null || _fieldColBase.Length != cols.Count)
            {
                _fieldColBase = new int[cols.Count];
                for (int i = 0; i < cols.Count; i++) _fieldColBase[i] = cols[i].Width;
            }

            _scalingFieldCols = true;
            try
            {
                int avail = FieldAvailableWidth();
                if (avail <= 0) return;

                int lastVisible = -1;
                int sum = 0;
                for (int i = 0; i < cols.Count; i++)
                {
                    if (!cols[i].Visible) continue;
                    lastVisible = i;
                    sum += Math.Max(1, _fieldColBase[i]);
                }
                if (sum <= 0) return;

                int used = 0;
                for (int i = 0; i < cols.Count; i++)
                {
                    if (!cols[i].Visible) continue;
                    int min = cols[i].MinimumWidth;
                    int w;
                    if (i == lastVisible)
                    {
                        w = avail - used;
                    }
                    else
                    {
                        w = (int)Math.Round(Math.Max(1, _fieldColBase[i]) * (double)avail / sum);
                        if (w < min) w = min;
                        used += w;
                    }
                    if (w < min) w = min;
                    if (cols[i].Width != w) cols[i].Width = w;
                }
            }
            finally
            {
                _scalingFieldCols = false;
            }
            UpdateFieldScrollBars();
        }

        /// <summary>表格实际可用来放列的宽度（扣掉当前显示的竖向滚动条）</summary>
        private int FieldAvailableWidth()
        {
            int avail = _gridFields.ClientSize.Width;
            var vsb = _gridFields.Controls.OfType<VScrollBar>().FirstOrDefault(v => v.Visible);
            if (vsb != null) avail -= vsb.Width;
            return avail;
        }

        /// <summary>
        /// 自动铺满时不显示横向滚动条；只有手动把列拉长、总宽超过可视宽度时才显示。
        /// </summary>
        private void UpdateFieldScrollBars()
        {
            if (_gridFields == null || _adjustingFieldScroll) return;
            _adjustingFieldScroll = true;
            try
            {
                int avail = FieldAvailableWidth();
                int total = 0;
                foreach (DataGridViewColumn col in _gridFields.Columns)
                    if (col.Visible) total += col.Width;
                var want = total > avail + 1 ? ScrollBars.Both : ScrollBars.Vertical;
                if (_gridFields.ScrollBars != want) _gridFields.ScrollBars = want;
            }
            finally
            {
                _adjustingFieldScroll = false;
            }
        }

        private void btnSimManualPrint_Click(object sender, EventArgs e)
        {
            RunSim(delegate { _owner.Worker.ManualBarcode(true); });
        }

        private void RunSim(Action action)
        {
            if (!_chkSim.Checked)
            {
                _owner.WriteLog(Lang.T("log.simOff"), true);
                return;
            }

            CommitUiToModel();
            var worker = _owner.Worker;
            worker.Printer = _owner.CreatePrinter();
            worker.SimPrintEnabled = _chkSimPrint.Checked;
            action();
        }

        private void UpdateSimButtons()
        {
            var worker = _owner.Worker;
            bool sim = worker != null && worker.SimulationMode;

            bool barcode = _config != null && _config.BarcodeEnabled;
            bool collect = _config != null && _config.CollectEnabled;

            _chkSimPrint.Enabled = sim && barcode;
            _btnSimStart.Enabled = sim && collect;
            _btnSimCollect.Enabled = sim && collect;
            _btnSimBarcode.Enabled = sim && barcode;
            _btnSimStartReset.Enabled = sim && collect;
            _btnSimHeartbeat.Enabled = sim && collect;
            _btnSimCollectFail.Enabled = sim && collect;
            _btnSimBarcodeFail.Enabled = sim && barcode;
            _btnSimManualCollect.Enabled = sim && collect;
            _btnSimManualPrint.Enabled = sim && barcode;
            _btnSimResetData.Enabled = sim;

        }

        /// <summary>站点能力（采集 / 条码功能）变化后刷新调试页的按钮和输入框，保证和当前站一致</summary>
        private void ApplyStationCapability()
        {
            UpdateSimButtons();
        }

        /// <summary>
        /// 两站的数据采集界面分开，共用“产品数据字段 / Excel 保存设置”两个卡片：
        ///   第 1 站：产品数据字段（左）+ Excel 保存设置（右），隐藏“合并”列；
        ///   第 2 站：上排左“产品数量与条码行”、右“Excel 保存设置”，下排“产品数据字段”铺满整行。
        /// 顶部“当前站”只在整页显示一次，不再每个 panel 各放一个。
        /// </summary>
        private void ApplyCollectStationUi()
        {
            bool station2 = _config != null && _config.Current != null && _config.Current.No == 2;

            if (station2)
            {
                // 第二站：把产品数据字段移到下方铺满整行；Excel 设置移到上排右侧
                if (_cardFields != null)
                {
                    _cardFields.Dock = DockStyle.Fill;
                    _cardFields.Margin = new Padding(0);
                    PutControlInPanel(_s2Base, _cardFields);
                }
                if (_cardCsvSet != null)
                {
                    _cardCsvSet.Dock = DockStyle.Top;
                    PutControlInCell(_pageJob2S2, _cardCsvSet, 1, 0, 1);
                }
                if (_pageJob2 != null) _pageJob2.Visible = false;
                if (_pageJob2S2 != null)
                {
                    _pageJob2S2.Visible = true;
                    _pageJob2S2.BringToFront();
                }
            }
            else
            {
                // 第一站：恢复成原来的左右两栏
                if (_cardFields != null)
                {
                    _cardFields.Dock = DockStyle.Fill;
                    _cardFields.Margin = new Padding(0, 0, 6, 0);
                    PutControlInCell(_pageJob2, _cardFields, 0, 0, 1);
                }
                if (_cardCsvSet != null)
                {
                    _cardCsvSet.Dock = DockStyle.Top;
                    PutControlInCell(_pageJob2, _cardCsvSet, 1, 0, 1);
                }
                if (_pageJob2 != null)
                {
                    PutControlInPanel(_job2Body, _pageJob2);
                    _pageJob2.Visible = true;
                    _pageJob2.BringToFront();
                }
                if (_pageJob2S2 != null) _pageJob2S2.Visible = false;
            }

            // 第一站没有“合并”列，第二站才显示
            if (_colFldMerge != null) _colFldMerge.Visible = station2;
            if (_lblCsvHint != null) _lblCsvHint.Text = Lang.T(station2 ? "lblCsvHintS2" : "lblCsvHint");

            if (_tabJob2 != null)
                _tabJob2.Text = Lang.T(station2 ? "tabJob2S2" : "tabJob2S1");

            UpdateStationLabels();
            _fieldManualWidths = false;
            if (_gridFields != null) ScaleFieldColumns();
        }

        /// <summary>条码名称列只允许编辑 4 条 SN/条码行；第 1 行产品数量名称固定为 Quantity，不可改</summary>
        private void gridSnPoints_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (_colSnRow != null && e.ColumnIndex == _colSnRow.Index && e.RowIndex == 0)
                e.Cancel = true;
        }

        /// <summary>把控件放进普通面板（会从旧父容器自动移出）</summary>
        private static void PutControlInPanel(Control host, Control ctl)
        {
            if (host == null || ctl == null || ctl.Parent == host) return;
            host.SuspendLayout();
            host.Controls.Add(ctl);
            host.ResumeLayout();
        }

        /// <summary>把控件放进表格的指定单元格（会从旧父容器自动移出）</summary>
        private static void PutControlInCell(TableLayoutPanel host, Control ctl, int col, int row, int colSpan)
        {
            if (host == null || ctl == null) return;
            host.SuspendLayout();
            if (ctl.Parent != host) host.Controls.Add(ctl, col, row);
            host.SetCellPosition(ctl, new TableLayoutPanelCellPosition(col, row));
            host.SetColumnSpan(ctl, Math.Max(1, colSpan));
            host.ResumeLayout();
        }

        // ======================================================================
        //  外观 / 中英文
        // ======================================================================

        private void StyleButtons()
        {
            Theme.StyleButton(_btnRefresh, false);
            Theme.StyleButton(_btnTestPrint, false);
            Theme.StyleButton(_btnTestConn, false);

            Theme.StyleButton(_btnDebug, false);
            Theme.StyleButton(_btnReload, false);

            Theme.StyleButton(_btnSimStart, false);
            Theme.StyleButton(_btnSimCollect, false);
            Theme.StyleButton(_btnSimBarcode, false);
            Theme.StyleButton(_btnSimStartReset, false);
            Theme.StyleButton(_btnSimHeartbeat, false);
            Theme.StyleButton(_btnSimCollectFail, false);
            Theme.StyleButton(_btnSimBarcodeFail, false);
            Theme.StyleButton(_btnSimManualCollect, false);
            Theme.StyleButton(_btnSimManualPrint, false);
            Theme.StyleButton(_btnSimResetData, false);

            Theme.StyleButton(_btnAddSeg, false);
            Theme.StyleButton(_btnDelSeg, false);
            Theme.StyleButton(_btnUp, false);
            Theme.StyleButton(_btnDown, false);
            Theme.StyleButton(_btnAddFld, false);
            Theme.StyleButton(_btnDelFld, false);
            Theme.StyleButton(_btnAddSegHs, false);
            Theme.StyleButton(_btnDelSegHs, false);
            Theme.StyleButton(_btnAddCsvHs, false);
            Theme.StyleButton(_btnDelCsvHs, false);
            Theme.StyleButton(_btnBrowse, false);
            Theme.StyleButton(_btnAddStation, false);
            Theme.StyleButton(_btnDelStation, false);

            Theme.StyleButton(_btnSave, true);
            // 保存按钮要够醒目：加大、加粗、橙色底，避免改完忘保存
            _btnSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Bold);
            _btnSave.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            _btnSave.ForeColor = System.Drawing.Color.White;
            _btnSave.FlatAppearance.BorderSize = 0;
            _btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(211, 110, 24);
            _btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(190, 96, 16);
        }

        /// <summary>
        /// 按当前语言刷新设置窗口上的文字。控件字段名就是词条键（_btnSave → "btnSave"），
        /// 以后设计器里加了控件，只要在 Lang.cs 补一条词条就会自动生效。
        /// </summary>
        private void ApplyLanguage()
        {
            if (_applyingLang) return;
            _applyingLang = true;
            try
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                foreach (FieldInfo fi in GetType().GetFields(flags))
                {
                    string key = fi.Name.TrimStart('_');
                    object v = fi.GetValue(this);

                    var ctl = v as Control;
                    if (ctl != null)
                    {
                        if (Lang.Has(key)) ctl.Text = Lang.T(key);

                        var grp = ctl as GroupBox;
                        if (grp != null && Lang.Has(key + ".Title")) grp.Text = Lang.T(key + ".Title");
                        continue;
                    }

                    var col = v as DataGridViewColumn;
                    if (col != null && Lang.Has(key)) col.HeaderText = Lang.T(key);
                }

                // 打印机“方式”下拉的选项文字要跟着翻译，选中项保持不变
                int mode = _cboPrintMode.SelectedIndex < 0 ? 0 : _cboPrintMode.SelectedIndex;
                _cboPrintMode.Items.Clear();
                _cboPrintMode.Items.Add(Lang.T("mode.driver"));
                _cboPrintMode.Items.Add(Lang.T("mode.network"));
                _cboPrintMode.SelectedIndex = mode;

                SyncPrintMode();
                SetPrnStatus(_prnState, _prnDetail);

                this.Text = Lang.T("settings.title");
                ResetSaveHint();
                RefreshStationCombo();   // 下拉里的站名 + 功能摘要要跟着语言换
                // 运行时建的分组框标题（反射遍历不到，手动刷）
                if (_grpSimCommon != null) _grpSimCommon.Text = Lang.T("sim.grpCommon");
                if (_grpSimCollect != null) _grpSimCollect.Text = Lang.T("sim.grpCollect");
                if (_grpSimBarcode != null) _grpSimBarcode.Text = Lang.T("sim.grpBarcode");
                if (_grpPlcDev != null) _grpPlcDev.Text = Lang.T("dev.grpPlc");
                if (_grpPrnDev != null) _grpPrnDev.Text = Lang.T("dev.grpPrinter");

                // 握手表的“额外”下拉项跟着语言重建，保证新增/删除行判断一致
                if (_config != null && _gridSegHs != null && _gridCsvHs != null)
                {
                    BindHandshakeGrid(_gridSegHs, _config.Barcode.Handshake.ToBarcodeList(),
                        _config.Barcode.Handshake.ExtraPoints, SegHandshakeNames, SegHandshakeNames);
                    BindHandshakeGrid(_gridCsvHs, _config.Csv.Handshake.ToList(),
                        _config.Csv.Handshake.ExtraPoints, CsvHandshakeNames, CsvHandshakeNames);
                }

                // 反射会把页签文字重置成通用词条，这里按当前站改回“第一站/第二站数据采集”
                ApplyCollectStationUi();
            }
            finally
            {
                _applyingLang = false;
            }
        }

        // ======================================================================
        //  本机站点：当前站决定这台电脑启用哪些功能
        // ======================================================================

        private void LoadStations()
        {
            _config.EnsureStations();
            _stations = new BindingList<StationConfig>(_config.Stations);
            _gridStations.DataSource = _stations;

            _colStNo.DataPropertyName = "No";
            _colStName.DataPropertyName = "Name";
            _colStCollect.DataPropertyName = "Collect";
            _colStBarcode.DataPropertyName = "Barcode";

            RefreshStationCombo();
        }

        /// <summary>下拉里一项：第N站  站名  [启用的功能]</summary>
        private static string StationText(StationConfig s)
        {
            var on = new List<string>();
            if (s.Collect) on.Add(Lang.T("run.featCollect"));
            if (s.Barcode) on.Add(Lang.T("run.featBarcode"));
            return Lang.F("set.stationItem", s.No, s.Name ?? "",
                on.Count == 0 ? Lang.T("set.stationNone") : string.Join(" + ", on.ToArray()));
        }

        private void RefreshStationCombo()
        {
            if (_stations == null) return;
            int cur = _config.CurrentStation;
            _syncingStation = true;
            try
            {
                _cboStation.BeginUpdate();
                _cboStation.Items.Clear();
                int idx = -1;
                for (int i = 0; i < _stations.Count; i++)
                {
                    _cboStation.Items.Add(new StationComboItem(_stations[i], StationText(_stations[i])));
                    if (_stations[i].No == cur) idx = i;
                }
                _cboStation.DisplayMember = "Display";
                _cboStation.SelectedIndex = idx >= 0 ? idx : (_cboStation.Items.Count > 0 ? 0 : -1);
                _cboStation.DropDownWidth = 420;
            }
            finally
            {
                _cboStation.EndUpdate();
                _syncingStation = false;
            }
            UpdateStationLabels();
            UpdateStationButtons();
        }

        private sealed class StationComboItem
        {
            private readonly StationConfig _s;
            public string Display { get; private set; }
            public StationConfig Station { get { return _s; } }
            public StationComboItem(StationConfig s, string text) { _s = s; Display = text; }
            public override string ToString() { return Display; }
        }

        /// <summary>
        /// 下拉换站：每一站有自己的一套条码 / 采集配置。
        /// 先把界面上没写回的改动提交给“旧站”，再切换 CurrentStation，最后按“新站”的配置重载整个设置界面。
        /// </summary>
        private void cboStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_syncingStation || _stations == null) return;
            var item = _cboStation.SelectedItem as StationComboItem;
            if (item == null || item.Station.No == _config.CurrentStation) return;

            try { CommitUiToModel(); }
            catch (Exception ex) { _owner.WriteLog(Lang.F("log.saveFail", ex.Message), true); }

            _config.CurrentStation = item.Station.No;
            _config.EnsureStations();

            _syncingStation = true;
            try { LoadConfigToUi(); }
            finally { _syncingStation = false; }

            ApplyLanguage();
            MarkDirty();
        }

        private void gridStations_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_syncingStation || _stations == null || e.RowIndex < 0 || e.RowIndex >= _stations.Count) return;
            var s = _stations[e.RowIndex];
            if (e.ColumnIndex == _colStName.Index && string.IsNullOrWhiteSpace(s.Name)) s.Name = "Station" + s.No;
            _stations.ResetItem(e.RowIndex);
            RefreshStationCombo();
            MarkDirty();
        }

        /// <summary>
        /// 站点表的条码能力勾选：勾上就自动打开该站自己的条码总开关，取消则一并关掉。
        /// 每站的开关各自独立，所以对所有站生效；当前站还要同步界面上的勾选框。
        /// </summary>
        private void gridStations_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_syncingStation || _stations == null || e.RowIndex < 0 || e.RowIndex >= _stations.Count) return;
            if (e.ColumnIndex != _colStBarcode.Index) return;
            var s = _stations[e.RowIndex];

            // 直接从单元格读新值：CellValueChanged 时数据源可能还没同步，读 s.Barcode 会拿到旧值
            bool hasBarcode = e.RowIndex >= 0 && e.RowIndex < _gridStations.RowCount
                && _gridStations.Rows[e.RowIndex].Cells[e.ColumnIndex].Value is bool
                && (bool)_gridStations.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            s.Barcode = hasBarcode;
            // 站点表那列就是唯一开关：旧配置里的 Enabled 字段跟着写，保持一致
            if (s.BarcodeConfig != null) s.BarcodeConfig.Enabled = hasBarcode;

            ApplyStationCapability();
        }

        private void gridStations_SelectionChanged(object sender, EventArgs e)
        {
            UpdateStationButtons();
        }

        private void UpdateStationButtons()
        {
            // 至少保留一站，删到最后一站就不让删了
            _btnDelStation.Enabled = _stations != null && _stations.Count > 1
                                    && _gridStations.SelectedRows.Count > 0;
        }

        private void btnAddStation_Click(object sender, EventArgs e)
        {
            _gridStations.EndEdit();
            int no = 1;
            foreach (StationConfig s in _stations) if (s.No >= no) no = s.No + 1;
            var item = new StationConfig
            {
                No = no, Name = "Station" + no, Collect = true, Barcode = false,
                BarcodeConfig = new PlcZebraTool.BarcodeJob(), CsvConfig = new PlcZebraTool.CsvJob()
            };
            _stations.Add(item);
            _gridStations.ClearSelection();
            _gridStations.Rows[_stations.Count - 1].Selected = true;
            RefreshStationCombo();
            MarkDirty();
        }

        private void btnDelStation_Click(object sender, EventArgs e)
        {
            if (_stations == null || _stations.Count <= 1) return;
            if (_gridStations.SelectedRows.Count == 0) return;
            int idx = _gridStations.SelectedRows[0].Index;
            bool wasCurrent = _stations[idx].No == _config.CurrentStation;
            _stations.RemoveAt(idx);
            if (wasCurrent) _config.CurrentStation = _stations[0].No;
            RefreshStationCombo();
            MarkDirty();
        }

        private void MarkDirty()
        {
            ResetSaveHint();   // 提醒：改了站点要点保存
        }
    }
}
