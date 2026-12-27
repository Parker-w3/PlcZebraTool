namespace PlcZebraTool
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region 设计器生成的代码

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this._content = new System.Windows.Forms.Panel();
            this._pageRun = new System.Windows.Forms.TableLayoutPanel();
            this._cardRunStatus = new System.Windows.Forms.GroupBox();
            this._runStatusBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowRunStatus = new System.Windows.Forms.FlowLayoutPanel();
            this._lblRunPlc = new System.Windows.Forms.Label();
            this._lblStation = new System.Windows.Forms.Label();
            this._btnConnect = new System.Windows.Forms.Button();
            this._btnDisconnect = new System.Windows.Forms.Button();
            this._cardRunSeg = new System.Windows.Forms.GroupBox();
            this._runSegBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowSegTop = new System.Windows.Forms.FlowLayoutPanel();
            this._lblCopies = new System.Windows.Forms.Label();
            this._numCopies = new System.Windows.Forms.NumericUpDown();
            this._lblBigCap = new System.Windows.Forms.Label();
            this._lblBigBarcode = new System.Windows.Forms.Label();
            this._lblSegState = new System.Windows.Forms.Label();
            this._flowSegRun = new System.Windows.Forms.FlowLayoutPanel();
            this._btnReadPreview = new System.Windows.Forms.Button();
            this._btnPrint = new System.Windows.Forms.Button();
            this._cardRunCsv = new System.Windows.Forms.GroupBox();
            this._runCsvBox = new System.Windows.Forms.TableLayoutPanel();
            this._flowCsvTop = new System.Windows.Forms.FlowLayoutPanel();
            this._chkCsvEnabled = new System.Windows.Forms.CheckBox();
            this._lblCsvCap = new System.Windows.Forms.Label();
            this._lblLastCsvFile = new System.Windows.Forms.Label();
            this._lblRecCap = new System.Windows.Forms.Label();
            this._txtLastRecord = new System.Windows.Forms.TextBox();
            this._gridLastRecord = new PlcZebraTool.DataGrid();
            this._colRecField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecRow1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecRow2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecRow3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colRecRow4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._lblCsvState = new System.Windows.Forms.Label();
            this._flowCsvRun = new System.Windows.Forms.FlowLayoutPanel();
            this._btnManualCsv = new System.Windows.Forms.Button();
            this._navBar = new System.Windows.Forms.Panel();
            this._lblTitle = new System.Windows.Forms.Label();
            this._tabRun = new System.Windows.Forms.Button();
            this._tabSetup = new System.Windows.Forms.Button();
            this._tabLabel = new System.Windows.Forms.Button();
            this._plcPill = new PlcZebraTool.Pill();
            this._lblClock = new System.Windows.Forms.Label();
            this._cboLang = new System.Windows.Forms.ComboBox();
            this._bottom = new System.Windows.Forms.TableLayoutPanel();
            this._pnlLog = new System.Windows.Forms.Panel();
            this._txtLog = new System.Windows.Forms.TextBox();
            this._statusBar = new System.Windows.Forms.Panel();
            this._btnToggleLog = new System.Windows.Forms.Button();
            this._btnClearLog = new System.Windows.Forms.Button();
            this._btnOpenLog = new System.Windows.Forms.Button();
            this._lblLast = new System.Windows.Forms.Label();
            this._timerStatus = new System.Windows.Forms.Timer(this.components);
            this._content.SuspendLayout();
            this._pageRun.SuspendLayout();
            this._cardRunStatus.SuspendLayout();
            this._runStatusBox.SuspendLayout();
            this._flowRunStatus.SuspendLayout();
            this._cardRunSeg.SuspendLayout();
            this._runSegBox.SuspendLayout();
            this._flowSegTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numCopies)).BeginInit();
            this._flowSegRun.SuspendLayout();
            this._cardRunCsv.SuspendLayout();
            this._runCsvBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridLastRecord)).BeginInit();
            this._flowCsvTop.SuspendLayout();
            this._flowCsvRun.SuspendLayout();
            this._navBar.SuspendLayout();
            this._bottom.SuspendLayout();
            this._pnlLog.SuspendLayout();
            this._statusBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // _content
            // 
            this._content.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this._content.Controls.Add(this._pageRun);
            this._content.Dock = System.Windows.Forms.DockStyle.Fill;
            this._content.Location = new System.Drawing.Point(0, 56);
            this._content.Name = "_content";
            this._content.Padding = new System.Windows.Forms.Padding(10);
            this._content.Size = new System.Drawing.Size(1280, 664);
            this._content.TabIndex = 1;
            // 
            // _pageRun
            // 
            this._pageRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this._pageRun.ColumnCount = 2;
            this._pageRun.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._pageRun.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._pageRun.Controls.Add(this._cardRunStatus, 0, 0);
            this._pageRun.Controls.Add(this._cardRunSeg, 0, 1);
            this._pageRun.Controls.Add(this._cardRunCsv, 1, 1);
            this._pageRun.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pageRun.Location = new System.Drawing.Point(10, 10);
            this._pageRun.Margin = new System.Windows.Forms.Padding(0);
            this._pageRun.Name = "_pageRun";
            this._pageRun.RowCount = 2;
            this._pageRun.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this._pageRun.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pageRun.Size = new System.Drawing.Size(1260, 644);
            this._pageRun.TabIndex = 0;
            // 
            // _cardRunStatus
            // 
            this._cardRunStatus.BackColor = System.Drawing.Color.White;
            this._pageRun.SetColumnSpan(this._cardRunStatus, 2);
            this._cardRunStatus.Controls.Add(this._runStatusBox);
            this._cardRunStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardRunStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardRunStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardRunStatus.Location = new System.Drawing.Point(0, 0);
            this._cardRunStatus.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._cardRunStatus.Name = "_cardRunStatus";
            this._cardRunStatus.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardRunStatus.Size = new System.Drawing.Size(1260, 62);
            this._cardRunStatus.TabIndex = 0;
            this._cardRunStatus.TabStop = false;
            this._cardRunStatus.Text = "设备状态";
            // 
            // _runStatusBox
            // 
            this._runStatusBox.ColumnCount = 1;
            this._runStatusBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._runStatusBox.Controls.Add(this._flowRunStatus, 0, 0);
            this._runStatusBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._runStatusBox.Location = new System.Drawing.Point(8, 20);
            this._runStatusBox.Margin = new System.Windows.Forms.Padding(0);
            this._runStatusBox.Name = "_runStatusBox";
            this._runStatusBox.RowCount = 1;
            this._runStatusBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._runStatusBox.Size = new System.Drawing.Size(1244, 34);
            this._runStatusBox.TabIndex = 0;
            // 
            // _flowRunStatus
            // 
            this._flowRunStatus.Controls.Add(this._lblRunPlc);
            this._flowRunStatus.Controls.Add(this._btnConnect);
            this._flowRunStatus.Controls.Add(this._btnDisconnect);
            this._flowRunStatus.Controls.Add(this._lblStation);
            this._flowRunStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowRunStatus.Location = new System.Drawing.Point(0, 0);
            this._flowRunStatus.Margin = new System.Windows.Forms.Padding(0);
            this._flowRunStatus.Name = "_flowRunStatus";
            this._flowRunStatus.Size = new System.Drawing.Size(1244, 34);
            this._flowRunStatus.TabIndex = 0;
            this._flowRunStatus.WrapContents = false;
            // 
            // _lblRunPlc
            // 
            this._lblRunPlc.AutoSize = true;
            this._lblRunPlc.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblRunPlc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._lblRunPlc.Location = new System.Drawing.Point(0, 6);
            this._lblRunPlc.Margin = new System.Windows.Forms.Padding(0, 6, 24, 0);
            this._lblRunPlc.Name = "_lblRunPlc";
            this._lblRunPlc.Size = new System.Drawing.Size(46, 17);
            this._lblRunPlc.TabIndex = 0;
            this._lblRunPlc.Text = "PLC —";
            // 
            // _btnConnect
            // 
            this._btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnConnect.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnConnect.Location = new System.Drawing.Point(94, 4);
            this._btnConnect.Margin = new System.Windows.Forms.Padding(24, 4, 8, 0);
            this._btnConnect.Name = "_btnConnect";
            this._btnConnect.Size = new System.Drawing.Size(86, 28);
            this._btnConnect.TabIndex = 0;
            this._btnConnect.Text = "连接";
            this._btnConnect.UseVisualStyleBackColor = false;
            this._btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // _btnDisconnect
            // 
            this._btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDisconnect.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnDisconnect.Location = new System.Drawing.Point(188, 4);
            this._btnDisconnect.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this._btnDisconnect.Name = "_btnDisconnect";
            this._btnDisconnect.Size = new System.Drawing.Size(86, 28);
            this._btnDisconnect.TabIndex = 1;
            this._btnDisconnect.Text = "断开";
            this._btnDisconnect.UseVisualStyleBackColor = false;
            this._btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // _lblStation
            // 
            this._lblStation.AutoSize = true;
            this._lblStation.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblStation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblStation.Margin = new System.Windows.Forms.Padding(36, 7, 0, 0);
            this._lblStation.Name = "_lblStation";
            this._lblStation.Size = new System.Drawing.Size(46, 17);
            this._lblStation.TabIndex = 4;
            this._lblStation.Text = "第1站";
            // 
            // _cardRunSeg
            // 
            this._cardRunSeg.BackColor = System.Drawing.Color.White;
            this._cardRunSeg.Controls.Add(this._runSegBox);
            this._cardRunSeg.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardRunSeg.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardRunSeg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardRunSeg.Location = new System.Drawing.Point(0, 68);
            this._cardRunSeg.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this._cardRunSeg.Name = "_cardRunSeg";
            this._cardRunSeg.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardRunSeg.Size = new System.Drawing.Size(624, 570);
            this._cardRunSeg.TabIndex = 0;
            this._cardRunSeg.TabStop = false;
            this._cardRunSeg.Text = "条码打印";
            // 
            // _runSegBox
            // 
            this._runSegBox.ColumnCount = 1;
            this._runSegBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._runSegBox.Controls.Add(this._flowSegTop, 0, 0);
            this._runSegBox.Controls.Add(this._lblBigCap, 0, 1);
            this._runSegBox.Controls.Add(this._lblBigBarcode, 0, 2);
            this._runSegBox.Controls.Add(this._lblSegState, 0, 3);
            this._runSegBox.Controls.Add(this._flowSegRun, 0, 4);
            this._runSegBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._runSegBox.Location = new System.Drawing.Point(8, 20);
            this._runSegBox.Margin = new System.Windows.Forms.Padding(0);
            this._runSegBox.Name = "_runSegBox";
            this._runSegBox.RowCount = 5;
            this._runSegBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._runSegBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._runSegBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._runSegBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._runSegBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this._runSegBox.Size = new System.Drawing.Size(608, 542);
            this._runSegBox.TabIndex = 0;
            // 
            // _flowSegTop
            // 
            this._flowSegTop.Controls.Add(this._lblCopies);
            this._flowSegTop.Controls.Add(this._numCopies);
            this._flowSegTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowSegTop.Location = new System.Drawing.Point(0, 0);
            this._flowSegTop.Margin = new System.Windows.Forms.Padding(0);
            this._flowSegTop.Name = "_flowSegTop";
            this._flowSegTop.Size = new System.Drawing.Size(608, 34);
            this._flowSegTop.TabIndex = 0;
            this._flowSegTop.WrapContents = false;
            // 
            // _lblCopies
            // 
            this._lblCopies.AutoSize = true;
            this._lblCopies.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblCopies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblCopies.Location = new System.Drawing.Point(65, 11);
            this._lblCopies.Margin = new System.Windows.Forms.Padding(0, 11, 4, 0);
            this._lblCopies.Name = "_lblCopies";
            this._lblCopies.Size = new System.Drawing.Size(56, 17);
            this._lblCopies.TabIndex = 1;
            this._lblCopies.Text = "打印份数";
            // 
            // _numCopies
            // 
            this._numCopies.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._numCopies.Location = new System.Drawing.Point(125, 5);
            this._numCopies.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this._numCopies.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this._numCopies.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._numCopies.Name = "_numCopies";
            this._numCopies.Size = new System.Drawing.Size(64, 23);
            this._numCopies.TabIndex = 2;
            this._numCopies.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._numCopies.ValueChanged += new System.EventHandler(this.runToggle_Changed);
            // 
            // _lblBigCap
            // 
            this._lblBigCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblBigCap.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblBigCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblBigCap.Location = new System.Drawing.Point(0, 34);
            this._lblBigCap.Margin = new System.Windows.Forms.Padding(0);
            this._lblBigCap.Name = "_lblBigCap";
            this._lblBigCap.Size = new System.Drawing.Size(608, 22);
            this._lblBigCap.TabIndex = 1;
            this._lblBigCap.Text = "最近打印的标签";
            this._lblBigCap.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _lblBigBarcode
            // 
            this._lblBigBarcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this._lblBigBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblBigBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblBigBarcode.Font = new System.Drawing.Font("Consolas", 20F, System.Drawing.FontStyle.Bold);
            this._lblBigBarcode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(168)))));
            this._lblBigBarcode.Location = new System.Drawing.Point(0, 56);
            this._lblBigBarcode.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._lblBigBarcode.Name = "_lblBigBarcode";
            this._lblBigBarcode.Size = new System.Drawing.Size(608, 414);
            this._lblBigBarcode.TabIndex = 2;
            this._lblBigBarcode.Text = "—";
            this._lblBigBarcode.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblBigBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblSegState
            // 
            this._lblSegState.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblSegState.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblSegState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblSegState.Location = new System.Drawing.Point(0, 474);
            this._lblSegState.Margin = new System.Windows.Forms.Padding(0);
            this._lblSegState.Name = "_lblSegState";
            this._lblSegState.Size = new System.Drawing.Size(608, 22);
            this._lblSegState.TabIndex = 3;
            this._lblSegState.Text = "未连接";
            this._lblSegState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _flowSegRun
            // 
            this._flowSegRun.Controls.Add(this._btnReadPreview);
            this._flowSegRun.Controls.Add(this._btnPrint);
            this._flowSegRun.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowSegRun.Location = new System.Drawing.Point(0, 496);
            this._flowSegRun.Margin = new System.Windows.Forms.Padding(0);
            this._flowSegRun.Name = "_flowSegRun";
            this._flowSegRun.Size = new System.Drawing.Size(608, 46);
            this._flowSegRun.TabIndex = 4;
            this._flowSegRun.WrapContents = false;
            // 
            // _btnReadPreview
            // 
            this._btnReadPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnReadPreview.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnReadPreview.Location = new System.Drawing.Point(0, 3);
            this._btnReadPreview.Margin = new System.Windows.Forms.Padding(0, 3, 10, 0);
            this._btnReadPreview.Name = "_btnReadPreview";
            this._btnReadPreview.Size = new System.Drawing.Size(120, 36);
            this._btnReadPreview.TabIndex = 0;
            this._btnReadPreview.Text = "读取预览";
            this._btnReadPreview.UseVisualStyleBackColor = false;
            this._btnReadPreview.Click += new System.EventHandler(this.btnReadPreview_Click);
            // 
            // _btnPrint
            // 
            this._btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPrint.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnPrint.Location = new System.Drawing.Point(130, 3);
            this._btnPrint.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this._btnPrint.Name = "_btnPrint";
            this._btnPrint.Size = new System.Drawing.Size(150, 36);
            this._btnPrint.TabIndex = 1;
            this._btnPrint.Text = "读取并打印";
            this._btnPrint.UseVisualStyleBackColor = false;
            this._btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // _cardRunCsv
            // 
            this._cardRunCsv.BackColor = System.Drawing.Color.White;
            this._cardRunCsv.Controls.Add(this._runCsvBox);
            this._cardRunCsv.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardRunCsv.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._cardRunCsv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._cardRunCsv.Location = new System.Drawing.Point(636, 68);
            this._cardRunCsv.Margin = new System.Windows.Forms.Padding(6, 0, 0, 6);
            this._cardRunCsv.Name = "_cardRunCsv";
            this._cardRunCsv.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this._cardRunCsv.Size = new System.Drawing.Size(624, 570);
            this._cardRunCsv.TabIndex = 1;
            this._cardRunCsv.TabStop = false;
            this._cardRunCsv.Text = "数据采集";
            // 
            // _runCsvBox
            // 
            this._runCsvBox.ColumnCount = 1;
            this._runCsvBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._runCsvBox.Controls.Add(this._flowCsvTop, 0, 0);
            this._runCsvBox.Controls.Add(this._lblCsvCap, 0, 1);
            this._runCsvBox.Controls.Add(this._lblLastCsvFile, 0, 2);
            this._runCsvBox.Controls.Add(this._lblRecCap, 0, 3);
            this._runCsvBox.Controls.Add(this._txtLastRecord, 0, 4);
            this._runCsvBox.Controls.Add(this._gridLastRecord, 0, 4);
            this._runCsvBox.Controls.Add(this._lblCsvState, 0, 5);
            this._runCsvBox.Controls.Add(this._flowCsvRun, 0, 6);
            this._runCsvBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._runCsvBox.Location = new System.Drawing.Point(8, 20);
            this._runCsvBox.Margin = new System.Windows.Forms.Padding(0);
            this._runCsvBox.Name = "_runCsvBox";
            this._runCsvBox.RowCount = 7;
            this._runCsvBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._runCsvBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._runCsvBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this._runCsvBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._runCsvBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._runCsvBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._runCsvBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this._runCsvBox.Size = new System.Drawing.Size(608, 542);
            this._runCsvBox.TabIndex = 0;
            // 
            // _flowCsvTop
            // 
            this._flowCsvTop.Controls.Add(this._chkCsvEnabled);
            this._flowCsvTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowCsvTop.Location = new System.Drawing.Point(0, 0);
            this._flowCsvTop.Margin = new System.Windows.Forms.Padding(0);
            this._flowCsvTop.Name = "_flowCsvTop";
            this._flowCsvTop.Size = new System.Drawing.Size(608, 34);
            this._flowCsvTop.TabIndex = 0;
            this._flowCsvTop.WrapContents = false;
            // 
            // _chkCsvEnabled
            // 
            this._chkCsvEnabled.AutoSize = true;
            this._chkCsvEnabled.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._chkCsvEnabled.Location = new System.Drawing.Point(0, 8);
            this._chkCsvEnabled.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this._chkCsvEnabled.Name = "_chkCsvEnabled";
            this._chkCsvEnabled.Size = new System.Drawing.Size(51, 21);
            this._chkCsvEnabled.TabIndex = 0;
            this._chkCsvEnabled.Text = "启用";
            this._chkCsvEnabled.UseVisualStyleBackColor = true;
            this._chkCsvEnabled.CheckedChanged += new System.EventHandler(this.runToggle_Changed);
            // 
            // _lblCsvCap
            // 
            this._lblCsvCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCsvCap.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblCsvCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblCsvCap.Location = new System.Drawing.Point(0, 34);
            this._lblCsvCap.Margin = new System.Windows.Forms.Padding(0);
            this._lblCsvCap.Name = "_lblCsvCap";
            this._lblCsvCap.Size = new System.Drawing.Size(608, 22);
            this._lblCsvCap.TabIndex = 1;
            this._lblCsvCap.Text = "数据文件";
            this._lblCsvCap.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _lblLastCsvFile
            // 
            this._lblLastCsvFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this._lblLastCsvFile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblLastCsvFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblLastCsvFile.Font = new System.Drawing.Font("Consolas", 9F);
            this._lblLastCsvFile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._lblLastCsvFile.Location = new System.Drawing.Point(0, 58);
            this._lblLastCsvFile.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this._lblLastCsvFile.Name = "_lblLastCsvFile";
            this._lblLastCsvFile.Padding = new System.Windows.Forms.Padding(6, 4, 6, 0);
            this._lblLastCsvFile.Size = new System.Drawing.Size(608, 44);
            this._lblLastCsvFile.TabIndex = 2;
            this._lblLastCsvFile.Text = "—";
            // 
            // _lblRecCap
            // 
            this._lblRecCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblRecCap.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblRecCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblRecCap.Location = new System.Drawing.Point(0, 104);
            this._lblRecCap.Margin = new System.Windows.Forms.Padding(0);
            this._lblRecCap.Name = "_lblRecCap";
            this._lblRecCap.Size = new System.Drawing.Size(608, 22);
            this._lblRecCap.TabIndex = 3;
            this._lblRecCap.Text = "最近一条数据";
            this._lblRecCap.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _txtLastRecord
            // 
            this._txtLastRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this._txtLastRecord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtLastRecord.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtLastRecord.Font = new System.Drawing.Font("Consolas", 9.75F);
            this._txtLastRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._txtLastRecord.Location = new System.Drawing.Point(0, 128);
            this._txtLastRecord.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this._txtLastRecord.Multiline = true;
            this._txtLastRecord.Name = "_txtLastRecord";
            this._txtLastRecord.ReadOnly = true;
            this._txtLastRecord.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtLastRecord.Size = new System.Drawing.Size(608, 344);
            this._txtLastRecord.TabIndex = 4;
            this._txtLastRecord.WordWrap = false;
            // 
            // _gridLastRecord
            // 
            this._gridLastRecord.AllowUserToAddRows = false;
            this._gridLastRecord.AllowUserToDeleteRows = false;
            this._gridLastRecord.AllowUserToResizeColumns = true;
            this._gridLastRecord.AllowUserToResizeRows = false;
            this._gridLastRecord.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridLastRecord.BackgroundColor = System.Drawing.Color.White;
            this._gridLastRecord.ColumnHeadersHeight = 26;
            this._gridLastRecord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridLastRecord.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colRecField,
            this._colRecRow1,
            this._colRecRow2,
            this._colRecRow3,
            this._colRecRow4});
            this._gridLastRecord.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridLastRecord.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._gridLastRecord.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._gridLastRecord.Location = new System.Drawing.Point(0, 128);
            this._gridLastRecord.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this._gridLastRecord.MultiSelect = false;
            this._gridLastRecord.Name = "_gridLastRecord";
            this._gridLastRecord.ReadOnly = true;
            this._gridLastRecord.RowHeadersVisible = false;
            this._gridLastRecord.RowTemplate.Height = 24;
            this._gridLastRecord.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._gridLastRecord.Size = new System.Drawing.Size(608, 344);
            this._gridLastRecord.TabIndex = 4;
            this._gridLastRecord.Visible = false;
            // 
            // _colRecField
            // 
            this._colRecField.FillWeight = 26F;
            this._colRecField.HeaderText = "字段";
            this._colRecField.MinimumWidth = 80;
            this._colRecField.Name = "_colRecField";
            this._colRecField.ReadOnly = true;
            this._colRecField.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _colRecRow1
            // 
            this._colRecRow1.FillWeight = 18.5F;
            this._colRecRow1.HeaderText = "第1行";
            this._colRecRow1.MinimumWidth = 55;
            this._colRecRow1.Name = "_colRecRow1";
            this._colRecRow1.ReadOnly = true;
            this._colRecRow1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _colRecRow2
            // 
            this._colRecRow2.FillWeight = 18.5F;
            this._colRecRow2.HeaderText = "第2行";
            this._colRecRow2.MinimumWidth = 55;
            this._colRecRow2.Name = "_colRecRow2";
            this._colRecRow2.ReadOnly = true;
            this._colRecRow2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _colRecRow3
            // 
            this._colRecRow3.FillWeight = 18.5F;
            this._colRecRow3.HeaderText = "第3行";
            this._colRecRow3.MinimumWidth = 55;
            this._colRecRow3.Name = "_colRecRow3";
            this._colRecRow3.ReadOnly = true;
            this._colRecRow3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _colRecRow4
            // 
            this._colRecRow4.FillWeight = 18.5F;
            this._colRecRow4.HeaderText = "第4行";
            this._colRecRow4.MinimumWidth = 55;
            this._colRecRow4.Name = "_colRecRow4";
            this._colRecRow4.ReadOnly = true;
            this._colRecRow4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _lblCsvState
            // 
            this._lblCsvState.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCsvState.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblCsvState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblCsvState.Location = new System.Drawing.Point(0, 474);
            this._lblCsvState.Margin = new System.Windows.Forms.Padding(0);
            this._lblCsvState.Name = "_lblCsvState";
            this._lblCsvState.Size = new System.Drawing.Size(608, 22);
            this._lblCsvState.TabIndex = 4;
            this._lblCsvState.Text = "未连接";
            this._lblCsvState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _flowCsvRun
            // 
            this._flowCsvRun.Controls.Add(this._btnManualCsv);
            this._flowCsvRun.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowCsvRun.Location = new System.Drawing.Point(0, 496);
            this._flowCsvRun.Margin = new System.Windows.Forms.Padding(0);
            this._flowCsvRun.Name = "_flowCsvRun";
            this._flowCsvRun.Size = new System.Drawing.Size(608, 46);
            this._flowCsvRun.TabIndex = 5;
            this._flowCsvRun.WrapContents = false;
            // 
            // _btnManualCsv
            // 
            this._btnManualCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnManualCsv.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnManualCsv.Location = new System.Drawing.Point(0, 3);
            this._btnManualCsv.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this._btnManualCsv.Name = "_btnManualCsv";
            this._btnManualCsv.Size = new System.Drawing.Size(150, 36);
            this._btnManualCsv.TabIndex = 0;
            this._btnManualCsv.Text = "单次采集";
            this._btnManualCsv.UseVisualStyleBackColor = false;
            this._btnManualCsv.Click += new System.EventHandler(this.btnManualCsv_Click);
            // 
            // _navBar
            // 
            this._navBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this._navBar.Controls.Add(this._lblTitle);
            this._navBar.Controls.Add(this._tabRun);
            this._navBar.Controls.Add(this._tabSetup);
            this._navBar.Controls.Add(this._tabLabel);
            this._navBar.Controls.Add(this._plcPill);
            this._navBar.Controls.Add(this._lblClock);
            this._navBar.Controls.Add(this._cboLang);
            this._navBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._navBar.Location = new System.Drawing.Point(0, 0);
            this._navBar.Name = "_navBar";
            this._navBar.Size = new System.Drawing.Size(1280, 56);
            this._navBar.TabIndex = 0;
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.White;
            this._lblTitle.Location = new System.Drawing.Point(14, 16);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(192, 22);
            this._lblTitle.TabIndex = 0;
            this._lblTitle.Text = "PLC 条码打印 / 数据采集";
            // 
            // _tabRun
            // 
            this._tabRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(111)))), ((int)(((byte)(168)))));
            this._tabRun.FlatAppearance.BorderSize = 0;
            this._tabRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._tabRun.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold);
            this._tabRun.ForeColor = System.Drawing.Color.White;
            this._tabRun.Location = new System.Drawing.Point(330, 11);
            this._tabRun.Name = "_tabRun";
            this._tabRun.Size = new System.Drawing.Size(110, 34);
            this._tabRun.TabIndex = 2;
            this._tabRun.Text = "运行";
            this._tabRun.UseVisualStyleBackColor = false;
            this._tabRun.Click += new System.EventHandler(this.tabRun_Click);
            // 
            // _tabSetup
            // 
            this._tabSetup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this._tabSetup.FlatAppearance.BorderSize = 0;
            this._tabSetup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._tabSetup.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold);
            this._tabSetup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(212)))), ((int)(((byte)(223)))));
            this._tabSetup.Location = new System.Drawing.Point(444, 11);
            this._tabSetup.Name = "_tabSetup";
            this._tabSetup.Size = new System.Drawing.Size(110, 34);
            this._tabSetup.TabIndex = 3;
            this._tabSetup.Text = "设置";
            this._tabSetup.UseVisualStyleBackColor = false;
            this._tabSetup.Click += new System.EventHandler(this.tabSetup_Click);
            // 
            // _tabLabel
            // 
            this._tabLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this._tabLabel.FlatAppearance.BorderSize = 0;
            this._tabLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._tabLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold);
            this._tabLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(212)))), ((int)(((byte)(223)))));
            this._tabLabel.Location = new System.Drawing.Point(558, 11);
            this._tabLabel.Name = "_tabLabel";
            this._tabLabel.Size = new System.Drawing.Size(110, 34);
            this._tabLabel.TabIndex = 4;
            this._tabLabel.Text = "标签模板";
            this._tabLabel.UseVisualStyleBackColor = false;
            this._tabLabel.Click += new System.EventHandler(this.tabLabel_Click);
            // 
            // _plcPill
            // 
            this._plcPill.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._plcPill.BackColor = System.Drawing.Color.Transparent;
            this._plcPill.DotColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this._plcPill.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._plcPill.ForeColor = System.Drawing.Color.White;
            this._plcPill.Location = new System.Drawing.Point(816, 16);
            this._plcPill.Name = "_plcPill";
            this._plcPill.Size = new System.Drawing.Size(110, 24);
            this._plcPill.TabIndex = 5;
            this._plcPill.Text = "未连接";
            // 
            // _lblClock
            // 
            this._lblClock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._lblClock.Font = new System.Drawing.Font("Consolas", 9F);
            this._lblClock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(178)))), ((int)(((byte)(191)))));
            this._lblClock.Location = new System.Drawing.Point(990, 10);
            this._lblClock.Name = "_lblClock";
            this._lblClock.Size = new System.Drawing.Size(150, 34);
            this._lblClock.TabIndex = 6;
            this._lblClock.Text = "0000-00-00 00:00:00\nUTC+00:00";
            this._lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _cboLang
            // 
            this._cboLang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._cboLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboLang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cboLang.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._cboLang.Items.AddRange(new object[] {
            "中文",
            "English"});
            this._cboLang.Location = new System.Drawing.Point(1156, 17);
            this._cboLang.Name = "_cboLang";
            this._cboLang.Size = new System.Drawing.Size(104, 25);
            this._cboLang.TabIndex = 7;
            this._cboLang.SelectedIndexChanged += new System.EventHandler(this.cboLang_SelectedIndexChanged);
            // 
            // 
            // _bottom
            // 
            this._bottom.ColumnCount = 1;
            this._bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._bottom.Controls.Add(this._pnlLog, 0, 0);
            this._bottom.Controls.Add(this._statusBar, 0, 1);
            this._bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._bottom.Location = new System.Drawing.Point(0, 720);
            this._bottom.Margin = new System.Windows.Forms.Padding(0);
            this._bottom.Name = "_bottom";
            this._bottom.RowCount = 2;
            this._bottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this._bottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this._bottom.Size = new System.Drawing.Size(1280, 160);
            this._bottom.TabIndex = 2;
            // 
            // _pnlLog
            // 
            this._pnlLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this._pnlLog.Controls.Add(this._txtLog);
            this._pnlLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlLog.Location = new System.Drawing.Point(0, 0);
            this._pnlLog.Margin = new System.Windows.Forms.Padding(0);
            this._pnlLog.Name = "_pnlLog";
            this._pnlLog.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._pnlLog.Size = new System.Drawing.Size(1280, 120);
            this._pnlLog.TabIndex = 0;
            // 
            // _txtLog
            // 
            this._txtLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this._txtLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtLog.Font = new System.Drawing.Font("Consolas", 8.25F);
            this._txtLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this._txtLog.Location = new System.Drawing.Point(8, 4);
            this._txtLog.Multiline = true;
            this._txtLog.Name = "_txtLog";
            this._txtLog.ReadOnly = true;
            this._txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtLog.Size = new System.Drawing.Size(1264, 112);
            this._txtLog.TabIndex = 0;
            this._txtLog.WordWrap = false;
            // 
            // _statusBar
            // 
            this._statusBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(233)))), ((int)(((byte)(239)))));
            this._statusBar.Controls.Add(this._btnToggleLog);
            this._statusBar.Controls.Add(this._btnClearLog);
            this._statusBar.Controls.Add(this._btnOpenLog);
            this._statusBar.Controls.Add(this._lblLast);
            this._statusBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._statusBar.Location = new System.Drawing.Point(0, 120);
            this._statusBar.Margin = new System.Windows.Forms.Padding(0);
            this._statusBar.Name = "_statusBar";
            this._statusBar.Size = new System.Drawing.Size(1280, 40);
            this._statusBar.TabIndex = 1;
            // 
            // _btnToggleLog
            // 
            this._btnToggleLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnToggleLog.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnToggleLog.Location = new System.Drawing.Point(8, 7);
            this._btnToggleLog.Name = "_btnToggleLog";
            this._btnToggleLog.Size = new System.Drawing.Size(104, 26);
            this._btnToggleLog.TabIndex = 0;
            this._btnToggleLog.Text = "运行日志 ▴";
            this._btnToggleLog.UseVisualStyleBackColor = false;
            this._btnToggleLog.Click += new System.EventHandler(this.btnToggleLog_Click);
            // 
            // _btnClearLog
            // 
            this._btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClearLog.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnClearLog.Location = new System.Drawing.Point(118, 7);
            this._btnClearLog.Name = "_btnClearLog";
            this._btnClearLog.Size = new System.Drawing.Size(64, 26);
            this._btnClearLog.TabIndex = 1;
            this._btnClearLog.Text = "清空";
            this._btnClearLog.UseVisualStyleBackColor = false;
            this._btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // _btnOpenLog
            // 
            this._btnOpenLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnOpenLog.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnOpenLog.Location = new System.Drawing.Point(188, 7);
            this._btnOpenLog.Name = "_btnOpenLog";
            this._btnOpenLog.Size = new System.Drawing.Size(96, 26);
            this._btnOpenLog.TabIndex = 2;
            this._btnOpenLog.Text = "打开日志目录";
            this._btnOpenLog.UseVisualStyleBackColor = false;
            this._btnOpenLog.Click += new System.EventHandler(this.btnOpenLog_Click);
            // 
            // _lblLast
            // 
            this._lblLast.AutoSize = true;
            this._lblLast.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lblLast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblLast.Location = new System.Drawing.Point(300, 12);
            this._lblLast.Name = "_lblLast";
            this._lblLast.Size = new System.Drawing.Size(81, 17);
            this._lblLast.TabIndex = 3;
            this._lblLast.Text = "当前模板：—";
            // 
            // _timerStatus
            // 
            this._timerStatus.Interval = 400;
            this._timerStatus.Tick += new System.EventHandler(this.timerStatus_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(1280, 880);
            this.Controls.Add(this._content);
            this.Controls.Add(this._bottom);
            this.Controls.Add(this._navBar);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1160, 760);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PLC 条码打印 / 数据采集";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this._content.ResumeLayout(false);
            this._pageRun.ResumeLayout(false);
            this._cardRunStatus.ResumeLayout(false);
            this._runStatusBox.ResumeLayout(false);
            this._flowRunStatus.ResumeLayout(false);
            this._flowRunStatus.PerformLayout();
            this._cardRunSeg.ResumeLayout(false);
            this._runSegBox.ResumeLayout(false);
            this._flowSegTop.ResumeLayout(false);
            this._flowSegTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numCopies)).EndInit();
            this._flowSegRun.ResumeLayout(false);
            this._cardRunCsv.ResumeLayout(false);
            this._runCsvBox.ResumeLayout(false);
            this._runCsvBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridLastRecord)).EndInit();
            this._flowCsvTop.ResumeLayout(false);
            this._flowCsvTop.PerformLayout();
            this._flowCsvRun.ResumeLayout(false);
            this._navBar.ResumeLayout(false);
            this._navBar.PerformLayout();
            this._bottom.ResumeLayout(false);
            this._pnlLog.ResumeLayout(false);
            this._pnlLog.PerformLayout();
            this._statusBar.ResumeLayout(false);
            this._statusBar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel _navBar;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Button _tabRun;
        private System.Windows.Forms.Button _tabSetup;
        private System.Windows.Forms.Button _tabLabel;
        private PlcZebraTool.Pill _plcPill;
        private System.Windows.Forms.Label _lblClock;
        private System.Windows.Forms.ComboBox _cboLang;
        private System.Windows.Forms.TableLayoutPanel _pageRun;
        private System.Windows.Forms.GroupBox _cardRunSeg;
        private System.Windows.Forms.TableLayoutPanel _runSegBox;
        private System.Windows.Forms.FlowLayoutPanel _flowSegTop;
        private System.Windows.Forms.Label _lblCopies;
        private System.Windows.Forms.NumericUpDown _numCopies;
        private System.Windows.Forms.Label _lblBigCap;
        private System.Windows.Forms.Label _lblBigBarcode;
        private System.Windows.Forms.Label _lblSegState;
        private System.Windows.Forms.FlowLayoutPanel _flowSegRun;
        private System.Windows.Forms.Button _btnReadPreview;
        private System.Windows.Forms.Button _btnPrint;
        private System.Windows.Forms.GroupBox _cardRunCsv;
        private System.Windows.Forms.TableLayoutPanel _runCsvBox;
        private System.Windows.Forms.FlowLayoutPanel _flowCsvTop;
        private System.Windows.Forms.CheckBox _chkCsvEnabled;
        private System.Windows.Forms.Label _lblCsvCap;
        private System.Windows.Forms.Label _lblLastCsvFile;
        private System.Windows.Forms.Label _lblRecCap;
        private System.Windows.Forms.TextBox _txtLastRecord;
        private PlcZebraTool.DataGrid _gridLastRecord;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecField;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecRow1;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecRow2;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecRow3;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colRecRow4;
        private System.Windows.Forms.Label _lblCsvState;
        private System.Windows.Forms.FlowLayoutPanel _flowCsvRun;
        private System.Windows.Forms.Button _btnManualCsv;
        private System.Windows.Forms.GroupBox _cardRunStatus;
        private System.Windows.Forms.TableLayoutPanel _runStatusBox;
        private System.Windows.Forms.FlowLayoutPanel _flowRunStatus;
        private System.Windows.Forms.Label _lblRunPlc;
        private System.Windows.Forms.Label _lblStation;
        private System.Windows.Forms.Button _btnConnect;
        private System.Windows.Forms.Button _btnDisconnect;
        private System.Windows.Forms.TableLayoutPanel _bottom;
        private System.Windows.Forms.Panel _pnlLog;
        private System.Windows.Forms.TextBox _txtLog;
        private System.Windows.Forms.Panel _statusBar;
        private System.Windows.Forms.Button _btnToggleLog;
        private System.Windows.Forms.Button _btnClearLog;
        private System.Windows.Forms.Button _btnOpenLog;
        private System.Windows.Forms.Label _lblLast;
        private System.Windows.Forms.Timer _timerStatus;
        private System.Windows.Forms.Panel _content;
    }
}
