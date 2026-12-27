using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlcZebraTool
{
    /// <summary>
    /// 主窗体 = 「运行」界面。界面布局全部在 MainForm.Designer.cs 里（可用 VS 设计器拖拽），
    /// 这个文件只放运行逻辑：连接控制、运行状态刷新、手动触发、日志、中英文切换。
    ///
    /// 设置（PLC / 打印机 / 点位表 / ZPL / CSV）已经全部搬到独立的 SettingForm 窗口，
    /// 点顶部导航【设置】弹出，改完点【保存配置】；主窗体这边只保留只读状态的显示。
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly string _configPath;
        private readonly string _logDir;
        private AppConfig _config;
        private readonly PlcService _plc = new PlcService();
        private PlcWorker _worker;
        private bool _applyingLang;
        private bool _syncingUi;              // 从配置刷界面时，别把控件变化又写回配置
        private SettingsForm _settingsForm;   // 设置窗口（非模态，开着也能看运行页）
        private bool _logExpanded = true;
        private string _lastPreviewKey = "";  // 运行页“最近一条数据”的缓存键（路径+长度+时间）
        private string _lastBarcodeKey = "";   // 大字条码区当前图片对应的内容+尺寸，避免重复生成
        private Image _barcodeImage;           // 大字条码区的可扫描条码图，换内容时释放重建

        // 运行页大字条码无值时的提示字体/颜色（有值时显示 Code128 条码图）
        private static readonly Font FontIdle = new Font("Microsoft YaHei UI", 10.5F);
        private static readonly Color ColorIdle = Theme.Idle;

        public MainForm()
        {
            InitializeComponent();

            _configPath = Path.Combine(Application.StartupPath, "config.xml");
            _logDir = Path.Combine(Application.StartupPath, "logs");

            // 配置读的时候出了问题（修复 / 回默认）直接写进运行日志，别让用户猜
            AppConfig.LoadWarning = delegate(string msg) { Log(msg, true); };
            _config = AppConfig.LoadOrCreate(_configPath);

            Lang.Current = string.Equals(_config.Language, "en", StringComparison.OrdinalIgnoreCase)
                ? UiLang.En : UiLang.Zh;

            LoadRunToggles();
            ApplyLanguage();
            SetNav(0);
            StyleButtons();
            SetLogExpanded(true);

            _worker = new PlcWorker(_config, _plc, Log) { Printer = BuildPrinter(), ActiveTemplateChanged = SaveConfigFromWorker };
            _worker.SimPrintEnabled = false;
            _worker.Start();

            _timerStatus.Start();

            Log(Lang.T("log.started"));
            UpdateStatus();
        }

        // ======================================================================
        //  给设置窗口用的入口（设置窗口只通过这几个成员读写主窗体状态）
        // ======================================================================

        internal AppConfig Config { get { return _config; } }
        internal PlcWorker Worker { get { return _worker; } }
        internal string ConfigPath { get { return _configPath; } }

        internal void WriteLog(string message, bool isError)
        {
            Log(message, isError);
        }

        /// <summary>设置窗口点【测试打印】时用：按当前配置造一个打印机对象</summary>
        internal ZebraPrinter CreatePrinter()
        {
            return BuildPrinter();
        }

        /// <summary>设置窗口保存后：打印机换了要立刻生效，运行页上的设备信息也要刷新</summary>
        internal void AfterSettingsSaved()
        {
            if (_worker != null) _worker.Printer = BuildPrinter();
            LoadRunToggles();          // 里面会按当前站启用功能重排卡片
            UpdateRunDeviceText();
            UpdateStatus();
            Log(Lang.F("log.stationChanged", _config.Current.No, _config.Current.Name));
        }

        internal void RefreshRunPage()
        {
            UpdateStatus();
        }

        /// <summary>
        /// 后台轮询线程通过 Labels 信号切换了当前模板后调用：切回界面线程保存 config.xml，
        /// 避免和设置窗口同时写配置文件。
        /// </summary>
        private void SaveConfigFromWorker()
        {
            if (IsDisposed) return;
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(SaveConfigFromWorker));
                    return;
                }
                _config.Save(_configPath);
            }
            catch (Exception ex)
            {
                Log(Lang.F("log.saveFail", ex.Message), true);
            }
        }

        /// <summary>设置窗口点【重新加载配置】：重新读文件、重建后台轮询线程，返回新配置给设置窗口</summary>
        internal AppConfig ReloadConfigFromDisk()
        {
            _config = AppConfig.LoadOrCreate(_configPath);
            Lang.Current = string.Equals(_config.Language, "en", StringComparison.OrdinalIgnoreCase)
                ? UiLang.En : UiLang.Zh;

            ApplyLanguage();

            if (_worker != null) _worker.Stop();
            _worker = new PlcWorker(_config, _plc, Log) { Printer = BuildPrinter(), ActiveTemplateChanged = SaveConfigFromWorker };
            _worker.Start();

            LoadRunToggles();
            UpdateStatus();
            Log(Lang.F("log.reloaded", _configPath));
            return _config;
        }

        /// <summary>连接 / 手动操作之前，把设置窗口里还没保存的改动先带进内存配置（不写文件）</summary>
        private void PullSettingsIfOpen()
        {
            if (_settingsForm != null && !_settingsForm.IsDisposed && _settingsForm.Visible)
                _settingsForm.CommitToModel();
        }

        // ======================================================================
        //  顶部导航：运行 / 设置
        // ======================================================================

        private void tabRun_Click(object sender, EventArgs e)
        {
            SetNav(0);

            // 运行 / 设置互斥：点【运行】就把设置窗口收起来（未保存的编辑还留在窗口里，
            // 下次点【设置】原样回来），免得它藏在后面变成“开着又看不见”的窗口。
            if (_settingsForm != null && !_settingsForm.IsDisposed && _settingsForm.Visible)
                _settingsForm.Hide();
        }

        /// <summary>【设置】打开独立的设置窗口；窗口开着就切到前面，不会重复开第二个</summary>
        private void tabSetup_Click(object sender, EventArgs e)
        {
            OpenSettings();
        }

        /// <summary>
        /// 设置窗口是次窗口：比主窗口小一圈，并且每次打开都居中叠在主窗口上。
        /// 用 Manual + 显式坐标，避免 CenterParent 在 Hide/Show 后沿用旧位置而不居中。
        /// </summary>
        private void CenterSettingsWindow()
        {
            if (_settingsForm == null || _settingsForm.IsDisposed) return;

            _settingsForm.StartPosition = FormStartPosition.Manual;
            if (_settingsForm.WindowState == FormWindowState.Maximized)
                _settingsForm.WindowState = FormWindowState.Normal;

            // 尺寸按主窗口比例算，带下限保护，始终是较小的“次”窗口
            int w = Math.Max(1080, Math.Min(1100, (int)(ClientSize.Width * 0.85)));
            int h = Math.Max(640, Math.Min(720, (int)(ClientSize.Height * 0.82)));
            _settingsForm.ClientSize = new Size(w, h);

            // 居中于主窗口：屏幕坐标 = 主窗口左上角 + 一半的宽高差
            _settingsForm.Location = new Point(
                Left + (Width - _settingsForm.Width) / 2,
                Top + (Height - _settingsForm.Height) / 2);
        }

        private void OpenSettings()
        {
            if (_settingsForm != null && !_settingsForm.IsDisposed)
            {
                // 已经被最小化就先还原，再显示、激活、置顶
                if (_settingsForm.WindowState == FormWindowState.Minimized)
                    _settingsForm.WindowState = FormWindowState.Normal;

                CenterSettingsWindow();   // 每次重新打开都重新居中
                if (!_settingsForm.Visible) _settingsForm.Show(this);
                _settingsForm.Activate();
                _settingsForm.BringToFront();
                SetNav(1);
                return;
            }

            _settingsForm = new SettingsForm(this);
            _settingsForm.FormClosed += delegate { SetNav(0); };
            CenterSettingsWindow();
            _settingsForm.Show(this);
            _settingsForm.Activate();
            SetNav(1);
        }

        private void SetNav(int index)
        {
            Theme.StyleNavButton(_tabRun, index == 0);
            Theme.StyleNavButton(_tabSetup, index == 1);
            Theme.StyleNavButton(_tabLabel, index == 2);
        }

        /// <summary>
        /// 【标签模板】从主界面直接进模板库：导入、切换、预览、测试打印都在这个窗口里做完，
        /// 不用先进设置。关掉窗口后导航回到刚才那一页。
        /// </summary>
        private void tabLabel_Click(object sender, EventArgs e)
        {
            SetNav(2);
            try
            {
                using (var dlg = new LabelTemplateForm(this))
                    dlg.ShowDialog(this);
            }
            finally
            {
                bool settingsOpen = _settingsForm != null && !_settingsForm.IsDisposed && _settingsForm.Visible;
                SetNav(settingsOpen ? 1 : 0);

                // 模板可能换过：打印机对象和运行页上的模板名都要跟着刷新
                AfterSettingsSaved();
            }
        }

        private void btnToggleLog_Click(object sender, EventArgs e)
        {
            SetLogExpanded(!_logExpanded);
        }

        /// <summary>
        /// 设计器里放的都是标准 Button，这里只在启动时统一刷一遍工业风配色：
        /// 主操作用蓝底，其余用浅灰底。
        /// </summary>
        private void StyleButtons()
        {
            Theme.StyleButton(_btnConnect, true);
            Theme.StyleButton(_btnDisconnect, false);

            Theme.StyleButton(_btnReadPreview, false);
            Theme.StyleButton(_btnPrint, true);
            Theme.StyleButton(_btnManualCsv, true);

            Theme.StyleButton(_btnToggleLog, false);
            Theme.StyleButton(_btnClearLog, false);
            Theme.StyleButton(_btnOpenLog, false);
        }

        /// <summary>
        /// 底部日志区：收起只把日志那一行压成 0，按钮都在下方的状态栏里，不会被裁掉。
        /// </summary>
        private void SetLogExpanded(bool expanded)
        {
            _logExpanded = expanded;
            _bottom.RowStyles[0].Height = expanded ? 120F : 0F;
            _bottom.Height = expanded ? 160 : 40;
            _pnlLog.Visible = expanded;
            _btnToggleLog.Text = Lang.T(expanded ? "log.collapse" : "log.expand");
        }

        // ======================================================================
        //  中英文切换
        // ======================================================================

        private void cboLang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_applyingLang) return;

            var lang = _cboLang.SelectedIndex == 1 ? UiLang.En : UiLang.Zh;
            if (lang == Lang.Current) return;

            Lang.Current = lang;
            ApplyLanguage();

            if (_config != null)
            {
                _config.Language = Lang.Code;
                try { _config.Save(_configPath); }
                catch (Exception ex) { Log(Lang.F("log.saveFail", ex.Message), true); }
            }

            Log(Lang.F("log.langChanged", Lang.IsEn ? "English" : "中文"));
        }

        /// <summary>
        /// 按当前语言刷新运行界面上的文字。
        /// 控件的字段名就是词条键（_btnConnect → "btnConnect"），卡片标题用 "xxx.Title"，
        /// 所以以后在设计器里加了控件，只要在 Lang.cs 里补一条词条就会自动生效。
        /// 设置窗口里的控件由 SettingsForm 自己刷一遍。
        /// </summary>
        private void ApplyLanguage()
        {
            if (_applyingLang) return;
            _applyingLang = true;
            try
            {
                int langIndex = Lang.IsEn ? 1 : 0;
                if (_cboLang.SelectedIndex != langIndex) _cboLang.SelectedIndex = langIndex;

                // 最外层窗口标题栏（窗体 Text）不参与下面的控件反射，单独翻译
                this.Text = Lang.T("lblTitle");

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

                if (_txtLastRecord != null && _txtLastRecord.TextLength == 0) _txtLastRecord.Text = Lang.T("rec.none");

                _lastPreviewKey = "";   // 语言变了，下次刷新时重新生成预览
                SetLogExpanded(_logExpanded);

                if (_settingsForm != null && !_settingsForm.IsDisposed) _settingsForm.ApplyLang();

                // 本机站点文字是动态的（第N站+功能），上面的反射会把它覆盖成静态标签，
                // 所以语言刷新后必须重设一次，否则重启后不显示是哪一站
                UpdateStationText();

                UpdateStatus();
            }
            finally
            {
                _applyingLang = false;
            }
        }

        // ======================================================================
        //  运行页上的三个开关（启用 / 份数）：改一下就立刻写进内存配置
        // ======================================================================

        private void LoadRunToggles()
        {
            if (_config == null) return;

            _syncingUi = true;
            try
            {
                // 条码功能按站别区分：本站勾了条码才有条码卡片和【标签模板】入口，不再在运行页放开关
                _tabLabel.Visible = _config.Current.Barcode;
                SetNum(_numCopies, _config.Barcode.Copies);
                _chkCsvEnabled.Checked = _config.Csv.Enabled;
            }
            finally
            {
                _syncingUi = false;
            }

            UpdateStationText();
            ApplyFeatureVisibility();
        }

        /// <summary>运行页右上角：本机是哪一站、这一站启用哪些功能</summary>
        private void UpdateStationText()
        {
            if (_config == null) return;
            var st = _config.Current;
            var on = new List<string>();
            if (_config.CollectEnabled) on.Add(Lang.T("run.featCollect"));
            if (_config.BarcodeEnabled) on.Add(Lang.T("run.featBarcode"));
            if (!st.Collect && !st.Barcode) on.Add(Lang.T("run.featNone"));
            else if (on.Count == 0) on.Add(Lang.T("run.featSwitchedOff"));
            _lblStation.Text = Lang.F("run.station", st.No, st.Name, string.Join(" + ", on.ToArray()));
        }

        /// <summary>
        /// 运行页按“当前站启用的功能”摆卡片：采集 / 条码哪一块没用就藏起来，
        /// 只剩一块时让它横跨整行，界面不留空洞。
        /// </summary>
        private void ApplyFeatureVisibility()
        {
            if (_pageRun == null || _cardRunSeg == null || _cardRunCsv == null) return;

            bool showSeg = _config != null && _config.BarcodeEnabled;
            bool showCsv = _config != null && _config.CollectEnabled;

            _cardRunSeg.Visible = showSeg;
            _cardRunCsv.Visible = showCsv;

            if (showSeg && showCsv)
            {
                _pageRun.SetColumn(_cardRunSeg, 0);
                _pageRun.SetColumnSpan(_cardRunSeg, 1);
                _pageRun.SetColumn(_cardRunCsv, 1);
                _pageRun.SetColumnSpan(_cardRunCsv, 1);
                _cardRunSeg.Margin = new Padding(0, 0, 5, 0);
                _cardRunCsv.Margin = new Padding(5, 0, 0, 0);
            }
            else
            {
                // 只剩一块：放到第 0 列并横跨两列。
                // 注意不能用 card.Visible 判断：窗体还没显示时所有子控件的 Visible 都读出来是 false
                Control only = showSeg ? _cardRunSeg : (showCsv ? _cardRunCsv : null);
                if (only != null)
                {
                    _pageRun.SetColumn(only, 0);
                    _pageRun.SetColumnSpan(only, 2);
                    only.Margin = new Padding(0);
                }
            }
        }

        private void runToggle_Changed(object sender, EventArgs e)
        {
            if (_syncingUi || _config == null) return;

            _config.Barcode.Copies = (int)_numCopies.Value;
            _config.Csv.Enabled = _chkCsvEnabled.Checked;
            ApplyFeatureVisibility();
            UpdateStationText();
        }

        private static void SetNum(NumericUpDown n, int value)
        {
            if (value < n.Minimum) value = (int)n.Minimum;
            if (value > n.Maximum) value = (int)n.Maximum;
            n.Value = value;
        }

        // ======================================================================
        //  连接 / 手动执行
        // ======================================================================

        private ZebraPrinter BuildPrinter()
        {
            return ZebraPrinter.FromConfig(_config.Printer);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            PullSettingsIfOpen();

            if (string.IsNullOrWhiteSpace(_config.Plc.Ip))
            {
                Log(Lang.T("log.needIp"), true);
                return;
            }

            _worker.Printer = BuildPrinter();
            _worker.ConnectAsync();
            UpdateStatus();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            _worker.DisconnectAsync();
            UpdateStatus();
        }

        private void btnReadPreview_Click(object sender, EventArgs e)
        {
            RunManualBarcode(false);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            RunManualBarcode(true);
        }

        private void RunManualBarcode(bool doPrint)
        {
            if (!_plc.IsConnected && !_worker.SimulationMode)
            {
                Log(Lang.T("log.plcNotConnected"), true);
                return;
            }

            PullSettingsIfOpen();
            _worker.Printer = BuildPrinter();
            Task.Run(() => _worker.ManualBarcode(doPrint));
        }

        /// <summary>单次采集：只要连着 PLC（或开着模拟模式），点一下就采一次、存一行 CSV，不等 PLC 的采集信号。</summary>
        private void btnManualCsv_Click(object sender, EventArgs e)
        {
            if (!_plc.IsConnected && !_worker.SimulationMode)
            {
                Log(Lang.T("log.plcNotConnected"), true);
                return;
            }

            PullSettingsIfOpen();
            Task.Run(() =>
            {
                string err;
                _worker.ManualCsv(out err);
            });
        }

        // ======================================================================
        //  日志
        // ======================================================================

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            _txtLog.Clear();
        }

        private void btnOpenLog_Click(object sender, EventArgs e)
        {
            OpenFolder(_logDir);
        }

        private void OpenFolder(string path)
        {
            try
            {
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                System.Diagnostics.Process.Start("explorer.exe", path);
            }
            catch (Exception ex)
            {
                Log(Lang.F("log.openDirFail", ex.Message), true);
            }
        }

        // ======================================================================
        //  状态刷新 / 本机时间
        // ======================================================================

        /// <summary>设备状态条上的文字：PLC 型号 / IP / 机架 / 插槽</summary>
        private void UpdateRunDeviceText()
        {
            var plc = _config.Plc;
            _lblRunPlc.Text = Lang.F("run.deviceInfo", plc.CpuType ?? "S71200", plc.Ip ?? "", plc.Rack, plc.Slot);
        }

        private void timerStatus_Tick(object sender, EventArgs e)
        {
            UpdateStatus();
            UpdateClock();
        }

        private DateTime _lastTzRefresh = DateTime.MinValue;

        /// <summary>标题栏右侧显示本机时间 + 时区，发到国外时先看一眼机器时区对不对</summary>
        private void UpdateClock()
        {
            // 电脑时区可能在运行中改变（设备发到国外时改时区），.NET 会缓存本地时区。
            // ClearCachedData 要重读系统时区信息，代价不小，不用跟着 400ms 刷新跑，一分钟清一次足够。
            DateTime now = DateTime.Now;                       // 本机墙上时间
            if ((now - _lastTzRefresh).TotalSeconds >= 60)
            {
                _lastTzRefresh = now;
                TimeZoneInfo.ClearCachedData();
            }
            string zone = AppTime.ZoneText(now);               // 本机当前时区偏移
            string text = now.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture) + "\n" + zone;
            if (_lblClock.Text != text) _lblClock.Text = text;
        }

        private void UpdateStatus()
        {
            if (IsDisposed || _worker == null) return;

            var state = _worker.State;
            bool sim = _worker.SimulationMode;
            string text;
            Color color;

            if (sim)
            {
                text = Lang.T("status.sim");
                color = Theme.Warn;
            }
            else
            {
                switch (state)
                {
                    case PlcLinkState.Connected:
                        text = Lang.T("status.connected");
                        color = Theme.Success;
                        break;
                    case PlcLinkState.Connecting:
                        text = Lang.T("status.connecting");
                        color = Theme.Warn;
                        break;
                    case PlcLinkState.Failed:
                        text = Lang.T("status.failed");
                        color = Theme.Danger;
                        break;
                    default:
                        text = Lang.T("status.disconnected");
                        color = Theme.TextSub;
                        break;
                }
            }

            if (_plcPill.Text != text) _plcPill.Text = text;
            _plcPill.DotColor = color;
            UpdateRunDeviceText();

            _btnConnect.Enabled = !sim && state != PlcLinkState.Connected;
            _btnDisconnect.Enabled = !sim && (_worker.WantsConnection || state == PlcLinkState.Connected);

            UpdateRunPage(state == PlcLinkState.Connected || sim, sim);

            // 底部始终显示软件当前使用的模板（启动即有值；Labels 信号切换后会随配置更新）
            string currentTemplate = "—";
            try
            {
                var act = _config != null && _config.Barcode != null ? _config.Barcode.ActiveLabel : null;
                if (act != null && !string.IsNullOrEmpty(act.Name)) currentTemplate = act.Name;
            }
            catch { }
            string last = Lang.T("last.prefix") + currentTemplate;
            if (_lblLast.Text != last) _lblLast.Text = last;
        }

        /// <summary>运行页：大字条码、保存路径、握手提示，以及两个大按钮的可用状态</summary>
        private void UpdateRunPage(bool canWork, bool sim)
        {
            UpdateBigBarcode();

            string segState = sim
                ? Lang.T("run.simMode")
                : (canWork ? Lang.F("run.waitRequest", MeterHandshake.WordText(_config.Barcode.Handshake.CollectSignal)) : Lang.T("run.needConnect"));
            if (_lblSegState.Text != segState) _lblSegState.Text = segState;

            string file = _worker.LastCsvFile;
            if (string.IsNullOrEmpty(file))
            {
                try { file = PlcWorker.ResolveCsvPath(_config.Csv); } catch { file = "—"; }
            }
            if (_lblLastCsvFile.Text != file) _lblLastCsvFile.Text = file;
            UpdateRecordPreview(file);

            string csvState = sim
                ? Lang.T("run.simMode")
                : (canWork ? Lang.F("run.waitCollect", MeterHandshake.WordText(_config.Csv.Handshake.CollectSignal)) : Lang.T("run.needConnect"));
            if (_lblCsvState.Text != csvState) _lblCsvState.Text = csvState;

            bool canCollect = canWork && _config.CollectEnabled;
            _btnReadPreview.Enabled = canCollect;
            _btnPrint.Enabled = canWork;
            _btnManualCsv.Enabled = canCollect;
        }

        /// <summary>
        /// 大字标签预览区：和标签模板的“预览”窗口共用同一套渲染入口（同一个 ZPL、同一套字段值、
        /// 同一个分辨率），保证主界面看到的标签和模板预览、实际打印的是同一张。
        /// 内容来自上次打印/读取的条码字段值；没有打印过、或模板没有 ZPL 时退回显示文字。
        /// 内容/尺寸没变就不重建，避免定时器刷新闪烁。
        /// </summary>
        private void UpdateBigBarcode()
        {
            string labelName = _worker.LastLabelName ?? "";
            bool hasData = !string.IsNullOrEmpty(labelName);
            int w = Math.Max(80, _lblBigBarcode.ClientSize.Width - 8);
            int h = Math.Max(40, _lblBigBarcode.ClientSize.Height - 8);

            var label = _config != null && _config.Barcode != null ? _config.Barcode.ActiveLabel : null;
            var now = AppTime.Now;
            int dpi = _config != null && _config.Printer != null && _config.Printer.Dpi > 0 ? _config.Printer.Dpi : 203;

            // 和标签模板预览一致：上次真实读到的条码字段优先，缺的用模拟值补齐
            IDictionary<string, string> sampleSegments = null;
            if (hasData && _config != null && _config.Barcode != null)
                sampleSegments = LabelValues.SampleSegments(_config.Barcode.Segments, _worker.LastSegments, _config.Current);

            // 缓存键覆盖：模板内容/方式/字段映射 + 最近模板名 + 条码字段示例值 + 分辨率 + 目标尺寸，
            // 模板一改、换了当前模板、字段映射变了都会立刻重画；模板用到日期时间时按秒刷新。
            string timeSig = hasData && LabelUsesTime(label) ? "|t=" + AppTime.Format(now, "yyyyMMddHHmmss") : "";
            string key = hasData
                ? (label != null
                    ? (label.Name ?? "") + "|" + label.Mode + "|" + (label.StoredName ?? "") + "|" + (label.Zpl ?? "")
                      + "|" + LabelFieldsSig(label)
                    : "")
                  + "|" + labelName + "|" + SegmentsSig(sampleSegments) + "|" + dpi + "|" + w + "x" + h + timeSig
                : "";
            if (_lastBarcodeKey == key) return;

            if (_barcodeImage != null) { _barcodeImage.Dispose(); _barcodeImage = null; }
            _lastBarcodeKey = key;
            _lblBigBarcode.Image = null;

            if (!hasData)
            {
                _lblBigBarcode.Text = Lang.T("run.noBarcode");
                _lblBigBarcode.Font = FontIdle;
                _lblBigBarcode.ForeColor = ColorIdle;
                return;
            }

            try
            {
                SizeF dots;
                // 注意这里不画预览窗口的毫米标尺（withRuler=false），标签内容本身和模板预览完全一致
                using (var full = ZplRender.RenderPreview(label, _config.Barcode.ZplTemplate,
                    _config.Barcode.Segments, _worker.LastSegments, _config.Current, now, dpi, false, out dots))
                {
                    if (full == null) throw new InvalidOperationException("no ZPL");

                    // 等比缩放适配大字区，不拉伸变形
                    double ratio = Math.Min((double)w / full.Width, (double)h / full.Height);
                    int iw = Math.Max(1, (int)(full.Width * ratio));
                    int ih = Math.Max(1, (int)(full.Height * ratio));
                    var scaled = new Bitmap(iw, ih);
                    using (var g = Graphics.FromImage(scaled))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.Clear(Color.White);
                        g.DrawImage(full, new Rectangle(0, 0, iw, ih));
                    }
                    _barcodeImage = scaled;
                }
                _lblBigBarcode.Image = _barcodeImage;
                _lblBigBarcode.Text = "";
            }
            catch (Exception)
            {
                // 渲染失败（模板 ZPL 有问题等）退回文字，不影响主流程
                _lblBigBarcode.Text = labelName;
                _lblBigBarcode.Font = FontIdle;
                _lblBigBarcode.ForeColor = ColorIdle;
            }
        }

        /// <summary>模板字段映射签名：改了来源/段名/固定文本时主界面预览要跟着重画</summary>
        private static string LabelFieldsSig(LabelTemplate label)
        {
            if (label == null || label.Fields == null) return "";
            var sb = new StringBuilder();
            foreach (var f in label.Fields)
            {
                if (f == null) continue;
                sb.Append(f.Number).Append(':').Append((int)f.Source).Append(':')
                  .Append(f.SegmentName ?? "").Append(':').Append(f.Text ?? "").Append(';');
            }
            return sb.ToString();
        }

        /// <summary>条码段示例值签名（段名=值），段值变化时预览要重画</summary>
        private static string SegmentsSig(IDictionary<string, string> segs)
        {
            if (segs == null || segs.Count == 0) return "";
            var sb = new StringBuilder();
            foreach (var kv in segs) sb.Append(kv.Key).Append('=').Append(kv.Value ?? "").Append(';');
            return sb.ToString();
        }

        /// <summary>模板内容里是否用到了日期/时间（这种模板的预览要跟着当前时间走）</summary>
        private static bool LabelUsesTime(LabelTemplate label)
        {
            if (label == null) return false;
            if (label.Fields != null)
            {
                foreach (var f in label.Fields)
                {
                    if (f == null) continue;
                    if (f.Source == LabelSource.DateTime || f.Source == LabelSource.Date || f.Source == LabelSource.Time)
                        return true;
                }
            }
            string zpl = label.Zpl ?? "";
            return zpl.IndexOf("{datetime}", StringComparison.OrdinalIgnoreCase) >= 0
                || zpl.IndexOf("{date}", StringComparison.OrdinalIgnoreCase) >= 0
                || zpl.IndexOf("{time}", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void Log(string message)
        {
            Log(message, false);
        }

        private void Log(string message, bool isError)
        {
            if (IsDisposed || _txtLog == null) return;

            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string, bool>(Log), message, isError); }
                catch { }
                return;
            }

            string line = AppTime.LogStamp() + "  " + message;
            _txtLog.AppendText(line + Environment.NewLine);

            if (_txtLog.TextLength > 150000)
                _txtLog.Text = _txtLog.Text.Substring(_txtLog.TextLength - 100000);

            _txtLog.SelectionStart = _txtLog.TextLength;
            _txtLog.ScrollToCaret();

            try
            {
                if (!Directory.Exists(_logDir)) Directory.CreateDirectory(_logDir);
                string file = Path.Combine(_logDir, AppTime.Format("yyyyMMdd") + ".log");
                File.AppendAllText(file, line + Environment.NewLine, new UTF8Encoding(true));
            }
            catch { }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (_timerStatus != null) _timerStatus.Stop();
                if (_settingsForm != null && !_settingsForm.IsDisposed) _settingsForm.Close();
                if (_worker != null) _worker.Stop();
                _plc.Disconnect();
            }
            catch { }
        }

        // ======================================================================
        //  运行页右下：把 Excel 最后一行按“字段名 = 值”读出来，操作员不用去开 Excel
        // ======================================================================

        private void UpdateRecordPreview(string file)
        {
            if (_txtLastRecord == null || IsDisposed) return;

            bool station2 = _config != null && _config.Current != null && _config.Current.No == 2;
            bool includeHeader = _config != null && _config.Csv != null && _config.Csv.IncludeHeader;

            string key;
            try
            {
                var fi = new FileInfo(file);
                key = fi.Exists
                    ? file + "|" + fi.Length + "|" + fi.LastWriteTimeUtc.Ticks
                    : file + "|none";
            }
            catch { key = file + "|err"; }
            key += "|s" + (station2 ? "2" : "1") + "|h" + (includeHeader ? "1" : "0");

            if (key == _lastPreviewKey) return;
            _lastPreviewKey = key;

            // 第二站一次采集会写 1~4 行：用表格按“字段 × 第N行”展示最后一次完整记录块
            if (station2)
            {
                bool ok = false;
                string err = null;
                try { ok = FillRecordGrid(file); }
                catch (Exception ex) { err = ex.Message; }

                if (ok)
                {
                    if (_gridLastRecord != null)
                    {
                        _gridLastRecord.Visible = true;
                        _gridLastRecord.BringToFront();
                    }
                    if (_txtLastRecord != null) _txtLastRecord.Visible = false;
                    return;
                }

                if (_lblRecCap != null) _lblRecCap.Text = Lang.T("lblRecCap");
                string noneText = err ?? Lang.T("rec.none");
                if (_gridLastRecord != null) _gridLastRecord.Visible = false;
                _txtLastRecord.Visible = true;
                if (_txtLastRecord.Text != noneText) _txtLastRecord.Text = noneText;
                return;
            }

            // 第一站：保持原来的“字段 = 值”文本显示，不受第二站改动影响
            if (_lblRecCap != null) _lblRecCap.Text = Lang.T("lblRecCap");
            if (_gridLastRecord != null) _gridLastRecord.Visible = false;
            _txtLastRecord.Visible = true;

            string text;
            try { text = BuildRecordPreview(file); }
            catch (Exception ex) { text = ex.Message; }

            if (_txtLastRecord.Text != text) _txtLastRecord.Text = text;
        }

        /// <summary>
        /// 第二站“最近一条数据”：读取 Excel 最后一次写入的整块记录（1~4 行），
        /// 按“字段为行、第1~4行为列”显示，合并列的值在预览里重复显示便于核对。
        /// 读不到返回 false，由调用方退回普通提示文本。
        /// </summary>
        private bool FillRecordGrid(string file)
        {
            if (_gridLastRecord == null || _config == null || _config.Csv == null) return false;

            string[] headers;
            List<string[]> rows;
            HashSet<int> merged;
            if (!CsvExporter.ReadLastRecordBlock(file, _config.Csv.IncludeHeader, 4,
                    out headers, out rows, out merged)
                || rows == null || rows.Count == 0)
                return false;

            int n = Math.Min(4, rows.Count);
            if (_colRecRow1 != null) _colRecRow1.Visible = n >= 1;
            if (_colRecRow2 != null) _colRecRow2.Visible = n >= 2;
            if (_colRecRow3 != null) _colRecRow3.Visible = n >= 3;
            if (_colRecRow4 != null) _colRecRow4.Visible = n >= 4;

            int colCount = 0;
            if (headers != null) colCount = Math.Max(colCount, headers.Length);
            foreach (var r in rows) if (r != null && r.Length > colCount) colCount = r.Length;
            if (colCount == 0) return false;

            _gridLastRecord.SuspendLayout();
            try
            {
                _gridLastRecord.Rows.Clear();
                for (int c = 0; c < colCount; c++)
                {
                    string name = (headers != null && c < headers.Length && !string.IsNullOrWhiteSpace(headers[c]))
                        ? headers[c].Trim()
                        : "#" + (c + 1);
                    var values = new object[1 + n];
                    values[0] = name;
                    string first = "";
                    for (int r = 0; r < n; r++)
                    {
                        string v = (rows[r] != null && c < rows[r].Length) ? rows[r][c] : "";
                        if (r == 0) first = v ?? "";
                        else if (merged != null && merged.Contains(c) && string.IsNullOrEmpty(v)) v = first;
                        values[1 + r] = v ?? "";
                    }
                    _gridLastRecord.Rows.Add(values);
                }
            }
            finally
            {
                _gridLastRecord.ResumeLayout();
            }

            if (_lblRecCap != null) _lblRecCap.Text = Lang.F("rec.blockCap", n);
            return true;
        }

        private string BuildRecordPreview(string file)
        {
            string[] names, values;
            if (!CsvExporter.ReadLastDataRow(file, out names, out values) || values == null || values.Length == 0)
                return Lang.T("rec.none");

            if (!_config.Csv.IncludeHeader) names = null;

            var sb = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                string name = (names != null && i < names.Length && !string.IsNullOrWhiteSpace(names[i]))
                    ? names[i].Trim()
                    : "#" + (i + 1);
                sb.AppendLine(name + " = " + values[i]);
            }
            return sb.ToString().TrimEnd();
        }
    }
}
