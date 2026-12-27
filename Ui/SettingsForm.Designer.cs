namespace PlcZebraTool
{
    /// <summary>
    /// 设置窗口：按页签分页（设备连接 / 条码打印 / 数据采集 / 调试）。
    /// 主窗体只留运行界面，点顶部导航【设置】弹出本窗口。布局全部由设计器生成，
    /// 在 VS 设计器里直接点页签就能切换编辑。
    /// </summary>
    partial class SettingsForm
    {
        /// <summary>必需的设计器变量。</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理正在使用的所有资源。</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle28 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle29 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle30 = new System.Windows.Forms.DataGridViewCellStyle();
            this._tabs = new System.Windows.Forms.TabControl();
            this._tabDev = new System.Windows.Forms.TabPage();
            this._pageDev = new System.Windows.Forms.TableLayoutPanel();
            this._cardStation = new System.Windows.Forms.GroupBox();
            this._stationBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowStation = new System.Windows.Forms.FlowLayoutPanel();
            this._lblStation = new System.Windows.Forms.Label();
            this._cboStation = new System.Windows.Forms.ComboBox();
            this._btnAddStation = new System.Windows.Forms.Button();
            this._btnDelStation = new System.Windows.Forms.Button();
            this._lblStationHint = new System.Windows.Forms.Label();
            this._gridStations = new PlcZebraTool.DataGrid();
            this._colStNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStCollect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._colStBarcode = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._cardDevice = new System.Windows.Forms.GroupBox();
            this._devGrid = new System.Windows.Forms.TableLayoutPanel();
            this._grpPlcDev = new System.Windows.Forms.GroupBox();
            this._plcRows = new System.Windows.Forms.TableLayoutPanel();
            this._flowPlc1 = new System.Windows.Forms.FlowLayoutPanel();
            this._lblIp = new System.Windows.Forms.Label();
            this._txtIp = new System.Windows.Forms.TextBox();
            this._lblRack = new System.Windows.Forms.Label();
            this._numRack = new System.Windows.Forms.NumericUpDown();
            this._lblSlot = new System.Windows.Forms.Label();
            this._numSlot = new System.Windows.Forms.NumericUpDown();
            this._lblCpu = new System.Windows.Forms.Label();
            this._cboCpu = new System.Windows.Forms.ComboBox();
            this._flowPlc2 = new System.Windows.Forms.FlowLayoutPanel();
            this._chkAutoConnect = new System.Windows.Forms.CheckBox();
            this._lblHeartInt = new System.Windows.Forms.Label();
            this._numHeartInt = new System.Windows.Forms.NumericUpDown();
            this._grpPrnDev = new System.Windows.Forms.GroupBox();
            this._prnRows = new System.Windows.Forms.TableLayoutPanel();
            this._flowPrn1 = new System.Windows.Forms.FlowLayoutPanel();
            this._lblMode = new System.Windows.Forms.Label();
            this._cboPrintMode = new System.Windows.Forms.ComboBox();
            this._lblPrinter = new System.Windows.Forms.Label();
            this._cboPrinter = new System.Windows.Forms.ComboBox();
            this._lblPort = new System.Windows.Forms.Label();
            this._numPort = new System.Windows.Forms.NumericUpDown();
            this._flowPrn2 = new System.Windows.Forms.FlowLayoutPanel();
            this._btnRefresh = new System.Windows.Forms.Button();
            this._btnTestConn = new System.Windows.Forms.Button();
            this._btnTestPrint = new System.Windows.Forms.Button();
            this._lblPrnStatus = new System.Windows.Forms.Label();
            this._cardGuide = new System.Windows.Forms.GroupBox();
            this._lblGuide = new System.Windows.Forms.Label();
            this._tabHs = new System.Windows.Forms.TabPage();
            this._pageHs = new System.Windows.Forms.TableLayoutPanel();
            this._cardHs = new System.Windows.Forms.GroupBox();
            this._hsBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowSegHsTools = new System.Windows.Forms.FlowLayoutPanel();
            this._lblSegHsTag = new System.Windows.Forms.Label();
            this._btnAddSegHs = new System.Windows.Forms.Button();
            this._btnDelSegHs = new System.Windows.Forms.Button();
            this._gridSegHs = new PlcZebraTool.DataGrid();
            this._colSegHsRole = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colSegHsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSegHsEnabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._colSegHsArea = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colSegHsDb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSegHsOffset = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSegHsBit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._flowCsvHsTools = new System.Windows.Forms.FlowLayoutPanel();
            this._lblCsvHsTag = new System.Windows.Forms.Label();
            this._btnAddCsvHs = new System.Windows.Forms.Button();
            this._btnDelCsvHs = new System.Windows.Forms.Button();
            this._gridCsvHs = new PlcZebraTool.DataGrid();
            this._colCsvHsRole = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colCsvHsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCsvHsEnabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._colCsvHsArea = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colCsvHsDb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCsvHsOffset = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCsvHsBit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._tabJob1 = new System.Windows.Forms.TabPage();
            this._pageJob1 = new System.Windows.Forms.TableLayoutPanel();
            this._cardSegGrid = new System.Windows.Forms.GroupBox();
            this._segGridBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowSegTools = new System.Windows.Forms.FlowLayoutPanel();
            this._btnAddSeg = new System.Windows.Forms.Button();
            this._btnDelSeg = new System.Windows.Forms.Button();
            this._lblBcStation = new System.Windows.Forms.Label();
            this._gridSegments = new PlcZebraTool.DataGrid();
            this._colSegEnabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._colSegName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSegArea = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colSegDb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSegOffset = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSegType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colSegLen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSegBit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._tabJob2 = new System.Windows.Forms.TabPage();
            this._job2Root = new System.Windows.Forms.TableLayoutPanel();
            this._job2Body = new System.Windows.Forms.Panel();
            this._pageJob2 = new System.Windows.Forms.TableLayoutPanel();
            this._pageJob2S2 = new System.Windows.Forms.TableLayoutPanel();
            this._cardCollectS2 = new System.Windows.Forms.GroupBox();
            this._s2Base = new System.Windows.Forms.Panel();
            this._s2Host = new System.Windows.Forms.TableLayoutPanel();
            this._gridSnPoints = new PlcZebraTool.DataGrid();
            this._colSnRow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSnEnabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._colSnArea = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colSnDb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSnOffset = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSnType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colSnLen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSnBit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._cardFields = new System.Windows.Forms.GroupBox();
            this._fldGridBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowFldTools = new System.Windows.Forms.FlowLayoutPanel();
            this._btnAddFld = new System.Windows.Forms.Button();
            this._btnDelFld = new System.Windows.Forms.Button();
            this._btnUp = new System.Windows.Forms.Button();
            this._btnDown = new System.Windows.Forms.Button();
            this._lblCsvStation = new System.Windows.Forms.Label();
            this._gridFields = new PlcZebraTool.DataGrid();
            this._colFldEnabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._colFldName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colFldUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colFldFactor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colFldMerge = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._colFldArea = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colFldDb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colFldOffset = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colFldType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colFldLen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colFldBit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._cardCsvSet = new System.Windows.Forms.GroupBox();
            this._csvSetBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowCsv1 = new System.Windows.Forms.FlowLayoutPanel();
            this._lblCsvDir = new System.Windows.Forms.Label();
            this._txtCsvDir = new System.Windows.Forms.TextBox();
            this._btnBrowse = new System.Windows.Forms.Button();
            this._flowCsv2 = new System.Windows.Forms.FlowLayoutPanel();
            this._lblCsvName = new System.Windows.Forms.Label();
            this._txtCsvName = new System.Windows.Forms.TextBox();
            this._flowCsv3 = new System.Windows.Forms.FlowLayoutPanel();
            this._chkAppend = new System.Windows.Forms.CheckBox();
            this._chkHeader = new System.Windows.Forms.CheckBox();
            this._lblCsvHint = new System.Windows.Forms.Label();
            this._tabSim = new System.Windows.Forms.TabPage();
            this._pageSim = new System.Windows.Forms.TableLayoutPanel();
            this._cardSim = new System.Windows.Forms.GroupBox();
            this._simBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowSim = new System.Windows.Forms.FlowLayoutPanel();
            this._chkSim = new System.Windows.Forms.CheckBox();
            this._chkSimPrint = new System.Windows.Forms.CheckBox();
            this._lblSimHint = new System.Windows.Forms.Label();
            this._cardSimSignals = new System.Windows.Forms.GroupBox();
            this._simGroups = new System.Windows.Forms.TableLayoutPanel();
            this._grpSimCommon = new System.Windows.Forms.GroupBox();
            this._flowSimCommon = new System.Windows.Forms.FlowLayoutPanel();
            this._btnSimStart = new System.Windows.Forms.Button();
            this._btnSimStartReset = new System.Windows.Forms.Button();
            this._btnSimHeartbeat = new System.Windows.Forms.Button();
            this._btnSimResetData = new System.Windows.Forms.Button();
            this._grpSimCollect = new System.Windows.Forms.GroupBox();
            this._flowSimCollect = new System.Windows.Forms.FlowLayoutPanel();
            this._btnSimCollect = new System.Windows.Forms.Button();
            this._btnSimCollectFail = new System.Windows.Forms.Button();
            this._btnSimManualCollect = new System.Windows.Forms.Button();
            this._grpSimBarcode = new System.Windows.Forms.GroupBox();
            this._flowSimBarcode = new System.Windows.Forms.FlowLayoutPanel();
            this._btnSimBarcode = new System.Windows.Forms.Button();
            this._btnSimBarcodeFail = new System.Windows.Forms.Button();
            this._btnSimManualPrint = new System.Windows.Forms.Button();
            this._cardSimHelp = new System.Windows.Forms.GroupBox();
            this._lblSimHelp = new System.Windows.Forms.Label();
            this._setupActions = new System.Windows.Forms.TableLayoutPanel();
            this._flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this._btnSave = new System.Windows.Forms.Button();
            this._btnReload = new System.Windows.Forms.Button();
            this._btnDebug = new System.Windows.Forms.Button();
            this._lblSaveHint = new System.Windows.Forms.Label();
            this._tabs.SuspendLayout();
            this._tabDev.SuspendLayout();
            this._pageDev.SuspendLayout();
            this._cardStation.SuspendLayout();
            this._stationBox.SuspendLayout();
            this._flowStation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridStations)).BeginInit();
            this._cardDevice.SuspendLayout();
            this._devGrid.SuspendLayout();
            this._grpPlcDev.SuspendLayout();
            this._plcRows.SuspendLayout();
            this._flowPlc1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numRack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numSlot)).BeginInit();
            this._flowPlc2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numHeartInt)).BeginInit();
            this._grpPrnDev.SuspendLayout();
            this._prnRows.SuspendLayout();
            this._flowPrn1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numPort)).BeginInit();
            this._flowPrn2.SuspendLayout();
            this._cardGuide.SuspendLayout();
            this._tabHs.SuspendLayout();
            this._pageHs.SuspendLayout();
            this._cardHs.SuspendLayout();
            this._hsBox.SuspendLayout();
            this._flowSegHsTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridSegHs)).BeginInit();
            this._flowCsvHsTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridCsvHs)).BeginInit();
            this._tabJob1.SuspendLayout();
            this._pageJob1.SuspendLayout();
            this._cardSegGrid.SuspendLayout();
            this._segGridBox.SuspendLayout();
            this._flowSegTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridSegments)).BeginInit();
            this._tabJob2.SuspendLayout();
            this._job2Root.SuspendLayout();
            this._job2Body.SuspendLayout();
            this._pageJob2.SuspendLayout();
            this._pageJob2S2.SuspendLayout();
            this._cardCollectS2.SuspendLayout();
            this._s2Base.SuspendLayout();
            this._s2Host.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridSnPoints)).BeginInit();
            this._cardFields.SuspendLayout();
            this._fldGridBox.SuspendLayout();
            this._flowFldTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridFields)).BeginInit();
            this._cardCsvSet.SuspendLayout();
            this._csvSetBox.SuspendLayout();
            this._flowCsv1.SuspendLayout();
            this._flowCsv2.SuspendLayout();
            this._flowCsv3.SuspendLayout();
            this._tabSim.SuspendLayout();
            this._pageSim.SuspendLayout();
            this._cardSim.SuspendLayout();
            this._simBox.SuspendLayout();
            this._flowSim.SuspendLayout();
            this._cardSimSignals.SuspendLayout();
            this._simGroups.SuspendLayout();
            this._grpSimCommon.SuspendLayout();
            this._flowSimCommon.SuspendLayout();
            this._grpSimCollect.SuspendLayout();
            this._flowSimCollect.SuspendLayout();
            this._grpSimBarcode.SuspendLayout();
            this._flowSimBarcode.SuspendLayout();
            this._cardSimHelp.SuspendLayout();
            this._setupActions.SuspendLayout();
            this._flowActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // _tabs
            // 
            this._tabs.Controls.Add(this._tabDev);
            this._tabs.Controls.Add(this._tabHs);
            this._tabs.Controls.Add(this._tabJob1);
            this._tabs.Controls.Add(this._tabJob2);
            this._tabs.Controls.Add(this._tabSim);
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._tabs.ItemSize = new System.Drawing.Size(170, 32);
            this._tabs.Location = new System.Drawing.Point(10, 10);
            this._tabs.Name = "_tabs";
            this._tabs.Padding = new System.Drawing.Point(14, 4);
            this._tabs.SelectedIndex = 0;
            this._tabs.Size = new System.Drawing.Size(1260, 690);
            this._tabs.TabIndex = 0;
            // 
            // _tabDev
            // 
            this._tabDev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this._tabDev.Controls.Add(this._pageDev);
            this._tabDev.Location = new System.Drawing.Point(4, 36);
            this._tabDev.Name = "_tabDev";
            this._tabDev.Padding = new System.Windows.Forms.Padding(6);
            this._tabDev.Size = new System.Drawing.Size(1252, 650);
            this._tabDev.TabIndex = 0;
            this._tabDev.Text = "设备连接";
            // 
            // _pageDev
            // 
            this._pageDev.ColumnCount = 1;
            this._pageDev.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageDev.Controls.Add(this._cardStation, 0, 0);
            this._pageDev.Controls.Add(this._cardDevice, 0, 1);
            this._pageDev.Controls.Add(this._cardGuide, 0, 2);
            this._pageDev.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pageDev.Location = new System.Drawing.Point(6, 6);
            this._pageDev.Margin = new System.Windows.Forms.Padding(0);
            this._pageDev.Name = "_pageDev";
            this._pageDev.RowCount = 3;
            this._pageDev.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 172F));
            this._pageDev.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageDev.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 142F));
            this._pageDev.Size = new System.Drawing.Size(1240, 638);
            this._pageDev.TabIndex = 0;
            // 
            // _cardStation
            // 
            this._cardStation.BackColor = System.Drawing.Color.White;
            this._cardStation.Controls.Add(this._stationBox);
            this._cardStation.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardStation.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardStation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardStation.Location = new System.Drawing.Point(0, 0);
            this._cardStation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._cardStation.Name = "_cardStation";
            this._cardStation.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardStation.Size = new System.Drawing.Size(1240, 166);
            this._cardStation.TabIndex = 0;
            this._cardStation.TabStop = false;
            this._cardStation.Text = "本机站点";
            // 
            // _stationBox
            // 
            this._stationBox.ColumnCount = 1;
            this._stationBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._stationBox.Controls.Add(this._flowStation, 0, 0);
            this._stationBox.Controls.Add(this._gridStations, 0, 1);
            this._stationBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._stationBox.Location = new System.Drawing.Point(8, 20);
            this._stationBox.Margin = new System.Windows.Forms.Padding(0);
            this._stationBox.Name = "_stationBox";
            this._stationBox.RowCount = 2;
            this._stationBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this._stationBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._stationBox.Size = new System.Drawing.Size(1224, 138);
            this._stationBox.TabIndex = 0;
            // 
            // _flowStation
            // 
            this._flowStation.Controls.Add(this._lblStation);
            this._flowStation.Controls.Add(this._cboStation);
            this._flowStation.Controls.Add(this._btnAddStation);
            this._flowStation.Controls.Add(this._btnDelStation);
            this._flowStation.Controls.Add(this._lblStationHint);
            this._flowStation.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowStation.Location = new System.Drawing.Point(0, 0);
            this._flowStation.Margin = new System.Windows.Forms.Padding(0);
            this._flowStation.Name = "_flowStation";
            this._flowStation.Size = new System.Drawing.Size(1224, 36);
            this._flowStation.TabIndex = 0;
            this._flowStation.WrapContents = false;
            // 
            // _lblStation
            // 
            this._lblStation.AutoSize = true;
            this._lblStation.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblStation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblStation.Location = new System.Drawing.Point(0, 9);
            this._lblStation.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            this._lblStation.Name = "_lblStation";
            this._lblStation.Size = new System.Drawing.Size(68, 17);
            this._lblStation.TabIndex = 0;
            this._lblStation.Text = "本机所在站";
            // 
            // _cboStation
            // 
            this._cboStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboStation.DropDownWidth = 420;
            this._cboStation.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._cboStation.FormattingEnabled = true;
            this._cboStation.Location = new System.Drawing.Point(74, 5);
            this._cboStation.Margin = new System.Windows.Forms.Padding(0, 5, 8, 0);
            this._cboStation.Name = "_cboStation";
            this._cboStation.Size = new System.Drawing.Size(420, 25);
            this._cboStation.TabIndex = 1;
            this._cboStation.SelectedIndexChanged += new System.EventHandler(this.cboStation_SelectedIndexChanged);
            // 
            // _btnAddStation
            // 
            this._btnAddStation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddStation.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnAddStation.Location = new System.Drawing.Point(502, 5);
            this._btnAddStation.Margin = new System.Windows.Forms.Padding(0, 5, 6, 0);
            this._btnAddStation.Name = "_btnAddStation";
            this._btnAddStation.Size = new System.Drawing.Size(76, 26);
            this._btnAddStation.TabIndex = 2;
            this._btnAddStation.Text = "新增站";
            this._btnAddStation.UseVisualStyleBackColor = false;
            this._btnAddStation.Click += new System.EventHandler(this.btnAddStation_Click);
            // 
            // _btnDelStation
            // 
            this._btnDelStation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDelStation.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnDelStation.Location = new System.Drawing.Point(584, 5);
            this._btnDelStation.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this._btnDelStation.Name = "_btnDelStation";
            this._btnDelStation.Size = new System.Drawing.Size(76, 26);
            this._btnDelStation.TabIndex = 3;
            this._btnDelStation.Text = "删除站";
            this._btnDelStation.UseVisualStyleBackColor = false;
            this._btnDelStation.Click += new System.EventHandler(this.btnDelStation_Click);
            // 
            // _lblStationHint
            // 
            this._lblStationHint.AutoSize = true;
            this._lblStationHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblStationHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblStationHint.Location = new System.Drawing.Point(676, 0);
            this._lblStationHint.Margin = new System.Windows.Forms.Padding(0);
            this._lblStationHint.Name = "_lblStationHint";
            this._lblStationHint.Size = new System.Drawing.Size(73, 16);
            this._lblStationHint.TabIndex = 4;
            this._lblStationHint.Text = "本机所在站：";
            // 
            // _gridStations
            // 
            this._gridStations.AllowUserToAddRows = false;
            this._gridStations.AllowUserToDeleteRows = false;
            this._gridStations.AllowUserToResizeColumns = false;
            this._gridStations.AllowUserToResizeRows = false;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this._gridStations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this._gridStations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridStations.BackgroundColor = System.Drawing.Color.White;
            this._gridStations.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle17.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridStations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this._gridStations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._gridStations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colStNo,
            this._colStName,
            this._colStCollect,
            this._colStBarcode});
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle18.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(226)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._gridStations.DefaultCellStyle = dataGridViewCellStyle18;
            this._gridStations.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridStations.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._gridStations.EnableHeadersVisualStyles = false;
            this._gridStations.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._gridStations.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(196)))), ((int)(((byte)(206)))));
            this._gridStations.Location = new System.Drawing.Point(0, 40);
            this._gridStations.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this._gridStations.MultiSelect = false;
            this._gridStations.Name = "_gridStations";
            this._gridStations.RowHeadersVisible = false;
            this._gridStations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._gridStations.Size = new System.Drawing.Size(1224, 98);
            this._gridStations.TabIndex = 1;
            this._gridStations.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridStations_CellEndEdit);
            this._gridStations.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridStations_CellValueChanged);
            this._gridStations.SelectionChanged += new System.EventHandler(this.gridStations_SelectionChanged);
            // 
            // _colStNo
            // 
            this._colStNo.FillWeight = 12F;
            this._colStNo.HeaderText = "站号";
            this._colStNo.Name = "_colStNo";
            this._colStNo.ReadOnly = true;
            // 
            // _colStName
            // 
            this._colStName.FillWeight = 56F;
            this._colStName.HeaderText = "站名";
            this._colStName.Name = "_colStName";
            // 
            // _colStCollect
            // 
            this._colStCollect.FillWeight = 16F;
            this._colStCollect.HeaderText = "数据采集";
            this._colStCollect.Name = "_colStCollect";
            this._colStCollect.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // _colStBarcode
            // 
            this._colStBarcode.FillWeight = 16F;
            this._colStBarcode.HeaderText = "条码打印";
            this._colStBarcode.Name = "_colStBarcode";
            this._colStBarcode.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // _cardDevice
            // 
            this._cardDevice.BackColor = System.Drawing.Color.White;
            this._cardDevice.Controls.Add(this._devGrid);
            this._cardDevice.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardDevice.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardDevice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardDevice.Location = new System.Drawing.Point(0, 172);
            this._cardDevice.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._cardDevice.Name = "_cardDevice";
            this._cardDevice.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardDevice.Size = new System.Drawing.Size(1240, 318);
            this._cardDevice.TabIndex = 0;
            this._cardDevice.TabStop = false;
            this._cardDevice.Text = "设备连接";
            // 
            // _devGrid
            // 
            this._devGrid.ColumnCount = 1;
            this._devGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._devGrid.Controls.Add(this._grpPlcDev, 0, 0);
            this._devGrid.Controls.Add(this._grpPrnDev, 0, 1);
            this._devGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._devGrid.Location = new System.Drawing.Point(8, 20);
            this._devGrid.Margin = new System.Windows.Forms.Padding(0);
            this._devGrid.Name = "_devGrid";
            this._devGrid.RowCount = 2;
            this._devGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._devGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._devGrid.Size = new System.Drawing.Size(1224, 290);
            this._devGrid.TabIndex = 0;
            // 
            // _grpPlcDev
            // 
            this._grpPlcDev.BackColor = System.Drawing.Color.White;
            this._grpPlcDev.Controls.Add(this._plcRows);
            this._grpPlcDev.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpPlcDev.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._grpPlcDev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._grpPlcDev.Location = new System.Drawing.Point(3, 3);
            this._grpPlcDev.Name = "_grpPlcDev";
            this._grpPlcDev.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this._grpPlcDev.Size = new System.Drawing.Size(1218, 139);
            this._grpPlcDev.TabIndex = 0;
            this._grpPlcDev.TabStop = false;
            this._grpPlcDev.Text = "PLC 连接（西门子 S7）";
            // 
            // _plcRows
            // 
            this._plcRows.ColumnCount = 1;
            this._plcRows.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._plcRows.Controls.Add(this._flowPlc1, 0, 0);
            this._plcRows.Controls.Add(this._flowPlc2, 0, 1);
            this._plcRows.Dock = System.Windows.Forms.DockStyle.Fill;
            this._plcRows.Location = new System.Drawing.Point(6, 20);
            this._plcRows.Margin = new System.Windows.Forms.Padding(0);
            this._plcRows.Name = "_plcRows";
            this._plcRows.RowCount = 2;
            this._plcRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._plcRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._plcRows.Size = new System.Drawing.Size(1206, 115);
            this._plcRows.TabIndex = 0;
            // 
            // _flowPlc1
            // 
            this._flowPlc1.Controls.Add(this._lblIp);
            this._flowPlc1.Controls.Add(this._txtIp);
            this._flowPlc1.Controls.Add(this._lblRack);
            this._flowPlc1.Controls.Add(this._numRack);
            this._flowPlc1.Controls.Add(this._lblSlot);
            this._flowPlc1.Controls.Add(this._numSlot);
            this._flowPlc1.Controls.Add(this._lblCpu);
            this._flowPlc1.Controls.Add(this._cboCpu);
            this._flowPlc1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowPlc1.Location = new System.Drawing.Point(0, 0);
            this._flowPlc1.Margin = new System.Windows.Forms.Padding(0);
            this._flowPlc1.Name = "_flowPlc1";
            this._flowPlc1.Size = new System.Drawing.Size(1206, 57);
            this._flowPlc1.TabIndex = 0;
            this._flowPlc1.WrapContents = false;
            // 
            // _lblIp
            // 
            this._lblIp.AutoSize = true;
            this._lblIp.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblIp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblIp.Location = new System.Drawing.Point(4, 4);
            this._lblIp.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblIp.Name = "_lblIp";
            this._lblIp.Size = new System.Drawing.Size(47, 17);
            this._lblIp.TabIndex = 0;
            this._lblIp.Text = "IP 地址";
            // 
            // _txtIp
            // 
            this._txtIp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtIp.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._txtIp.Location = new System.Drawing.Point(67, 4);
            this._txtIp.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._txtIp.Name = "_txtIp";
            this._txtIp.Size = new System.Drawing.Size(120, 23);
            this._txtIp.TabIndex = 1;
            // 
            // _lblRack
            // 
            this._lblRack.AutoSize = true;
            this._lblRack.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblRack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblRack.Location = new System.Drawing.Point(203, 4);
            this._lblRack.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblRack.Name = "_lblRack";
            this._lblRack.Size = new System.Drawing.Size(32, 17);
            this._lblRack.TabIndex = 2;
            this._lblRack.Text = "机架";
            // 
            // _numRack
            // 
            this._numRack.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._numRack.Location = new System.Drawing.Point(251, 4);
            this._numRack.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._numRack.Name = "_numRack";
            this._numRack.Size = new System.Drawing.Size(52, 23);
            this._numRack.TabIndex = 3;
            // 
            // _lblSlot
            // 
            this._lblSlot.AutoSize = true;
            this._lblSlot.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblSlot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblSlot.Location = new System.Drawing.Point(319, 4);
            this._lblSlot.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblSlot.Name = "_lblSlot";
            this._lblSlot.Size = new System.Drawing.Size(32, 17);
            this._lblSlot.TabIndex = 4;
            this._lblSlot.Text = "插槽";
            // 
            // _numSlot
            // 
            this._numSlot.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._numSlot.Location = new System.Drawing.Point(367, 4);
            this._numSlot.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._numSlot.Name = "_numSlot";
            this._numSlot.Size = new System.Drawing.Size(52, 23);
            this._numSlot.TabIndex = 5;
            this._numSlot.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // _lblCpu
            // 
            this._lblCpu.AutoSize = true;
            this._lblCpu.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblCpu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblCpu.Location = new System.Drawing.Point(435, 4);
            this._lblCpu.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblCpu.Name = "_lblCpu";
            this._lblCpu.Size = new System.Drawing.Size(32, 17);
            this._lblCpu.TabIndex = 6;
            this._lblCpu.Text = "CPU";
            // 
            // _cboCpu
            // 
            this._cboCpu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboCpu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cboCpu.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._cboCpu.Items.AddRange(new object[] {
            "S7200",
            "S7200Smart",
            "S7300",
            "S7400",
            "S71200",
            "S71500"});
            this._cboCpu.Location = new System.Drawing.Point(483, 4);
            this._cboCpu.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._cboCpu.Name = "_cboCpu";
            this._cboCpu.Size = new System.Drawing.Size(110, 25);
            this._cboCpu.TabIndex = 7;
            // 
            // _flowPlc2
            // 
            this._flowPlc2.Controls.Add(this._chkAutoConnect);
            this._flowPlc2.Controls.Add(this._lblHeartInt);
            this._flowPlc2.Controls.Add(this._numHeartInt);
            this._flowPlc2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowPlc2.Location = new System.Drawing.Point(0, 57);
            this._flowPlc2.Margin = new System.Windows.Forms.Padding(0);
            this._flowPlc2.Name = "_flowPlc2";
            this._flowPlc2.Size = new System.Drawing.Size(1206, 58);
            this._flowPlc2.TabIndex = 1;
            this._flowPlc2.WrapContents = false;
            // 
            // _chkAutoConnect
            // 
            this._chkAutoConnect.AutoSize = true;
            this._chkAutoConnect.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._chkAutoConnect.Location = new System.Drawing.Point(4, 4);
            this._chkAutoConnect.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._chkAutoConnect.Name = "_chkAutoConnect";
            this._chkAutoConnect.Size = new System.Drawing.Size(99, 21);
            this._chkAutoConnect.TabIndex = 2;
            this._chkAutoConnect.Text = "掉线自动重连";
            this._chkAutoConnect.UseVisualStyleBackColor = true;
            // 
            // _lblHeartInt
            // 
            this._lblHeartInt.AutoSize = true;
            this._lblHeartInt.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblHeartInt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblHeartInt.Location = new System.Drawing.Point(119, 4);
            this._lblHeartInt.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblHeartInt.Name = "_lblHeartInt";
            this._lblHeartInt.Size = new System.Drawing.Size(81, 17);
            this._lblHeartInt.TabIndex = 1;
            this._lblHeartInt.Text = "心跳间隔(ms)";
            // 
            // _numHeartInt
            // 
            this._numHeartInt.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._numHeartInt.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this._numHeartInt.Location = new System.Drawing.Point(216, 4);
            this._numHeartInt.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._numHeartInt.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this._numHeartInt.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this._numHeartInt.Name = "_numHeartInt";
            this._numHeartInt.Size = new System.Drawing.Size(72, 23);
            this._numHeartInt.TabIndex = 2;
            this._numHeartInt.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // _grpPrnDev
            // 
            this._grpPrnDev.BackColor = System.Drawing.Color.White;
            this._grpPrnDev.Controls.Add(this._prnRows);
            this._grpPrnDev.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpPrnDev.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._grpPrnDev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._grpPrnDev.Location = new System.Drawing.Point(3, 148);
            this._grpPrnDev.Name = "_grpPrnDev";
            this._grpPrnDev.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this._grpPrnDev.Size = new System.Drawing.Size(1218, 139);
            this._grpPrnDev.TabIndex = 1;
            this._grpPrnDev.TabStop = false;
            this._grpPrnDev.Text = "Zebra 打印机";
            // 
            // _prnRows
            // 
            this._prnRows.ColumnCount = 1;
            this._prnRows.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._prnRows.Controls.Add(this._flowPrn1, 0, 0);
            this._prnRows.Controls.Add(this._flowPrn2, 0, 1);
            this._prnRows.Dock = System.Windows.Forms.DockStyle.Fill;
            this._prnRows.Location = new System.Drawing.Point(6, 20);
            this._prnRows.Margin = new System.Windows.Forms.Padding(0);
            this._prnRows.Name = "_prnRows";
            this._prnRows.RowCount = 2;
            this._prnRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._prnRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._prnRows.Size = new System.Drawing.Size(1206, 115);
            this._prnRows.TabIndex = 0;
            // 
            // _flowPrn1
            // 
            this._flowPrn1.Controls.Add(this._lblMode);
            this._flowPrn1.Controls.Add(this._cboPrintMode);
            this._flowPrn1.Controls.Add(this._lblPrinter);
            this._flowPrn1.Controls.Add(this._cboPrinter);
            this._flowPrn1.Controls.Add(this._lblPort);
            this._flowPrn1.Controls.Add(this._numPort);
            this._flowPrn1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowPrn1.Location = new System.Drawing.Point(0, 0);
            this._flowPrn1.Margin = new System.Windows.Forms.Padding(0);
            this._flowPrn1.Name = "_flowPrn1";
            this._flowPrn1.Size = new System.Drawing.Size(1206, 57);
            this._flowPrn1.TabIndex = 0;
            this._flowPrn1.WrapContents = false;
            // 
            // _lblMode
            // 
            this._lblMode.AutoSize = true;
            this._lblMode.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblMode.Location = new System.Drawing.Point(4, 4);
            this._lblMode.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblMode.Name = "_lblMode";
            this._lblMode.Size = new System.Drawing.Size(32, 17);
            this._lblMode.TabIndex = 0;
            this._lblMode.Text = "方式";
            // 
            // _cboPrintMode
            // 
            this._cboPrintMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboPrintMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cboPrintMode.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._cboPrintMode.Items.AddRange(new object[] {
            "Windows 驱动",
            "网络 (TCP)"});
            this._cboPrintMode.Location = new System.Drawing.Point(52, 4);
            this._cboPrintMode.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._cboPrintMode.Name = "_cboPrintMode";
            this._cboPrintMode.Size = new System.Drawing.Size(150, 25);
            this._cboPrintMode.TabIndex = 1;
            this._cboPrintMode.SelectedIndexChanged += new System.EventHandler(this.cboPrintMode_SelectedIndexChanged);
            // 
            // _lblPrinter
            // 
            this._lblPrinter.AutoSize = true;
            this._lblPrinter.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblPrinter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblPrinter.Location = new System.Drawing.Point(218, 4);
            this._lblPrinter.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblPrinter.Name = "_lblPrinter";
            this._lblPrinter.Size = new System.Drawing.Size(68, 17);
            this._lblPrinter.TabIndex = 2;
            this._lblPrinter.Text = "打印机 / IP";
            // 
            // _cboPrinter
            // 
            this._cboPrinter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cboPrinter.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._cboPrinter.Location = new System.Drawing.Point(302, 4);
            this._cboPrinter.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._cboPrinter.Name = "_cboPrinter";
            this._cboPrinter.Size = new System.Drawing.Size(190, 25);
            this._cboPrinter.TabIndex = 3;
            // 
            // _lblPort
            // 
            this._lblPort.AutoSize = true;
            this._lblPort.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblPort.Location = new System.Drawing.Point(508, 4);
            this._lblPort.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblPort.Name = "_lblPort";
            this._lblPort.Size = new System.Drawing.Size(32, 17);
            this._lblPort.TabIndex = 4;
            this._lblPort.Text = "端口";
            // 
            // _numPort
            // 
            this._numPort.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._numPort.Location = new System.Drawing.Point(556, 4);
            this._numPort.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this._numPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._numPort.Name = "_numPort";
            this._numPort.Size = new System.Drawing.Size(64, 23);
            this._numPort.TabIndex = 5;
            this._numPort.Value = new decimal(new int[] {
            9100,
            0,
            0,
            0});
            // 
            // _flowPrn2
            // 
            this._flowPrn2.Controls.Add(this._btnRefresh);
            this._flowPrn2.Controls.Add(this._btnTestConn);
            this._flowPrn2.Controls.Add(this._btnTestPrint);
            this._flowPrn2.Controls.Add(this._lblPrnStatus);
            this._flowPrn2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowPrn2.Location = new System.Drawing.Point(0, 57);
            this._flowPrn2.Margin = new System.Windows.Forms.Padding(0);
            this._flowPrn2.Name = "_flowPrn2";
            this._flowPrn2.Size = new System.Drawing.Size(1206, 58);
            this._flowPrn2.TabIndex = 1;
            this._flowPrn2.WrapContents = false;
            // 
            // _btnRefresh
            // 
            this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRefresh.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnRefresh.Location = new System.Drawing.Point(4, 4);
            this._btnRefresh.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._btnRefresh.Name = "_btnRefresh";
            this._btnRefresh.Size = new System.Drawing.Size(76, 28);
            this._btnRefresh.TabIndex = 0;
            this._btnRefresh.Text = "刷新";
            this._btnRefresh.UseVisualStyleBackColor = false;
            this._btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // _btnTestConn
            // 
            this._btnTestConn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnTestConn.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnTestConn.Location = new System.Drawing.Point(96, 4);
            this._btnTestConn.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._btnTestConn.Name = "_btnTestConn";
            this._btnTestConn.Size = new System.Drawing.Size(92, 28);
            this._btnTestConn.TabIndex = 2;
            this._btnTestConn.Text = "测试连接";
            this._btnTestConn.UseVisualStyleBackColor = false;
            this._btnTestConn.Click += new System.EventHandler(this.btnTestConn_Click);
            // 
            // _btnTestPrint
            // 
            this._btnTestPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnTestPrint.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnTestPrint.Location = new System.Drawing.Point(204, 4);
            this._btnTestPrint.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._btnTestPrint.Name = "_btnTestPrint";
            this._btnTestPrint.Size = new System.Drawing.Size(100, 28);
            this._btnTestPrint.TabIndex = 1;
            this._btnTestPrint.Text = "测试打印";
            this._btnTestPrint.UseVisualStyleBackColor = false;
            this._btnTestPrint.Click += new System.EventHandler(this.btnTestPrint_Click);
            // 
            // _lblPrnStatus
            // 
            this._lblPrnStatus.AutoSize = true;
            this._lblPrnStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblPrnStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(126)))), ((int)(((byte)(136)))));
            this._lblPrnStatus.Location = new System.Drawing.Point(320, 4);
            this._lblPrnStatus.Margin = new System.Windows.Forms.Padding(4, 4, 12, 0);
            this._lblPrnStatus.Name = "_lblPrnStatus";
            this._lblPrnStatus.Size = new System.Drawing.Size(44, 17);
            this._lblPrnStatus.TabIndex = 3;
            this._lblPrnStatus.Text = "未测试";
            // 
            // _cardGuide
            // 
            this._cardGuide.BackColor = System.Drawing.Color.White;
            this._cardGuide.Controls.Add(this._lblGuide);
            this._cardGuide.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardGuide.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardGuide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardGuide.Location = new System.Drawing.Point(0, 496);
            this._cardGuide.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._cardGuide.Name = "_cardGuide";
            this._cardGuide.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardGuide.Size = new System.Drawing.Size(1240, 136);
            this._cardGuide.TabIndex = 3;
            this._cardGuide.TabStop = false;
            this._cardGuide.Text = "使用说明";
            // 
            // _lblGuide
            // 
            this._lblGuide.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblGuide.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblGuide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblGuide.Location = new System.Drawing.Point(8, 20);
            this._lblGuide.Name = "_lblGuide";
            this._lblGuide.Size = new System.Drawing.Size(1224, 108);
            this._lblGuide.TabIndex = 0;
            this._lblGuide.Text = resources.GetString("_lblGuide.Text");
            // 
            // _tabHs
            // 
            this._tabHs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this._tabHs.Controls.Add(this._pageHs);
            this._tabHs.Location = new System.Drawing.Point(4, 36);
            this._tabHs.Name = "_tabHs";
            this._tabHs.Padding = new System.Windows.Forms.Padding(6);
            this._tabHs.Size = new System.Drawing.Size(1252, 650);
            this._tabHs.TabIndex = 1;
            this._tabHs.Text = "握手信号";
            // 
            // _pageHs
            // 
            this._pageHs.ColumnCount = 1;
            this._pageHs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageHs.Controls.Add(this._cardHs, 0, 0);
            this._pageHs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pageHs.Location = new System.Drawing.Point(6, 6);
            this._pageHs.Margin = new System.Windows.Forms.Padding(0);
            this._pageHs.Name = "_pageHs";
            this._pageHs.RowCount = 1;
            this._pageHs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageHs.Size = new System.Drawing.Size(1240, 638);
            this._pageHs.TabIndex = 0;
            // 
            // _cardHs
            // 
            this._cardHs.BackColor = System.Drawing.Color.White;
            this._cardHs.Controls.Add(this._hsBox);
            this._cardHs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardHs.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardHs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardHs.Location = new System.Drawing.Point(0, 0);
            this._cardHs.Margin = new System.Windows.Forms.Padding(0);
            this._cardHs.Name = "_cardHs";
            this._cardHs.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardHs.Size = new System.Drawing.Size(1240, 638);
            this._cardHs.TabIndex = 0;
            this._cardHs.TabStop = false;
            this._cardHs.Text = "握手信号点位";
            // 
            // _hsBox
            // 
            this._hsBox.ColumnCount = 1;
            this._hsBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._hsBox.Controls.Add(this._flowSegHsTools, 0, 0);
            this._hsBox.Controls.Add(this._gridSegHs, 0, 1);
            this._hsBox.Controls.Add(this._flowCsvHsTools, 0, 2);
            this._hsBox.Controls.Add(this._gridCsvHs, 0, 3);
            this._hsBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._hsBox.Location = new System.Drawing.Point(8, 20);
            this._hsBox.Margin = new System.Windows.Forms.Padding(0);
            this._hsBox.Name = "_hsBox";
            this._hsBox.RowCount = 4;
            this._hsBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._hsBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._hsBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._hsBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._hsBox.Size = new System.Drawing.Size(1224, 610);
            this._hsBox.TabIndex = 0;
            // 
            // _flowSegHsTools
            // 
            this._flowSegHsTools.Controls.Add(this._lblSegHsTag);
            this._flowSegHsTools.Controls.Add(this._btnAddSegHs);
            this._flowSegHsTools.Controls.Add(this._btnDelSegHs);
            this._flowSegHsTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowSegHsTools.Location = new System.Drawing.Point(0, 0);
            this._flowSegHsTools.Margin = new System.Windows.Forms.Padding(0);
            this._flowSegHsTools.Name = "_flowSegHsTools";
            this._flowSegHsTools.Size = new System.Drawing.Size(1224, 34);
            this._flowSegHsTools.TabIndex = 0;
            this._flowSegHsTools.WrapContents = false;
            // 
            // _lblSegHsTag
            // 
            this._lblSegHsTag.AutoSize = true;
            this._lblSegHsTag.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblSegHsTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblSegHsTag.Location = new System.Drawing.Point(0, 8);
            this._lblSegHsTag.Margin = new System.Windows.Forms.Padding(0, 8, 24, 0);
            this._lblSegHsTag.Name = "_lblSegHsTag";
            this._lblSegHsTag.Size = new System.Drawing.Size(51, 16);
            this._lblSegHsTag.TabIndex = 0;
            this._lblSegHsTag.Text = "条码打印";
            // 
            // _btnAddSegHs
            // 
            this._btnAddSegHs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddSegHs.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._btnAddSegHs.Location = new System.Drawing.Point(75, 3);
            this._btnAddSegHs.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnAddSegHs.Name = "_btnAddSegHs";
            this._btnAddSegHs.Size = new System.Drawing.Size(66, 26);
            this._btnAddSegHs.TabIndex = 1;
            this._btnAddSegHs.Text = "新增行";
            this._btnAddSegHs.UseVisualStyleBackColor = false;
            this._btnAddSegHs.Click += new System.EventHandler(this.btnAddSegHs_Click);
            // 
            // _btnDelSegHs
            // 
            this._btnDelSegHs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDelSegHs.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._btnDelSegHs.Location = new System.Drawing.Point(147, 3);
            this._btnDelSegHs.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnDelSegHs.Name = "_btnDelSegHs";
            this._btnDelSegHs.Size = new System.Drawing.Size(66, 26);
            this._btnDelSegHs.TabIndex = 2;
            this._btnDelSegHs.Text = "删除行";
            this._btnDelSegHs.UseVisualStyleBackColor = false;
            this._btnDelSegHs.Click += new System.EventHandler(this.btnDelSegHs_Click);
            // 
            // _gridSegHs
            // 
            this._gridSegHs.AllowUserToAddRows = false;
            this._gridSegHs.AllowUserToDeleteRows = false;
            this._gridSegHs.AllowUserToResizeColumns = false;
            this._gridSegHs.AllowUserToResizeRows = false;
            dataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this._gridSegHs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle19;
            this._gridSegHs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridSegHs.BackgroundColor = System.Drawing.Color.White;
            this._gridSegHs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle20.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle20.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridSegHs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle20;
            this._gridSegHs.ColumnHeadersHeight = 26;
            this._gridSegHs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridSegHs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colSegHsRole,
            this._colSegHsName,
            this._colSegHsEnabled,
            this._colSegHsArea,
            this._colSegHsDb,
            this._colSegHsOffset,
            this._colSegHsBit});
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle21.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(226)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._gridSegHs.DefaultCellStyle = dataGridViewCellStyle21;
            this._gridSegHs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridSegHs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._gridSegHs.EnableHeadersVisualStyles = false;
            this._gridSegHs.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._gridSegHs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(196)))), ((int)(((byte)(206)))));
            this._gridSegHs.Location = new System.Drawing.Point(0, 34);
            this._gridSegHs.Margin = new System.Windows.Forms.Padding(0);
            this._gridSegHs.MultiSelect = false;
            this._gridSegHs.Name = "_gridSegHs";
            this._gridSegHs.RowHeadersVisible = false;
            this._gridSegHs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._gridSegHs.Size = new System.Drawing.Size(1224, 271);
            this._gridSegHs.TabIndex = 1;
            // 
            // _colSegHsRole
            // 
            this._colSegHsRole.DataPropertyName = "Role";
            this._colSegHsRole.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this._colSegHsRole.FillWeight = 20F;
            this._colSegHsRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colSegHsRole.HeaderText = "绑定角色";
            this._colSegHsRole.MinimumWidth = 90;
            this._colSegHsRole.Name = "_colSegHsRole";
            // 
            // _colSegHsName
            // 
            this._colSegHsName.DataPropertyName = "Name";
            this._colSegHsName.FillWeight = 34F;
            this._colSegHsName.HeaderText = "信号名称";
            this._colSegHsName.MinimumWidth = 90;
            this._colSegHsName.Name = "_colSegHsName";
            // 
            // _colSegHsEnabled
            // 
            this._colSegHsEnabled.DataPropertyName = "Enabled";
            this._colSegHsEnabled.FillWeight = 8F;
            this._colSegHsEnabled.HeaderText = "启用";
            this._colSegHsEnabled.MinimumWidth = 40;
            this._colSegHsEnabled.Name = "_colSegHsEnabled";
            // 
            // _colSegHsArea
            // 
            this._colSegHsArea.DataPropertyName = "Area";
            this._colSegHsArea.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this._colSegHsArea.FillWeight = 13F;
            this._colSegHsArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colSegHsArea.HeaderText = "区域";
            this._colSegHsArea.MinimumWidth = 55;
            this._colSegHsArea.Name = "_colSegHsArea";
            // 
            // _colSegHsDb
            // 
            this._colSegHsDb.DataPropertyName = "DbNumber";
            this._colSegHsDb.FillWeight = 11F;
            this._colSegHsDb.HeaderText = "DB号";
            this._colSegHsDb.MinimumWidth = 50;
            this._colSegHsDb.Name = "_colSegHsDb";
            // 
            // _colSegHsOffset
            // 
            this._colSegHsOffset.DataPropertyName = "ByteOffset";
            this._colSegHsOffset.FillWeight = 13F;
            this._colSegHsOffset.HeaderText = "字节";
            this._colSegHsOffset.MinimumWidth = 48;
            this._colSegHsOffset.Name = "_colSegHsOffset";
            // 
            // _colSegHsBit
            // 
            this._colSegHsBit.DataPropertyName = "BitOffset";
            this._colSegHsBit.FillWeight = 11F;
            this._colSegHsBit.HeaderText = "位";
            this._colSegHsBit.MinimumWidth = 36;
            this._colSegHsBit.Name = "_colSegHsBit";
            // 
            // _flowCsvHsTools
            // 
            this._flowCsvHsTools.Controls.Add(this._lblCsvHsTag);
            this._flowCsvHsTools.Controls.Add(this._btnAddCsvHs);
            this._flowCsvHsTools.Controls.Add(this._btnDelCsvHs);
            this._flowCsvHsTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowCsvHsTools.Location = new System.Drawing.Point(0, 305);
            this._flowCsvHsTools.Margin = new System.Windows.Forms.Padding(0);
            this._flowCsvHsTools.Name = "_flowCsvHsTools";
            this._flowCsvHsTools.Size = new System.Drawing.Size(1224, 34);
            this._flowCsvHsTools.TabIndex = 3;
            this._flowCsvHsTools.WrapContents = false;
            // 
            // _lblCsvHsTag
            // 
            this._lblCsvHsTag.AutoSize = true;
            this._lblCsvHsTag.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblCsvHsTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblCsvHsTag.Location = new System.Drawing.Point(0, 8);
            this._lblCsvHsTag.Margin = new System.Windows.Forms.Padding(0, 8, 24, 0);
            this._lblCsvHsTag.Name = "_lblCsvHsTag";
            this._lblCsvHsTag.Size = new System.Drawing.Size(51, 16);
            this._lblCsvHsTag.TabIndex = 0;
            this._lblCsvHsTag.Text = "数据采集";
            // 
            // _btnAddCsvHs
            // 
            this._btnAddCsvHs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddCsvHs.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._btnAddCsvHs.Location = new System.Drawing.Point(75, 3);
            this._btnAddCsvHs.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnAddCsvHs.Name = "_btnAddCsvHs";
            this._btnAddCsvHs.Size = new System.Drawing.Size(66, 26);
            this._btnAddCsvHs.TabIndex = 1;
            this._btnAddCsvHs.Text = "新增行";
            this._btnAddCsvHs.UseVisualStyleBackColor = false;
            this._btnAddCsvHs.Click += new System.EventHandler(this.btnAddCsvHs_Click);
            // 
            // _btnDelCsvHs
            // 
            this._btnDelCsvHs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDelCsvHs.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._btnDelCsvHs.Location = new System.Drawing.Point(147, 3);
            this._btnDelCsvHs.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnDelCsvHs.Name = "_btnDelCsvHs";
            this._btnDelCsvHs.Size = new System.Drawing.Size(66, 26);
            this._btnDelCsvHs.TabIndex = 2;
            this._btnDelCsvHs.Text = "删除行";
            this._btnDelCsvHs.UseVisualStyleBackColor = false;
            this._btnDelCsvHs.Click += new System.EventHandler(this.btnDelCsvHs_Click);
            // 
            // _gridCsvHs
            // 
            this._gridCsvHs.AllowUserToAddRows = false;
            this._gridCsvHs.AllowUserToDeleteRows = false;
            this._gridCsvHs.AllowUserToResizeColumns = false;
            this._gridCsvHs.AllowUserToResizeRows = false;
            dataGridViewCellStyle22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this._gridCsvHs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle22;
            this._gridCsvHs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridCsvHs.BackgroundColor = System.Drawing.Color.White;
            this._gridCsvHs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle23.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle23.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle23.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle23.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridCsvHs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle23;
            this._gridCsvHs.ColumnHeadersHeight = 26;
            this._gridCsvHs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridCsvHs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colCsvHsRole,
            this._colCsvHsName,
            this._colCsvHsEnabled,
            this._colCsvHsArea,
            this._colCsvHsDb,
            this._colCsvHsOffset,
            this._colCsvHsBit});
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle24.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle24.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle24.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle24.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle24.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(226)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle24.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._gridCsvHs.DefaultCellStyle = dataGridViewCellStyle24;
            this._gridCsvHs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridCsvHs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._gridCsvHs.EnableHeadersVisualStyles = false;
            this._gridCsvHs.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._gridCsvHs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(196)))), ((int)(((byte)(206)))));
            this._gridCsvHs.Location = new System.Drawing.Point(0, 339);
            this._gridCsvHs.Margin = new System.Windows.Forms.Padding(0);
            this._gridCsvHs.MultiSelect = false;
            this._gridCsvHs.Name = "_gridCsvHs";
            this._gridCsvHs.RowHeadersVisible = false;
            this._gridCsvHs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._gridCsvHs.Size = new System.Drawing.Size(1224, 271);
            this._gridCsvHs.TabIndex = 3;
            // 
            // _colCsvHsRole
            // 
            this._colCsvHsRole.DataPropertyName = "Role";
            this._colCsvHsRole.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this._colCsvHsRole.FillWeight = 20F;
            this._colCsvHsRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colCsvHsRole.HeaderText = "绑定角色";
            this._colCsvHsRole.MinimumWidth = 90;
            this._colCsvHsRole.Name = "_colCsvHsRole";
            // 
            // _colCsvHsName
            // 
            this._colCsvHsName.DataPropertyName = "Name";
            this._colCsvHsName.FillWeight = 34F;
            this._colCsvHsName.HeaderText = "信号名称";
            this._colCsvHsName.MinimumWidth = 90;
            this._colCsvHsName.Name = "_colCsvHsName";
            // 
            // _colCsvHsEnabled
            // 
            this._colCsvHsEnabled.DataPropertyName = "Enabled";
            this._colCsvHsEnabled.FillWeight = 8F;
            this._colCsvHsEnabled.HeaderText = "启用";
            this._colCsvHsEnabled.MinimumWidth = 40;
            this._colCsvHsEnabled.Name = "_colCsvHsEnabled";
            // 
            // _colCsvHsArea
            // 
            this._colCsvHsArea.DataPropertyName = "Area";
            this._colCsvHsArea.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this._colCsvHsArea.FillWeight = 13F;
            this._colCsvHsArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colCsvHsArea.HeaderText = "区域";
            this._colCsvHsArea.MinimumWidth = 55;
            this._colCsvHsArea.Name = "_colCsvHsArea";
            // 
            // _colCsvHsDb
            // 
            this._colCsvHsDb.DataPropertyName = "DbNumber";
            this._colCsvHsDb.FillWeight = 11F;
            this._colCsvHsDb.HeaderText = "DB号";
            this._colCsvHsDb.MinimumWidth = 50;
            this._colCsvHsDb.Name = "_colCsvHsDb";
            // 
            // _colCsvHsOffset
            // 
            this._colCsvHsOffset.DataPropertyName = "ByteOffset";
            this._colCsvHsOffset.FillWeight = 13F;
            this._colCsvHsOffset.HeaderText = "字节";
            this._colCsvHsOffset.MinimumWidth = 48;
            this._colCsvHsOffset.Name = "_colCsvHsOffset";
            // 
            // _colCsvHsBit
            // 
            this._colCsvHsBit.DataPropertyName = "BitOffset";
            this._colCsvHsBit.FillWeight = 11F;
            this._colCsvHsBit.HeaderText = "位";
            this._colCsvHsBit.MinimumWidth = 36;
            this._colCsvHsBit.Name = "_colCsvHsBit";
            // 
            // _tabJob1
            // 
            this._tabJob1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this._tabJob1.Controls.Add(this._pageJob1);
            this._tabJob1.Location = new System.Drawing.Point(4, 36);
            this._tabJob1.Name = "_tabJob1";
            this._tabJob1.Padding = new System.Windows.Forms.Padding(6);
            this._tabJob1.Size = new System.Drawing.Size(1252, 650);
            this._tabJob1.TabIndex = 2;
            this._tabJob1.Text = "条码打印";
            // 
            // _pageJob1
            // 
            this._pageJob1.ColumnCount = 1;
            this._pageJob1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageJob1.Controls.Add(this._cardSegGrid, 0, 0);
            this._pageJob1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pageJob1.Location = new System.Drawing.Point(6, 6);
            this._pageJob1.Margin = new System.Windows.Forms.Padding(0);
            this._pageJob1.Name = "_pageJob1";
            this._pageJob1.RowCount = 1;
            this._pageJob1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageJob1.Size = new System.Drawing.Size(1240, 638);
            this._pageJob1.TabIndex = 0;
            // 
            // _cardSegGrid
            // 
            this._cardSegGrid.BackColor = System.Drawing.Color.White;
            this._cardSegGrid.Controls.Add(this._segGridBox);
            this._cardSegGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardSegGrid.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardSegGrid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardSegGrid.Location = new System.Drawing.Point(0, 0);
            this._cardSegGrid.Margin = new System.Windows.Forms.Padding(0);
            this._cardSegGrid.Name = "_cardSegGrid";
            this._cardSegGrid.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardSegGrid.Size = new System.Drawing.Size(1240, 638);
            this._cardSegGrid.TabIndex = 1;
            this._cardSegGrid.TabStop = false;
            this._cardSegGrid.Text = "条码数据段";
            // 
            // _segGridBox
            // 
            this._segGridBox.ColumnCount = 1;
            this._segGridBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._segGridBox.Controls.Add(this._flowSegTools, 0, 0);
            this._segGridBox.Controls.Add(this._gridSegments, 0, 1);
            this._segGridBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._segGridBox.Location = new System.Drawing.Point(8, 20);
            this._segGridBox.Margin = new System.Windows.Forms.Padding(0);
            this._segGridBox.Name = "_segGridBox";
            this._segGridBox.RowCount = 2;
            this._segGridBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._segGridBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._segGridBox.Size = new System.Drawing.Size(1224, 610);
            this._segGridBox.TabIndex = 0;
            // 
            // _flowSegTools
            // 
            this._flowSegTools.Controls.Add(this._btnAddSeg);
            this._flowSegTools.Controls.Add(this._btnDelSeg);
            this._flowSegTools.Controls.Add(this._lblBcStation);
            this._flowSegTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowSegTools.Location = new System.Drawing.Point(0, 0);
            this._flowSegTools.Margin = new System.Windows.Forms.Padding(0);
            this._flowSegTools.Name = "_flowSegTools";
            this._flowSegTools.Size = new System.Drawing.Size(1224, 34);
            this._flowSegTools.TabIndex = 0;
            this._flowSegTools.WrapContents = false;
            // 
            // _btnAddSeg
            // 
            this._btnAddSeg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddSeg.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnAddSeg.Location = new System.Drawing.Point(0, 3);
            this._btnAddSeg.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnAddSeg.Name = "_btnAddSeg";
            this._btnAddSeg.Size = new System.Drawing.Size(68, 28);
            this._btnAddSeg.TabIndex = 0;
            this._btnAddSeg.Text = "新增段";
            this._btnAddSeg.UseVisualStyleBackColor = false;
            this._btnAddSeg.Click += new System.EventHandler(this.btnAddSeg_Click);
            // 
            // _btnDelSeg
            // 
            this._btnDelSeg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDelSeg.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnDelSeg.Location = new System.Drawing.Point(74, 3);
            this._btnDelSeg.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnDelSeg.Name = "_btnDelSeg";
            this._btnDelSeg.Size = new System.Drawing.Size(68, 28);
            this._btnDelSeg.TabIndex = 1;
            this._btnDelSeg.Text = "删除段";
            this._btnDelSeg.UseVisualStyleBackColor = false;
            this._btnDelSeg.Click += new System.EventHandler(this.btnDelSeg_Click);
            // 
            // _lblBcStation
            // 
            this._lblBcStation.AutoSize = true;
            this._lblBcStation.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblBcStation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(180)))));
            this._lblBcStation.Location = new System.Drawing.Point(296, 9);
            this._lblBcStation.Margin = new System.Windows.Forms.Padding(24, 9, 0, 0);
            this._lblBcStation.Name = "_lblBcStation";
            this._lblBcStation.Size = new System.Drawing.Size(142, 17);
            this._lblBcStation.TabIndex = 7;
            this._lblBcStation.Text = "当前站：第1站 Station1";
            // 
            // _gridSegments
            // 
            this._gridSegments.AllowUserToAddRows = false;
            this._gridSegments.AllowUserToDeleteRows = false;
            this._gridSegments.AllowUserToResizeColumns = false;
            this._gridSegments.AllowUserToResizeRows = false;
            dataGridViewCellStyle25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this._gridSegments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle25;
            this._gridSegments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridSegments.BackgroundColor = System.Drawing.Color.White;
            this._gridSegments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle26.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle26.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle26.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle26.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle26.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle26.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridSegments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle26;
            this._gridSegments.ColumnHeadersHeight = 26;
            this._gridSegments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridSegments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colSegEnabled,
            this._colSegName,
            this._colSegArea,
            this._colSegDb,
            this._colSegOffset,
            this._colSegType,
            this._colSegLen,
            this._colSegBit});
            dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle27.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle27.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle27.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle27.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle27.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(226)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle27.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._gridSegments.DefaultCellStyle = dataGridViewCellStyle27;
            this._gridSegments.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridSegments.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._gridSegments.EnableHeadersVisualStyles = false;
            this._gridSegments.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._gridSegments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(196)))), ((int)(((byte)(206)))));
            this._gridSegments.Location = new System.Drawing.Point(0, 34);
            this._gridSegments.Margin = new System.Windows.Forms.Padding(0);
            this._gridSegments.MultiSelect = false;
            this._gridSegments.Name = "_gridSegments";
            this._gridSegments.RowHeadersVisible = false;
            this._gridSegments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._gridSegments.Size = new System.Drawing.Size(1224, 576);
            this._gridSegments.TabIndex = 1;
            // 
            // _colSegEnabled
            // 
            this._colSegEnabled.DataPropertyName = "Enabled";
            this._colSegEnabled.FillWeight = 8F;
            this._colSegEnabled.HeaderText = "启用";
            this._colSegEnabled.MinimumWidth = 40;
            this._colSegEnabled.Name = "_colSegEnabled";
            // 
            // _colSegName
            // 
            this._colSegName.DataPropertyName = "Name";
            this._colSegName.FillWeight = 26F;
            this._colSegName.HeaderText = "段名称";
            this._colSegName.MinimumWidth = 70;
            this._colSegName.Name = "_colSegName";
            // 
            // _colSegArea
            // 
            this._colSegArea.DataPropertyName = "Area";
            this._colSegArea.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this._colSegArea.FillWeight = 12F;
            this._colSegArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colSegArea.HeaderText = "区域";
            this._colSegArea.MinimumWidth = 55;
            this._colSegArea.Name = "_colSegArea";
            // 
            // _colSegDb
            // 
            this._colSegDb.DataPropertyName = "DbNumber";
            this._colSegDb.FillWeight = 10F;
            this._colSegDb.HeaderText = "DB号";
            this._colSegDb.MinimumWidth = 50;
            this._colSegDb.Name = "_colSegDb";
            // 
            // _colSegOffset
            // 
            this._colSegOffset.DataPropertyName = "ByteOffset";
            this._colSegOffset.FillWeight = 12F;
            this._colSegOffset.HeaderText = "字节";
            this._colSegOffset.MinimumWidth = 50;
            this._colSegOffset.Name = "_colSegOffset";
            // 
            // _colSegType
            // 
            this._colSegType.DataPropertyName = "DataType";
            this._colSegType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this._colSegType.FillWeight = 14F;
            this._colSegType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colSegType.HeaderText = "类型";
            this._colSegType.MinimumWidth = 65;
            this._colSegType.Name = "_colSegType";
            // 
            // _colSegLen
            // 
            this._colSegLen.DataPropertyName = "Length";
            this._colSegLen.FillWeight = 8F;
            this._colSegLen.HeaderText = "长";
            this._colSegLen.MinimumWidth = 40;
            this._colSegLen.Name = "_colSegLen";
            // 
            // _colSegBit
            // 
            this._colSegBit.DataPropertyName = "BitOffset";
            this._colSegBit.FillWeight = 8F;
            this._colSegBit.HeaderText = "位";
            this._colSegBit.MinimumWidth = 36;
            this._colSegBit.Name = "_colSegBit";
            // 
            // _tabJob2
            // 
            this._tabJob2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this._tabJob2.Controls.Add(this._job2Root);
            this._tabJob2.Location = new System.Drawing.Point(4, 36);
            this._tabJob2.Name = "_tabJob2";
            this._tabJob2.Padding = new System.Windows.Forms.Padding(6);
            this._tabJob2.Size = new System.Drawing.Size(1252, 650);
            this._tabJob2.TabIndex = 3;
            this._tabJob2.Text = "数据采集";
            // 
            // _job2Root
            // 
            this._job2Root.ColumnCount = 1;
            this._job2Root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._job2Root.Controls.Add(this._lblCsvStation, 0, 0);
            this._job2Root.Controls.Add(this._job2Body, 0, 1);
            this._job2Root.Dock = System.Windows.Forms.DockStyle.Fill;
            this._job2Root.Location = new System.Drawing.Point(6, 6);
            this._job2Root.Margin = new System.Windows.Forms.Padding(0);
            this._job2Root.Name = "_job2Root";
            this._job2Root.RowCount = 2;
            this._job2Root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._job2Root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._job2Root.Size = new System.Drawing.Size(1240, 638);
            this._job2Root.TabIndex = 0;
            // 
            // _job2Body
            // 
            this._job2Body.Controls.Add(this._pageJob2);
            this._job2Body.Controls.Add(this._pageJob2S2);
            this._job2Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this._job2Body.Location = new System.Drawing.Point(0, 30);
            this._job2Body.Margin = new System.Windows.Forms.Padding(0);
            this._job2Body.Name = "_job2Body";
            this._job2Body.Size = new System.Drawing.Size(1240, 608);
            this._job2Body.TabIndex = 1;
            // 
            // _pageJob2S2
            // 
            this._pageJob2S2.ColumnCount = 2;
            this._pageJob2S2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this._pageJob2S2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this._pageJob2S2.Controls.Add(this._cardCollectS2, 0, 0);
            this._pageJob2S2.Controls.Add(this._s2Base, 0, 1);
            this._pageJob2S2.SetColumnSpan(this._s2Base, 2);
            this._pageJob2S2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pageJob2S2.Location = new System.Drawing.Point(0, 0);
            this._pageJob2S2.Margin = new System.Windows.Forms.Padding(0);
            this._pageJob2S2.Name = "_pageJob2S2";
            this._pageJob2S2.RowCount = 2;
            this._pageJob2S2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 188F));
            this._pageJob2S2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageJob2S2.Size = new System.Drawing.Size(1240, 608);
            this._pageJob2S2.TabIndex = 1;
            this._pageJob2S2.Visible = false;
            // 
            // _s2Base
            // 
            this._s2Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this._s2Base.Location = new System.Drawing.Point(0, 188);
            this._s2Base.Margin = new System.Windows.Forms.Padding(0);
            this._s2Base.Name = "_s2Base";
            this._s2Base.Size = new System.Drawing.Size(1240, 420);
            this._s2Base.TabIndex = 1;
            // 
            // _cardCollectS2
            // 
            this._cardCollectS2.BackColor = System.Drawing.Color.White;
            this._cardCollectS2.Controls.Add(this._s2Host);
            this._cardCollectS2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardCollectS2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardCollectS2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardCollectS2.Location = new System.Drawing.Point(0, 0);
            this._cardCollectS2.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this._cardCollectS2.Name = "_cardCollectS2";
            this._cardCollectS2.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardCollectS2.Size = new System.Drawing.Size(738, 188);
            this._cardCollectS2.TabIndex = 0;
            this._cardCollectS2.TabStop = false;
            this._cardCollectS2.Text = "产品数量与条码行";
            // 
            // _s2Host
            // 
            this._s2Host.ColumnCount = 1;
            this._s2Host.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._s2Host.Controls.Add(this._gridSnPoints, 0, 0);
            this._s2Host.Dock = System.Windows.Forms.DockStyle.Fill;
            this._s2Host.Location = new System.Drawing.Point(8, 20);
            this._s2Host.Margin = new System.Windows.Forms.Padding(0);
            this._s2Host.Name = "_s2Host";
            this._s2Host.RowCount = 1;
            this._s2Host.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._s2Host.Size = new System.Drawing.Size(722, 160);
            this._s2Host.TabIndex = 0;
            // 
            // _gridSnPoints
            // 
            this._gridSnPoints.AllowUserToAddRows = false;
            this._gridSnPoints.AllowUserToDeleteRows = false;
            this._gridSnPoints.AllowUserToResizeColumns = true;
            this._gridSnPoints.AllowUserToResizeRows = false;
            this._gridSnPoints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridSnPoints.BackgroundColor = System.Drawing.Color.White;
            this._gridSnPoints.ColumnHeadersHeight = 26;
            this._gridSnPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridSnPoints.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colSnEnabled,
            this._colSnRow,
            this._colSnArea,
            this._colSnDb,
            this._colSnOffset,
            this._colSnType,
            this._colSnLen,
            this._colSnBit});
            this._gridSnPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridSnPoints.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._gridSnPoints.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._gridSnPoints.Location = new System.Drawing.Point(0, 0);
            this._gridSnPoints.Margin = new System.Windows.Forms.Padding(0);
            this._gridSnPoints.MultiSelect = false;
            this._gridSnPoints.Name = "_gridSnPoints";
            this._gridSnPoints.RowHeadersVisible = false;
            this._gridSnPoints.RowTemplate.Height = 24;
            this._gridSnPoints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._gridSnPoints.Size = new System.Drawing.Size(722, 160);
            this._gridSnPoints.TabIndex = 0;
            this._gridSnPoints.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.gridSnPoints_CellBeginEdit);
            // 
            // _colSnEnabled
            // 
            this._colSnEnabled.DataPropertyName = "Enabled";
            this._colSnEnabled.FillWeight = 30F;
            this._colSnEnabled.HeaderText = "启用";
            this._colSnEnabled.MinimumWidth = 40;
            this._colSnEnabled.Name = "_colSnEnabled";
            // 
            // _colSnRow
            // 
            this._colSnRow.DataPropertyName = "Name";
            this._colSnRow.FillWeight = 42F;
            this._colSnRow.HeaderText = "条码名称";
            this._colSnRow.MinimumWidth = 70;
            this._colSnRow.Name = "_colSnRow";
            // 
            // _colSnArea
            // 
            this._colSnArea.DataPropertyName = "Area";
            this._colSnArea.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this._colSnArea.FillWeight = 40F;
            this._colSnArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colSnArea.HeaderText = "区域";
            this._colSnArea.MinimumWidth = 55;
            this._colSnArea.Name = "_colSnArea";
            // 
            // _colSnDb
            // 
            this._colSnDb.DataPropertyName = "DbNumber";
            this._colSnDb.FillWeight = 36F;
            this._colSnDb.HeaderText = "DB号";
            this._colSnDb.MinimumWidth = 50;
            this._colSnDb.Name = "_colSnDb";
            // 
            // _colSnOffset
            // 
            this._colSnOffset.DataPropertyName = "ByteOffset";
            this._colSnOffset.FillWeight = 42F;
            this._colSnOffset.HeaderText = "字节";
            this._colSnOffset.MinimumWidth = 50;
            this._colSnOffset.Name = "_colSnOffset";
            // 
            // _colSnType
            // 
            this._colSnType.DataPropertyName = "DataType";
            this._colSnType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this._colSnType.FillWeight = 56F;
            this._colSnType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colSnType.HeaderText = "类型";
            this._colSnType.MinimumWidth = 70;
            this._colSnType.Name = "_colSnType";
            // 
            // _colSnLen
            // 
            this._colSnLen.DataPropertyName = "Length";
            this._colSnLen.FillWeight = 36F;
            this._colSnLen.HeaderText = "长度";
            this._colSnLen.MinimumWidth = 45;
            this._colSnLen.Name = "_colSnLen";
            // 
            // _colSnBit
            // 
            this._colSnBit.DataPropertyName = "BitOffset";
            this._colSnBit.FillWeight = 30F;
            this._colSnBit.HeaderText = "位";
            this._colSnBit.MinimumWidth = 36;
            this._colSnBit.Name = "_colSnBit";
            // 
            // 
            // _pageJob2
            // 
            this._pageJob2.ColumnCount = 2;
            this._pageJob2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this._pageJob2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this._pageJob2.Controls.Add(this._cardFields, 0, 0);
            this._pageJob2.Controls.Add(this._cardCsvSet, 1, 0);
            this._pageJob2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pageJob2.Location = new System.Drawing.Point(0, 0);
            this._pageJob2.Margin = new System.Windows.Forms.Padding(0);
            this._pageJob2.Name = "_pageJob2";
            this._pageJob2.RowCount = 1;
            this._pageJob2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageJob2.Size = new System.Drawing.Size(1240, 608);
            this._pageJob2.TabIndex = 0;
            // 
            // _cardFields
            // 
            this._cardFields.BackColor = System.Drawing.Color.White;
            this._cardFields.Controls.Add(this._fldGridBox);
            this._cardFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardFields.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardFields.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardFields.Location = new System.Drawing.Point(0, 0);
            this._cardFields.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this._cardFields.Name = "_cardFields";
            this._cardFields.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardFields.Size = new System.Drawing.Size(738, 608);
            this._cardFields.TabIndex = 2;
            this._cardFields.TabStop = false;
            this._cardFields.Text = "产品数据字段";
            // 
            // _fldGridBox
            // 
            this._fldGridBox.ColumnCount = 1;
            this._fldGridBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._fldGridBox.Controls.Add(this._flowFldTools, 0, 0);
            this._fldGridBox.Controls.Add(this._gridFields, 0, 1);
            this._fldGridBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._fldGridBox.Location = new System.Drawing.Point(8, 20);
            this._fldGridBox.Margin = new System.Windows.Forms.Padding(0);
            this._fldGridBox.Name = "_fldGridBox";
            this._fldGridBox.RowCount = 2;
            this._fldGridBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._fldGridBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._fldGridBox.Size = new System.Drawing.Size(722, 580);
            this._fldGridBox.TabIndex = 0;
            // 
            // _flowFldTools
            // 
            this._flowFldTools.Controls.Add(this._btnAddFld);
            this._flowFldTools.Controls.Add(this._btnDelFld);
            this._flowFldTools.Controls.Add(this._btnUp);
            this._flowFldTools.Controls.Add(this._btnDown);
            this._flowFldTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowFldTools.Location = new System.Drawing.Point(0, 0);
            this._flowFldTools.Margin = new System.Windows.Forms.Padding(0);
            this._flowFldTools.Name = "_flowFldTools";
            this._flowFldTools.Size = new System.Drawing.Size(722, 34);
            this._flowFldTools.TabIndex = 0;
            this._flowFldTools.WrapContents = false;
            // 
            // _btnAddFld
            // 
            this._btnAddFld.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddFld.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnAddFld.Location = new System.Drawing.Point(0, 3);
            this._btnAddFld.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnAddFld.Name = "_btnAddFld";
            this._btnAddFld.Size = new System.Drawing.Size(78, 28);
            this._btnAddFld.TabIndex = 0;
            this._btnAddFld.Text = "新增行";
            this._btnAddFld.UseVisualStyleBackColor = false;
            this._btnAddFld.Click += new System.EventHandler(this.btnAddFld_Click);
            // 
            // _btnDelFld
            // 
            this._btnDelFld.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDelFld.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnDelFld.Location = new System.Drawing.Point(84, 3);
            this._btnDelFld.Margin = new System.Windows.Forms.Padding(0, 3, 16, 0);
            this._btnDelFld.Name = "_btnDelFld";
            this._btnDelFld.Size = new System.Drawing.Size(78, 28);
            this._btnDelFld.TabIndex = 1;
            this._btnDelFld.Text = "删除行";
            this._btnDelFld.UseVisualStyleBackColor = false;
            this._btnDelFld.Click += new System.EventHandler(this.btnDelFld_Click);
            // 
            // _btnUp
            // 
            this._btnUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnUp.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnUp.Location = new System.Drawing.Point(178, 3);
            this._btnUp.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnUp.Name = "_btnUp";
            this._btnUp.Size = new System.Drawing.Size(58, 28);
            this._btnUp.TabIndex = 4;
            this._btnUp.Text = "上移";
            this._btnUp.UseVisualStyleBackColor = false;
            this._btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // _btnDown
            // 
            this._btnDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDown.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnDown.Location = new System.Drawing.Point(242, 3);
            this._btnDown.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this._btnDown.Name = "_btnDown";
            this._btnDown.Size = new System.Drawing.Size(58, 28);
            this._btnDown.TabIndex = 5;
            this._btnDown.Text = "下移";
            this._btnDown.UseVisualStyleBackColor = false;
            this._btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // _lblCsvStation
            // 
            this._lblCsvStation.AutoSize = true;
            this._lblCsvStation.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblCsvStation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(180)))));
            this._lblCsvStation.Location = new System.Drawing.Point(4, 7);
            this._lblCsvStation.Margin = new System.Windows.Forms.Padding(4, 7, 0, 0);
            this._lblCsvStation.Name = "_lblCsvStation";
            this._lblCsvStation.Size = new System.Drawing.Size(142, 17);
            this._lblCsvStation.TabIndex = 0;
            this._lblCsvStation.Text = "当前站：第1站 Station1";
            // 
            // _gridFields
            // 
            this._gridFields.AllowUserToAddRows = false;
            this._gridFields.AllowUserToDeleteRows = false;
            this._gridFields.AllowUserToResizeColumns = true;
            this._gridFields.AllowUserToResizeRows = false;
            dataGridViewCellStyle28.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this._gridFields.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle28;
            this._gridFields.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this._gridFields.BackgroundColor = System.Drawing.Color.White;
            this._gridFields.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle29.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle29.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle29.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle29.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle29.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle29.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle29.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridFields.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle29;
            this._gridFields.ColumnHeadersHeight = 26;
            this._gridFields.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridFields.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colFldEnabled,
            this._colFldName,
            this._colFldUnit,
            this._colFldFactor,
            this._colFldMerge,
            this._colFldArea,
            this._colFldDb,
            this._colFldOffset,
            this._colFldType,
            this._colFldLen,
            this._colFldBit});
            dataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle30.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle30.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle30.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle30.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle30.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(226)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle30.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._gridFields.DefaultCellStyle = dataGridViewCellStyle30;
            this._gridFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridFields.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._gridFields.EnableHeadersVisualStyles = false;
            this._gridFields.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._gridFields.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(196)))), ((int)(((byte)(206)))));
            this._gridFields.Location = new System.Drawing.Point(0, 34);
            this._gridFields.Margin = new System.Windows.Forms.Padding(0);
            this._gridFields.MultiSelect = false;
            this._gridFields.Name = "_gridFields";
            this._gridFields.RowHeadersVisible = false;
            this._gridFields.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._gridFields.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._gridFields.Size = new System.Drawing.Size(722, 546);
            this._gridFields.TabIndex = 1;
            this._gridFields.Resize += new System.EventHandler(this.gridFields_Resize);
            // 
            // _colFldEnabled
            // 
            this._colFldEnabled.DataPropertyName = "Enabled";
            this._colFldEnabled.FillWeight = 8F;
            this._colFldEnabled.HeaderText = "启用";
            this._colFldEnabled.MinimumWidth = 40;
            this._colFldEnabled.Name = "_colFldEnabled";
            this._colFldEnabled.Width = 52;
            // 
            // _colFldName
            // 
            this._colFldName.DataPropertyName = "Name";
            this._colFldName.FillWeight = 22F;
            this._colFldName.HeaderText = "列名";
            this._colFldName.MinimumWidth = 70;
            this._colFldName.Name = "_colFldName";
            this._colFldName.Width = 142;
            // 
            // _colFldUnit
            // 
            this._colFldUnit.DataPropertyName = "Unit";
            this._colFldUnit.FillWeight = 10F;
            this._colFldUnit.HeaderText = "单位";
            this._colFldUnit.MinimumWidth = 55;
            this._colFldUnit.Name = "_colFldUnit";
            this._colFldUnit.Width = 64;
            // 
            // _colFldFactor
            // 
            this._colFldFactor.DataPropertyName = "Factor";
            this._colFldFactor.FillWeight = 9F;
            this._colFldFactor.HeaderText = "系数";
            this._colFldFactor.MinimumWidth = 50;
            this._colFldFactor.Name = "_colFldFactor";
            this._colFldFactor.Width = 57;
            // 
            // _colFldMerge
            // 
            this._colFldMerge.DataPropertyName = "MergeRows";
            this._colFldMerge.FillWeight = 9F;
            this._colFldMerge.HeaderText = "合并";
            this._colFldMerge.MinimumWidth = 45;
            this._colFldMerge.Name = "_colFldMerge";
            this._colFldMerge.Visible = false;
            this._colFldMerge.Width = 55;
            // 
            // _colFldArea
            // 
            this._colFldArea.DataPropertyName = "Area";
            this._colFldArea.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this._colFldArea.FillWeight = 12F;
            this._colFldArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colFldArea.HeaderText = "区域";
            this._colFldArea.MinimumWidth = 55;
            this._colFldArea.Name = "_colFldArea";
            this._colFldArea.Width = 77;
            // 
            // _colFldDb
            // 
            this._colFldDb.DataPropertyName = "DbNumber";
            this._colFldDb.FillWeight = 10F;
            this._colFldDb.HeaderText = "DB号";
            this._colFldDb.MinimumWidth = 50;
            this._colFldDb.Name = "_colFldDb";
            this._colFldDb.Width = 64;
            // 
            // _colFldOffset
            // 
            this._colFldOffset.DataPropertyName = "ByteOffset";
            this._colFldOffset.FillWeight = 12F;
            this._colFldOffset.HeaderText = "字节";
            this._colFldOffset.MinimumWidth = 50;
            this._colFldOffset.Name = "_colFldOffset";
            this._colFldOffset.Width = 77;
            // 
            // _colFldType
            // 
            this._colFldType.DataPropertyName = "DataType";
            this._colFldType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this._colFldType.FillWeight = 14F;
            this._colFldType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._colFldType.HeaderText = "类型";
            this._colFldType.MinimumWidth = 65;
            this._colFldType.Name = "_colFldType";
            this._colFldType.Width = 89;
            // 
            // _colFldLen
            // 
            this._colFldLen.DataPropertyName = "Length";
            this._colFldLen.FillWeight = 8F;
            this._colFldLen.HeaderText = "长";
            this._colFldLen.MinimumWidth = 40;
            this._colFldLen.Name = "_colFldLen";
            this._colFldLen.Width = 51;
            // 
            // _colFldBit
            // 
            this._colFldBit.DataPropertyName = "BitOffset";
            this._colFldBit.FillWeight = 8F;
            this._colFldBit.HeaderText = "位";
            this._colFldBit.MinimumWidth = 36;
            this._colFldBit.Name = "_colFldBit";
            this._colFldBit.Width = 49;
            // 
            // _cardCsvSet
            // 
            this._cardCsvSet.BackColor = System.Drawing.Color.White;
            this._cardCsvSet.Controls.Add(this._csvSetBox);
            this._cardCsvSet.Dock = System.Windows.Forms.DockStyle.Top;
            this._cardCsvSet.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardCsvSet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardCsvSet.Location = new System.Drawing.Point(744, 0);
            this._cardCsvSet.Margin = new System.Windows.Forms.Padding(0);
            this._cardCsvSet.Name = "_cardCsvSet";
            this._cardCsvSet.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardCsvSet.Size = new System.Drawing.Size(496, 188);
            this._cardCsvSet.TabIndex = 1;
            this._cardCsvSet.TabStop = false;
            this._cardCsvSet.Text = "Excel 保存设置";
            // 
            // _csvSetBox
            // 
            this._csvSetBox.ColumnCount = 1;
            this._csvSetBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._csvSetBox.Controls.Add(this._flowCsv1, 0, 0);
            this._csvSetBox.Controls.Add(this._flowCsv2, 0, 1);
            this._csvSetBox.Controls.Add(this._flowCsv3, 0, 2);
            this._csvSetBox.Controls.Add(this._lblCsvHint, 0, 3);
            this._csvSetBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._csvSetBox.Location = new System.Drawing.Point(8, 20);
            this._csvSetBox.Margin = new System.Windows.Forms.Padding(0);
            this._csvSetBox.Name = "_csvSetBox";
            this._csvSetBox.RowCount = 4;
            this._csvSetBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._csvSetBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._csvSetBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._csvSetBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._csvSetBox.Size = new System.Drawing.Size(480, 160);
            this._csvSetBox.TabIndex = 0;
            // 
            // _flowCsv1
            // 
            this._flowCsv1.Controls.Add(this._lblCsvDir);
            this._flowCsv1.Controls.Add(this._txtCsvDir);
            this._flowCsv1.Controls.Add(this._btnBrowse);
            this._flowCsv1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowCsv1.Location = new System.Drawing.Point(0, 0);
            this._flowCsv1.Margin = new System.Windows.Forms.Padding(0);
            this._flowCsv1.Name = "_flowCsv1";
            this._flowCsv1.Size = new System.Drawing.Size(480, 30);
            this._flowCsv1.TabIndex = 0;
            this._flowCsv1.WrapContents = false;
            // 
            // _lblCsvDir
            // 
            this._lblCsvDir.AutoSize = true;
            this._lblCsvDir.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblCsvDir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblCsvDir.Location = new System.Drawing.Point(0, 7);
            this._lblCsvDir.Margin = new System.Windows.Forms.Padding(0, 7, 4, 0);
            this._lblCsvDir.Name = "_lblCsvDir";
            this._lblCsvDir.Size = new System.Drawing.Size(32, 17);
            this._lblCsvDir.TabIndex = 0;
            this._lblCsvDir.Text = "目录";
            // 
            // _txtCsvDir
            // 
            this._txtCsvDir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtCsvDir.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._txtCsvDir.Location = new System.Drawing.Point(36, 3);
            this._txtCsvDir.Margin = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this._txtCsvDir.Name = "_txtCsvDir";
            this._txtCsvDir.Size = new System.Drawing.Size(270, 23);
            this._txtCsvDir.TabIndex = 1;
            // 
            // _btnBrowse
            // 
            this._btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnBrowse.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnBrowse.Location = new System.Drawing.Point(310, 2);
            this._btnBrowse.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this._btnBrowse.Name = "_btnBrowse";
            this._btnBrowse.Size = new System.Drawing.Size(60, 26);
            this._btnBrowse.TabIndex = 2;
            this._btnBrowse.Text = "浏览…";
            this._btnBrowse.UseVisualStyleBackColor = false;
            this._btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // _flowCsv2
            // 
            this._flowCsv2.Controls.Add(this._lblCsvName);
            this._flowCsv2.Controls.Add(this._txtCsvName);
            this._flowCsv2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowCsv2.Location = new System.Drawing.Point(0, 30);
            this._flowCsv2.Margin = new System.Windows.Forms.Padding(0);
            this._flowCsv2.Name = "_flowCsv2";
            this._flowCsv2.Size = new System.Drawing.Size(480, 30);
            this._flowCsv2.TabIndex = 1;
            this._flowCsv2.WrapContents = false;
            // 
            // _lblCsvName
            // 
            this._lblCsvName.AutoSize = true;
            this._lblCsvName.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblCsvName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblCsvName.Location = new System.Drawing.Point(0, 7);
            this._lblCsvName.Margin = new System.Windows.Forms.Padding(0, 7, 4, 0);
            this._lblCsvName.Name = "_lblCsvName";
            this._lblCsvName.Size = new System.Drawing.Size(44, 17);
            this._lblCsvName.TabIndex = 0;
            this._lblCsvName.Text = "文件名";
            // 
            // _txtCsvName
            // 
            this._txtCsvName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtCsvName.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._txtCsvName.Location = new System.Drawing.Point(48, 3);
            this._txtCsvName.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this._txtCsvName.Name = "_txtCsvName";
            this._txtCsvName.Size = new System.Drawing.Size(290, 23);
            this._txtCsvName.TabIndex = 1;
            // 
            // _flowCsv3
            // 
            this._flowCsv3.Controls.Add(this._chkAppend);
            this._flowCsv3.Controls.Add(this._chkHeader);
            this._flowCsv3.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowCsv3.Location = new System.Drawing.Point(0, 60);
            this._flowCsv3.Margin = new System.Windows.Forms.Padding(0);
            this._flowCsv3.Name = "_flowCsv3";
            this._flowCsv3.Size = new System.Drawing.Size(480, 30);
            this._flowCsv3.TabIndex = 2;
            this._flowCsv3.WrapContents = false;
            // 
            // _chkAppend
            // 
            this._chkAppend.AutoSize = true;
            this._chkAppend.Checked = true;
            this._chkAppend.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkAppend.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._chkAppend.Location = new System.Drawing.Point(0, 6);
            this._chkAppend.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this._chkAppend.Name = "_chkAppend";
            this._chkAppend.Size = new System.Drawing.Size(75, 21);
            this._chkAppend.TabIndex = 0;
            this._chkAppend.Text = "追加写入";
            this._chkAppend.UseVisualStyleBackColor = true;
            // 
            // _chkHeader
            // 
            this._chkHeader.AutoSize = true;
            this._chkHeader.Checked = true;
            this._chkHeader.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkHeader.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._chkHeader.Location = new System.Drawing.Point(89, 6);
            this._chkHeader.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._chkHeader.Name = "_chkHeader";
            this._chkHeader.Size = new System.Drawing.Size(75, 21);
            this._chkHeader.TabIndex = 1;
            this._chkHeader.Text = "包含表头";
            this._chkHeader.UseVisualStyleBackColor = true;
            // 
            // _lblCsvHint
            // 
            this._lblCsvHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCsvHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblCsvHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblCsvHint.Location = new System.Drawing.Point(0, 94);
            this._lblCsvHint.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this._lblCsvHint.Name = "_lblCsvHint";
            this._lblCsvHint.Size = new System.Drawing.Size(480, 66);
            this._lblCsvHint.TabIndex = 3;
            this._lblCsvHint.Text = "文件名可用 {yyyy}{MM}{dd} 表示日期，时间取本机时间，自动保存为 .xlsx。";
            // 
            // _tabSim
            // 
            this._tabSim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this._tabSim.Controls.Add(this._pageSim);
            this._tabSim.Location = new System.Drawing.Point(4, 36);
            this._tabSim.Name = "_tabSim";
            this._tabSim.Padding = new System.Windows.Forms.Padding(6);
            this._tabSim.Size = new System.Drawing.Size(1252, 650);
            this._tabSim.TabIndex = 4;
            this._tabSim.Text = "调试";
            // 
            // _pageSim
            // 
            this._pageSim.ColumnCount = 1;
            this._pageSim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageSim.Controls.Add(this._cardSim, 0, 0);
            this._pageSim.Controls.Add(this._cardSimSignals, 0, 1);
            this._pageSim.Controls.Add(this._cardSimHelp, 0, 2);
            this._pageSim.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pageSim.Location = new System.Drawing.Point(6, 6);
            this._pageSim.Margin = new System.Windows.Forms.Padding(0);
            this._pageSim.Name = "_pageSim";
            this._pageSim.RowCount = 3;
            this._pageSim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this._pageSim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 316F));
            this._pageSim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageSim.Size = new System.Drawing.Size(1240, 638);
            this._pageSim.TabIndex = 0;
            // 
            // _cardSim
            // 
            this._cardSim.BackColor = System.Drawing.Color.White;
            this._cardSim.Controls.Add(this._simBox);
            this._cardSim.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardSim.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardSim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardSim.Location = new System.Drawing.Point(0, 0);
            this._cardSim.Margin = new System.Windows.Forms.Padding(0);
            this._cardSim.Name = "_cardSim";
            this._cardSim.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardSim.Size = new System.Drawing.Size(1240, 78);
            this._cardSim.TabIndex = 2;
            this._cardSim.TabStop = false;
            this._cardSim.Text = "模拟测试";
            // 
            // _simBox
            // 
            this._simBox.ColumnCount = 1;
            this._simBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._simBox.Controls.Add(this._flowSim, 0, 0);
            this._simBox.Controls.Add(this._lblSimHint, 0, 1);
            this._simBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._simBox.Location = new System.Drawing.Point(8, 20);
            this._simBox.Margin = new System.Windows.Forms.Padding(0);
            this._simBox.Name = "_simBox";
            this._simBox.RowCount = 2;
            this._simBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._simBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this._simBox.Size = new System.Drawing.Size(1224, 50);
            this._simBox.TabIndex = 0;
            // 
            // _flowSim
            // 
            this._flowSim.Controls.Add(this._chkSim);
            this._flowSim.Controls.Add(this._chkSimPrint);
            this._flowSim.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowSim.Location = new System.Drawing.Point(0, 0);
            this._flowSim.Margin = new System.Windows.Forms.Padding(0);
            this._flowSim.Name = "_flowSim";
            this._flowSim.Size = new System.Drawing.Size(1224, 30);
            this._flowSim.TabIndex = 0;
            this._flowSim.WrapContents = false;
            // 
            // _chkSim
            // 
            this._chkSim.AutoSize = true;
            this._chkSim.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._chkSim.Location = new System.Drawing.Point(0, 9);
            this._chkSim.Margin = new System.Windows.Forms.Padding(0, 9, 20, 0);
            this._chkSim.Name = "_chkSim";
            this._chkSim.Size = new System.Drawing.Size(148, 21);
            this._chkSim.TabIndex = 0;
            this._chkSim.Text = "模拟模式（不连 PLC）";
            this._chkSim.UseVisualStyleBackColor = true;
            this._chkSim.CheckedChanged += new System.EventHandler(this.chkSim_CheckedChanged);
            // 
            // _chkSimPrint
            // 
            this._chkSimPrint.AutoSize = true;
            this._chkSimPrint.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._chkSimPrint.Location = new System.Drawing.Point(168, 9);
            this._chkSimPrint.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this._chkSimPrint.Name = "_chkSimPrint";
            this._chkSimPrint.Size = new System.Drawing.Size(111, 21);
            this._chkSimPrint.TabIndex = 4;
            this._chkSimPrint.Text = "模拟时也真打印";
            this._chkSimPrint.UseVisualStyleBackColor = true;
            this._chkSimPrint.CheckedChanged += new System.EventHandler(this.chkSimPrint_CheckedChanged);
            // 
            // _lblSimHint
            // 
            this._lblSimHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblSimHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblSimHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblSimHint.Location = new System.Drawing.Point(0, 34);
            this._lblSimHint.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this._lblSimHint.Name = "_lblSimHint";
            this._lblSimHint.Size = new System.Drawing.Size(1224, 16);
            this._lblSimHint.TabIndex = 1;
            this._lblSimHint.Text = "勾选后不连 PLC，用本地假数据跑流程，便于调试。";
            // 
            // _cardSimSignals
            // 
            this._cardSimSignals.BackColor = System.Drawing.Color.White;
            this._cardSimSignals.Controls.Add(this._simGroups);
            this._cardSimSignals.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardSimSignals.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardSimSignals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardSimSignals.Location = new System.Drawing.Point(0, 78);
            this._cardSimSignals.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._cardSimSignals.Name = "_cardSimSignals";
            this._cardSimSignals.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardSimSignals.Size = new System.Drawing.Size(1240, 310);
            this._cardSimSignals.TabIndex = 3;
            this._cardSimSignals.TabStop = false;
            this._cardSimSignals.Text = "信号与流程模拟";
            // 
            // _simGroups
            // 
            this._simGroups.ColumnCount = 3;
            this._simGroups.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this._simGroups.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this._simGroups.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this._simGroups.Controls.Add(this._grpSimCommon, 0, 0);
            this._simGroups.Controls.Add(this._grpSimCollect, 1, 0);
            this._simGroups.Controls.Add(this._grpSimBarcode, 2, 0);
            this._simGroups.Dock = System.Windows.Forms.DockStyle.Fill;
            this._simGroups.Location = new System.Drawing.Point(8, 20);
            this._simGroups.Margin = new System.Windows.Forms.Padding(0);
            this._simGroups.Name = "_simGroups";
            this._simGroups.RowCount = 1;
            this._simGroups.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._simGroups.Size = new System.Drawing.Size(1224, 282);
            this._simGroups.TabIndex = 0;
            // 
            // _grpSimCommon
            // 
            this._grpSimCommon.BackColor = System.Drawing.Color.White;
            this._grpSimCommon.Controls.Add(this._flowSimCommon);
            this._grpSimCommon.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpSimCommon.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._grpSimCommon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._grpSimCommon.Location = new System.Drawing.Point(3, 3);
            this._grpSimCommon.Name = "_grpSimCommon";
            this._grpSimCommon.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this._grpSimCommon.Size = new System.Drawing.Size(410, 276);
            this._grpSimCommon.TabIndex = 0;
            this._grpSimCommon.TabStop = false;
            this._grpSimCommon.Text = "公共信号";
            // 
            // _flowSimCommon
            // 
            this._flowSimCommon.Controls.Add(this._btnSimStart);
            this._flowSimCommon.Controls.Add(this._btnSimStartReset);
            this._flowSimCommon.Controls.Add(this._btnSimHeartbeat);
            this._flowSimCommon.Controls.Add(this._btnSimResetData);
            this._flowSimCommon.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowSimCommon.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flowSimCommon.Location = new System.Drawing.Point(6, 20);
            this._flowSimCommon.Margin = new System.Windows.Forms.Padding(0);
            this._flowSimCommon.Name = "_flowSimCommon";
            this._flowSimCommon.Size = new System.Drawing.Size(398, 252);
            this._flowSimCommon.TabIndex = 0;
            this._flowSimCommon.WrapContents = false;
            // 
            // _btnSimStart
            // 
            this._btnSimStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimStart.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimStart.Location = new System.Drawing.Point(0, 0);
            this._btnSimStart.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimStart.Name = "_btnSimStart";
            this._btnSimStart.Size = new System.Drawing.Size(196, 26);
            this._btnSimStart.TabIndex = 1;
            this._btnSimStart.Text = "模拟启动信号";
            this._btnSimStart.UseVisualStyleBackColor = false;
            this._btnSimStart.Click += new System.EventHandler(this.btnSimStart_Click);
            // 
            // _btnSimStartReset
            // 
            this._btnSimStartReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimStartReset.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimStartReset.Location = new System.Drawing.Point(0, 30);
            this._btnSimStartReset.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimStartReset.Name = "_btnSimStartReset";
            this._btnSimStartReset.Size = new System.Drawing.Size(196, 26);
            this._btnSimStartReset.TabIndex = 0;
            this._btnSimStartReset.Text = "模拟启动复位";
            this._btnSimStartReset.UseVisualStyleBackColor = false;
            this._btnSimStartReset.Click += new System.EventHandler(this.btnSimStartReset_Click);
            // 
            // _btnSimHeartbeat
            // 
            this._btnSimHeartbeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimHeartbeat.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimHeartbeat.Location = new System.Drawing.Point(0, 60);
            this._btnSimHeartbeat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimHeartbeat.Name = "_btnSimHeartbeat";
            this._btnSimHeartbeat.Size = new System.Drawing.Size(196, 26);
            this._btnSimHeartbeat.TabIndex = 1;
            this._btnSimHeartbeat.Text = "模拟心跳翻转";
            this._btnSimHeartbeat.UseVisualStyleBackColor = false;
            this._btnSimHeartbeat.Click += new System.EventHandler(this.btnSimHeartbeat_Click);
            // 
            // _btnSimResetData
            // 
            this._btnSimResetData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimResetData.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimResetData.Location = new System.Drawing.Point(0, 90);
            this._btnSimResetData.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimResetData.Name = "_btnSimResetData";
            this._btnSimResetData.Size = new System.Drawing.Size(196, 26);
            this._btnSimResetData.TabIndex = 6;
            this._btnSimResetData.Text = "重置模拟数据";
            this._btnSimResetData.UseVisualStyleBackColor = false;
            this._btnSimResetData.Click += new System.EventHandler(this.btnSimResetData_Click);
            // 
            // _grpSimCollect
            // 
            this._grpSimCollect.BackColor = System.Drawing.Color.White;
            this._grpSimCollect.Controls.Add(this._flowSimCollect);
            this._grpSimCollect.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpSimCollect.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._grpSimCollect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._grpSimCollect.Location = new System.Drawing.Point(419, 3);
            this._grpSimCollect.Name = "_grpSimCollect";
            this._grpSimCollect.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this._grpSimCollect.Size = new System.Drawing.Size(397, 276);
            this._grpSimCollect.TabIndex = 1;
            this._grpSimCollect.TabStop = false;
            this._grpSimCollect.Text = "数据采集";
            // 
            // _flowSimCollect
            // 
            this._flowSimCollect.Controls.Add(this._btnSimCollect);
            this._flowSimCollect.Controls.Add(this._btnSimCollectFail);
            this._flowSimCollect.Controls.Add(this._btnSimManualCollect);
            this._flowSimCollect.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowSimCollect.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flowSimCollect.Location = new System.Drawing.Point(6, 20);
            this._flowSimCollect.Margin = new System.Windows.Forms.Padding(0);
            this._flowSimCollect.Name = "_flowSimCollect";
            this._flowSimCollect.Size = new System.Drawing.Size(385, 252);
            this._flowSimCollect.TabIndex = 0;
            this._flowSimCollect.WrapContents = false;
            // 
            // _btnSimCollect
            // 
            this._btnSimCollect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimCollect.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimCollect.Location = new System.Drawing.Point(0, 0);
            this._btnSimCollect.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimCollect.Name = "_btnSimCollect";
            this._btnSimCollect.Size = new System.Drawing.Size(196, 26);
            this._btnSimCollect.TabIndex = 2;
            this._btnSimCollect.Text = "模拟采集请求";
            this._btnSimCollect.UseVisualStyleBackColor = false;
            this._btnSimCollect.Click += new System.EventHandler(this.btnSimCollect_Click);
            // 
            // _btnSimCollectFail
            // 
            this._btnSimCollectFail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimCollectFail.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimCollectFail.Location = new System.Drawing.Point(0, 30);
            this._btnSimCollectFail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimCollectFail.Name = "_btnSimCollectFail";
            this._btnSimCollectFail.Size = new System.Drawing.Size(196, 26);
            this._btnSimCollectFail.TabIndex = 2;
            this._btnSimCollectFail.Text = "模拟采集失败";
            this._btnSimCollectFail.UseVisualStyleBackColor = false;
            this._btnSimCollectFail.Click += new System.EventHandler(this.btnSimCollectFail_Click);
            // 
            // _btnSimManualCollect
            // 
            this._btnSimManualCollect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimManualCollect.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimManualCollect.Location = new System.Drawing.Point(0, 60);
            this._btnSimManualCollect.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimManualCollect.Name = "_btnSimManualCollect";
            this._btnSimManualCollect.Size = new System.Drawing.Size(196, 26);
            this._btnSimManualCollect.TabIndex = 4;
            this._btnSimManualCollect.Text = "手动采集一次";
            this._btnSimManualCollect.UseVisualStyleBackColor = false;
            this._btnSimManualCollect.Click += new System.EventHandler(this.btnSimManualCollect_Click);
            // 
            // _grpSimBarcode
            // 
            this._grpSimBarcode.BackColor = System.Drawing.Color.White;
            this._grpSimBarcode.Controls.Add(this._flowSimBarcode);
            this._grpSimBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpSimBarcode.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._grpSimBarcode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._grpSimBarcode.Location = new System.Drawing.Point(822, 3);
            this._grpSimBarcode.Name = "_grpSimBarcode";
            this._grpSimBarcode.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this._grpSimBarcode.Size = new System.Drawing.Size(399, 276);
            this._grpSimBarcode.TabIndex = 2;
            this._grpSimBarcode.TabStop = false;
            this._grpSimBarcode.Text = "条码打印";
            // 
            // _flowSimBarcode
            // 
            this._flowSimBarcode.Controls.Add(this._btnSimBarcode);
            this._flowSimBarcode.Controls.Add(this._btnSimBarcodeFail);
            this._flowSimBarcode.Controls.Add(this._btnSimManualPrint);
            this._flowSimBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowSimBarcode.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flowSimBarcode.Location = new System.Drawing.Point(6, 20);
            this._flowSimBarcode.Margin = new System.Windows.Forms.Padding(0);
            this._flowSimBarcode.Name = "_flowSimBarcode";
            this._flowSimBarcode.Size = new System.Drawing.Size(387, 252);
            this._flowSimBarcode.TabIndex = 0;
            this._flowSimBarcode.WrapContents = false;
            // 
            // _btnSimBarcode
            // 
            this._btnSimBarcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimBarcode.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimBarcode.Location = new System.Drawing.Point(0, 0);
            this._btnSimBarcode.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimBarcode.Name = "_btnSimBarcode";
            this._btnSimBarcode.Size = new System.Drawing.Size(196, 26);
            this._btnSimBarcode.TabIndex = 3;
            this._btnSimBarcode.Text = "模拟条码请求";
            this._btnSimBarcode.UseVisualStyleBackColor = false;
            this._btnSimBarcode.Click += new System.EventHandler(this.btnSimBarcode_Click);
            // 
            // _btnSimBarcodeFail
            // 
            this._btnSimBarcodeFail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimBarcodeFail.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimBarcodeFail.Location = new System.Drawing.Point(0, 30);
            this._btnSimBarcodeFail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimBarcodeFail.Name = "_btnSimBarcodeFail";
            this._btnSimBarcodeFail.Size = new System.Drawing.Size(196, 26);
            this._btnSimBarcodeFail.TabIndex = 3;
            this._btnSimBarcodeFail.Text = "模拟条码失败";
            this._btnSimBarcodeFail.UseVisualStyleBackColor = false;
            this._btnSimBarcodeFail.Click += new System.EventHandler(this.btnSimBarcodeFail_Click);
            // 
            // _btnSimManualPrint
            // 
            this._btnSimManualPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSimManualPrint.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnSimManualPrint.Location = new System.Drawing.Point(0, 60);
            this._btnSimManualPrint.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._btnSimManualPrint.Name = "_btnSimManualPrint";
            this._btnSimManualPrint.Size = new System.Drawing.Size(196, 26);
            this._btnSimManualPrint.TabIndex = 5;
            this._btnSimManualPrint.Text = "手动打印一次";
            this._btnSimManualPrint.UseVisualStyleBackColor = false;
            this._btnSimManualPrint.Click += new System.EventHandler(this.btnSimManualPrint_Click);
            // 
            // _cardSimHelp
            // 
            this._cardSimHelp.BackColor = System.Drawing.Color.White;
            this._cardSimHelp.Controls.Add(this._lblSimHelp);
            this._cardSimHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardSimHelp.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardSimHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardSimHelp.Location = new System.Drawing.Point(0, 394);
            this._cardSimHelp.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._cardSimHelp.Name = "_cardSimHelp";
            this._cardSimHelp.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardSimHelp.Size = new System.Drawing.Size(1240, 238);
            this._cardSimHelp.TabIndex = 4;
            this._cardSimHelp.TabStop = false;
            this._cardSimHelp.Text = "调试说明";
            // 
            // _lblSimHelp
            // 
            this._lblSimHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblSimHelp.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblSimHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblSimHelp.Location = new System.Drawing.Point(8, 20);
            this._lblSimHelp.Name = "_lblSimHelp";
            this._lblSimHelp.Size = new System.Drawing.Size(1224, 210);
            this._lblSimHelp.TabIndex = 0;
            this._lblSimHelp.Text = resources.GetString("_lblSimHelp.Text");
            // 
            // _setupActions
            // 
            this._setupActions.BackColor = System.Drawing.Color.White;
            this._setupActions.ColumnCount = 1;
            this._setupActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._setupActions.Controls.Add(this._flowActions, 0, 0);
            this._setupActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._setupActions.Location = new System.Drawing.Point(10, 700);
            this._setupActions.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._setupActions.MinimumSize = new System.Drawing.Size(0, 50);
            this._setupActions.Name = "_setupActions";
            this._setupActions.RowCount = 1;
            this._setupActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._setupActions.Size = new System.Drawing.Size(1260, 50);
            this._setupActions.TabIndex = 3;
            // 
            // _flowActions
            // 
            this._flowActions.Controls.Add(this._btnSave);
            this._flowActions.Controls.Add(this._btnReload);
            this._flowActions.Controls.Add(this._btnDebug);
            this._flowActions.Controls.Add(this._lblSaveHint);
            this._flowActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._flowActions.Location = new System.Drawing.Point(0, 0);
            this._flowActions.Margin = new System.Windows.Forms.Padding(0);
            this._flowActions.Name = "_flowActions";
            this._flowActions.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this._flowActions.Size = new System.Drawing.Size(1260, 50);
            this._flowActions.TabIndex = 0;
            this._flowActions.WrapContents = false;
            // 
            // _btnSave
            // 
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Bold);
            this._btnSave.Location = new System.Drawing.Point(1056, 10);
            this._btnSave.Margin = new System.Windows.Forms.Padding(0, 10, 12, 0);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(164, 36);
            this._btnSave.TabIndex = 5;
            this._btnSave.Text = "保存配置";
            this._btnSave.UseVisualStyleBackColor = false;
            this._btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // _btnReload
            // 
            this._btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnReload.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnReload.Location = new System.Drawing.Point(948, 13);
            this._btnReload.Margin = new System.Windows.Forms.Padding(0, 13, 12, 0);
            this._btnReload.Name = "_btnReload";
            this._btnReload.Size = new System.Drawing.Size(96, 30);
            this._btnReload.TabIndex = 4;
            this._btnReload.Text = "重新加载配置";
            this._btnReload.UseVisualStyleBackColor = false;
            this._btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // _btnDebug
            // 
            this._btnDebug.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDebug.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnDebug.Location = new System.Drawing.Point(840, 13);
            this._btnDebug.Margin = new System.Windows.Forms.Padding(0, 13, 16, 0);
            this._btnDebug.Name = "_btnDebug";
            this._btnDebug.Size = new System.Drawing.Size(92, 30);
            this._btnDebug.TabIndex = 2;
            this._btnDebug.Text = "调试工具";
            this._btnDebug.UseVisualStyleBackColor = false;
            this._btnDebug.Click += new System.EventHandler(this.btnDebug_Click);
            // 
            // _lblSaveHint
            // 
            this._lblSaveHint.AutoSize = true;
            this._lblSaveHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblSaveHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this._lblSaveHint.Location = new System.Drawing.Point(676, 18);
            this._lblSaveHint.Margin = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this._lblSaveHint.Name = "_lblSaveHint";
            this._lblSaveHint.Size = new System.Drawing.Size(164, 17);
            this._lblSaveHint.TabIndex = 3;
            this._lblSaveHint.Text = "改完记得点右侧【保存配置】";
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this._tabs);
            this.Controls.Add(this._setupActions);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "SettingsForm";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "设置";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this._tabs.ResumeLayout(false);
            this._tabDev.ResumeLayout(false);
            this._pageDev.ResumeLayout(false);
            this._cardStation.ResumeLayout(false);
            this._stationBox.ResumeLayout(false);
            this._flowStation.ResumeLayout(false);
            this._flowStation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridStations)).EndInit();
            this._cardDevice.ResumeLayout(false);
            this._devGrid.ResumeLayout(false);
            this._grpPlcDev.ResumeLayout(false);
            this._plcRows.ResumeLayout(false);
            this._flowPlc1.ResumeLayout(false);
            this._flowPlc1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numRack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numSlot)).EndInit();
            this._flowPlc2.ResumeLayout(false);
            this._flowPlc2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numHeartInt)).EndInit();
            this._grpPrnDev.ResumeLayout(false);
            this._prnRows.ResumeLayout(false);
            this._flowPrn1.ResumeLayout(false);
            this._flowPrn1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numPort)).EndInit();
            this._flowPrn2.ResumeLayout(false);
            this._flowPrn2.PerformLayout();
            this._cardGuide.ResumeLayout(false);
            this._tabHs.ResumeLayout(false);
            this._pageHs.ResumeLayout(false);
            this._cardHs.ResumeLayout(false);
            this._hsBox.ResumeLayout(false);
            this._flowSegHsTools.ResumeLayout(false);
            this._flowSegHsTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridSegHs)).EndInit();
            this._flowCsvHsTools.ResumeLayout(false);
            this._flowCsvHsTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridCsvHs)).EndInit();
            this._tabJob1.ResumeLayout(false);
            this._pageJob1.ResumeLayout(false);
            this._cardSegGrid.ResumeLayout(false);
            this._segGridBox.ResumeLayout(false);
            this._flowSegTools.ResumeLayout(false);
            this._flowSegTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridSegments)).EndInit();
            this._tabJob2.ResumeLayout(false);
            this._job2Root.ResumeLayout(false);
            this._job2Root.PerformLayout();
            this._job2Body.ResumeLayout(false);
            this._pageJob2.ResumeLayout(false);
            this._pageJob2S2.ResumeLayout(false);
            this._cardCollectS2.ResumeLayout(false);
            this._s2Base.ResumeLayout(false);
            this._s2Host.ResumeLayout(false);
            this._s2Host.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridSnPoints)).EndInit();
            this._cardFields.ResumeLayout(false);
            this._fldGridBox.ResumeLayout(false);
            this._flowFldTools.ResumeLayout(false);
            this._flowFldTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridFields)).EndInit();
            this._cardCsvSet.ResumeLayout(false);
            this._csvSetBox.ResumeLayout(false);
            this._flowCsv1.ResumeLayout(false);
            this._flowCsv1.PerformLayout();
            this._flowCsv2.ResumeLayout(false);
            this._flowCsv2.PerformLayout();
            this._flowCsv3.ResumeLayout(false);
            this._flowCsv3.PerformLayout();
            this._tabSim.ResumeLayout(false);
            this._pageSim.ResumeLayout(false);
            this._cardSim.ResumeLayout(false);
            this._simBox.ResumeLayout(false);
            this._flowSim.ResumeLayout(false);
            this._flowSim.PerformLayout();
            this._cardSimSignals.ResumeLayout(false);
            this._simGroups.ResumeLayout(false);
            this._grpSimCommon.ResumeLayout(false);
            this._flowSimCommon.ResumeLayout(false);
            this._grpSimCollect.ResumeLayout(false);
            this._flowSimCollect.ResumeLayout(false);
            this._grpSimBarcode.ResumeLayout(false);
            this._flowSimBarcode.ResumeLayout(false);
            this._cardSimHelp.ResumeLayout(false);
            this._setupActions.ResumeLayout(false);
            this._flowActions.ResumeLayout(false);
            this._flowActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

            private System.Windows.Forms.TabControl _tabs;
            private System.Windows.Forms.TabPage _tabDev;
            private System.Windows.Forms.TabPage _tabHs;
            private System.Windows.Forms.TabPage _tabJob1;
            private System.Windows.Forms.TabPage _tabJob2;
            private System.Windows.Forms.TableLayoutPanel _job2Root;
            private System.Windows.Forms.Panel _job2Body;
            private System.Windows.Forms.TabPage _tabSim;
            private System.Windows.Forms.TableLayoutPanel _pageDev;
            private System.Windows.Forms.TableLayoutPanel _pageHs;
            private System.Windows.Forms.TableLayoutPanel _pageJob1;
            private System.Windows.Forms.TableLayoutPanel _pageJob2;
            private System.Windows.Forms.TableLayoutPanel _pageJob2S2;
            private System.Windows.Forms.GroupBox _cardCollectS2;
            private System.Windows.Forms.Panel _s2Base;
            private System.Windows.Forms.TableLayoutPanel _s2Host;
            private PlcZebraTool.DataGrid _gridSnPoints;
            private System.Windows.Forms.DataGridViewTextBoxColumn _colSnRow;
            private System.Windows.Forms.DataGridViewCheckBoxColumn _colSnEnabled;
            private System.Windows.Forms.DataGridViewComboBoxColumn _colSnArea;
            private System.Windows.Forms.DataGridViewTextBoxColumn _colSnDb;
            private System.Windows.Forms.DataGridViewTextBoxColumn _colSnOffset;
            private System.Windows.Forms.DataGridViewComboBoxColumn _colSnType;
            private System.Windows.Forms.DataGridViewTextBoxColumn _colSnLen;
            private System.Windows.Forms.DataGridViewTextBoxColumn _colSnBit;
            private System.Windows.Forms.TableLayoutPanel _pageSim;
        private System.Windows.Forms.GroupBox _cardSim;
        private System.Windows.Forms.GroupBox _cardSimSignals;
        private System.Windows.Forms.TableLayoutPanel _simGroups;
        private System.Windows.Forms.GroupBox _grpSimCommon;
        private System.Windows.Forms.GroupBox _grpSimCollect;
        private System.Windows.Forms.GroupBox _grpSimBarcode;
        private System.Windows.Forms.FlowLayoutPanel _flowSimCommon;
        private System.Windows.Forms.FlowLayoutPanel _flowSimCollect;
        private System.Windows.Forms.FlowLayoutPanel _flowSimBarcode;
        private System.Windows.Forms.Button _btnSimStartReset;
        private System.Windows.Forms.Button _btnSimHeartbeat;
        private System.Windows.Forms.Button _btnSimCollectFail;
        private System.Windows.Forms.Button _btnSimBarcodeFail;
        private System.Windows.Forms.Button _btnSimManualCollect;
        private System.Windows.Forms.Button _btnSimManualPrint;
        private System.Windows.Forms.Button _btnSimResetData;
        private System.Windows.Forms.GroupBox _cardSimHelp;
        private System.Windows.Forms.Label _lblSimHelp;
        private System.Windows.Forms.TableLayoutPanel _simBox;
        private System.Windows.Forms.FlowLayoutPanel _flowSim;
        private System.Windows.Forms.CheckBox _chkSim;
        private System.Windows.Forms.Button _btnSimStart;
        private System.Windows.Forms.Button _btnSimCollect;
        private System.Windows.Forms.Button _btnSimBarcode;
        private System.Windows.Forms.CheckBox _chkSimPrint;
        private System.Windows.Forms.Label _lblSimHint;
        private System.Windows.Forms.TableLayoutPanel _setupActions;
        private System.Windows.Forms.FlowLayoutPanel _flowActions;
        private System.Windows.Forms.Label _lblSaveHint;
        private System.Windows.Forms.Button _btnDebug;
        private System.Windows.Forms.GroupBox _cardDevice;
        private System.Windows.Forms.GroupBox _cardStation;
        private System.Windows.Forms.GroupBox _cardGuide;
        private System.Windows.Forms.Label _lblGuide;
        private System.Windows.Forms.TableLayoutPanel _stationBox;
        private System.Windows.Forms.FlowLayoutPanel _flowStation;
        private System.Windows.Forms.Label _lblStation;
        private System.Windows.Forms.ComboBox _cboStation;
        private System.Windows.Forms.Button _btnAddStation;
        private System.Windows.Forms.Button _btnDelStation;
        private System.Windows.Forms.Label _lblStationHint;
        private PlcZebraTool.DataGrid _gridStations;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn _colStCollect;
        private System.Windows.Forms.DataGridViewCheckBoxColumn _colStBarcode;
        private System.Windows.Forms.TableLayoutPanel _devGrid;
        private System.Windows.Forms.GroupBox _grpPlcDev;
        private System.Windows.Forms.TableLayoutPanel _plcRows;
        private System.Windows.Forms.FlowLayoutPanel _flowPlc1;
        private System.Windows.Forms.FlowLayoutPanel _flowPlc2;
        private System.Windows.Forms.Label _lblIp;
        private System.Windows.Forms.TextBox _txtIp;
        private System.Windows.Forms.Label _lblRack;
        private System.Windows.Forms.NumericUpDown _numRack;
        private System.Windows.Forms.Label _lblSlot;
        private System.Windows.Forms.NumericUpDown _numSlot;
        private System.Windows.Forms.Label _lblCpu;
        private System.Windows.Forms.ComboBox _cboCpu;
        private System.Windows.Forms.GroupBox _grpPrnDev;
        private System.Windows.Forms.TableLayoutPanel _prnRows;
        private System.Windows.Forms.FlowLayoutPanel _flowPrn1;
        private System.Windows.Forms.FlowLayoutPanel _flowPrn2;
        private System.Windows.Forms.Label _lblMode;
        private System.Windows.Forms.ComboBox _cboPrintMode;
        private System.Windows.Forms.Label _lblPrinter;
        private System.Windows.Forms.ComboBox _cboPrinter;
        private System.Windows.Forms.Label _lblPort;
        private System.Windows.Forms.NumericUpDown _numPort;
        private System.Windows.Forms.CheckBox _chkAutoConnect;
        private System.Windows.Forms.Button _btnRefresh;
        private System.Windows.Forms.Button _btnTestPrint;
        private System.Windows.Forms.Button _btnTestConn;
        private System.Windows.Forms.Label _lblPrnStatus;
        private System.Windows.Forms.Label _lblHeartInt;
        private System.Windows.Forms.NumericUpDown _numHeartInt;
        private System.Windows.Forms.GroupBox _cardSegGrid;
        private System.Windows.Forms.TableLayoutPanel _segGridBox;
        private System.Windows.Forms.FlowLayoutPanel _flowSegTools;
        private System.Windows.Forms.Label _lblBcStation;
        private System.Windows.Forms.Label _lblCsvStation;
        private System.Windows.Forms.Button _btnAddSeg;
        private System.Windows.Forms.Button _btnDelSeg;
        private System.Windows.Forms.Button _btnUp;
        private System.Windows.Forms.Button _btnDown;
        private PlcZebraTool.DataGrid _gridSegments;
        private System.Windows.Forms.DataGridViewCheckBoxColumn _colSegEnabled;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegName;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colSegArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegDb;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegOffset;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colSegType;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegLen;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegBit;
        private System.Windows.Forms.GroupBox _cardFields;
        private System.Windows.Forms.TableLayoutPanel _fldGridBox;
        private System.Windows.Forms.FlowLayoutPanel _flowFldTools;
        private System.Windows.Forms.Button _btnAddFld;
        private System.Windows.Forms.Button _btnDelFld;
        private PlcZebraTool.DataGrid _gridFields;
        private System.Windows.Forms.DataGridViewCheckBoxColumn _colFldEnabled;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFldName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFldUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFldFactor;
        private System.Windows.Forms.DataGridViewCheckBoxColumn _colFldMerge;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colFldArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFldDb;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFldOffset;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colFldType;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFldLen;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFldBit;
        private System.Windows.Forms.GroupBox _cardHs;
        private System.Windows.Forms.TableLayoutPanel _hsBox;
        private System.Windows.Forms.FlowLayoutPanel _flowSegHsTools;
        private System.Windows.Forms.Label _lblSegHsTag;
        private System.Windows.Forms.Button _btnAddSegHs;
        private System.Windows.Forms.Button _btnDelSegHs;
        private PlcZebraTool.DataGrid _gridSegHs;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colSegHsRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegHsName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn _colSegHsEnabled;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colSegHsArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegHsDb;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegHsOffset;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSegHsBit;
        private System.Windows.Forms.FlowLayoutPanel _flowCsvHsTools;
        private System.Windows.Forms.Label _lblCsvHsTag;
        private System.Windows.Forms.Button _btnAddCsvHs;
        private System.Windows.Forms.Button _btnDelCsvHs;
        private PlcZebraTool.DataGrid _gridCsvHs;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colCsvHsRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCsvHsName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn _colCsvHsEnabled;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colCsvHsArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCsvHsDb;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCsvHsOffset;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCsvHsBit;
        private System.Windows.Forms.GroupBox _cardCsvSet;
        private System.Windows.Forms.TableLayoutPanel _csvSetBox;
        private System.Windows.Forms.FlowLayoutPanel _flowCsv1;
        private System.Windows.Forms.Label _lblCsvDir;
        private System.Windows.Forms.TextBox _txtCsvDir;
        private System.Windows.Forms.Button _btnBrowse;
        private System.Windows.Forms.FlowLayoutPanel _flowCsv2;
        private System.Windows.Forms.Label _lblCsvName;
        private System.Windows.Forms.TextBox _txtCsvName;
        private System.Windows.Forms.FlowLayoutPanel _flowCsv3;
        private System.Windows.Forms.CheckBox _chkAppend;
        private System.Windows.Forms.CheckBox _chkHeader;
        private System.Windows.Forms.Label _lblCsvHint;
        private System.Windows.Forms.Button _btnReload;
        private System.Windows.Forms.Button _btnSave;
    }
}
