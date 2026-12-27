namespace PlcZebraTool
{
    partial class ZplPreviewForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ZplPreviewForm));
            this._topPanel = new System.Windows.Forms.Panel();
            this._lblTpl = new System.Windows.Forms.Label();
            this._lblSize = new System.Windows.Forms.Label();
            this._lblTip = new System.Windows.Forms.Label();
            this._lblDpi = new System.Windows.Forms.Label();
            this._cboDpi = new System.Windows.Forms.ComboBox();
            this._lblZoom = new System.Windows.Forms.Label();
            this._cboZoom = new System.Windows.Forms.ComboBox();
            this._panel = new System.Windows.Forms.Panel();
            this._pic = new System.Windows.Forms.PictureBox();
            this._bottomPanel = new System.Windows.Forms.Panel();
            this._btnPrint = new System.Windows.Forms.Button();
            this._btnClose = new System.Windows.Forms.Button();
            this._topPanel.SuspendLayout();
            this._panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._pic)).BeginInit();
            this._bottomPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _topPanel
            // 
            this._topPanel.BackColor = System.Drawing.Color.White;
            this._topPanel.Controls.Add(this._lblTpl);
            this._topPanel.Controls.Add(this._lblSize);
            this._topPanel.Controls.Add(this._lblTip);
            this._topPanel.Controls.Add(this._lblDpi);
            this._topPanel.Controls.Add(this._cboDpi);
            this._topPanel.Controls.Add(this._lblZoom);
            this._topPanel.Controls.Add(this._cboZoom);
            this._topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._topPanel.Location = new System.Drawing.Point(0, 0);
            this._topPanel.Name = "_topPanel";
            this._topPanel.Size = new System.Drawing.Size(980, 84);
            this._topPanel.TabIndex = 0;
            // 
            // _lblTpl
            // 
            this._lblTpl.AutoSize = true;
            this._lblTpl.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblTpl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this._lblTpl.Location = new System.Drawing.Point(16, 14);
            this._lblTpl.Name = "_lblTpl";
            this._lblTpl.Size = new System.Drawing.Size(49, 17);
            this._lblTpl.TabIndex = 0;
            this._lblTpl.Text = "模板：-";
            // 
            // _lblSize
            // 
            this._lblSize.AutoSize = true;
            this._lblSize.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblSize.Location = new System.Drawing.Point(250, 15);
            this._lblSize.Name = "_lblSize";
            this._lblSize.Size = new System.Drawing.Size(67, 16);
            this._lblSize.TabIndex = 1;
            this._lblSize.Text = "内容尺寸：-";
            // 
            // _lblTip
            // 
            this._lblTip.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._lblTip.AutoSize = true;
            this._lblTip.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblTip.Location = new System.Drawing.Point(16, 48);
            this._lblTip.Name = "_lblTip";
            this._lblTip.Size = new System.Drawing.Size(29, 16);
            this._lblTip.TabIndex = 1;
            this._lblTip.Text = "提示";
            // 
            // _lblDpi
            // 
            this._lblDpi.AutoSize = true;
            this._lblDpi.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this._lblDpi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(100)))), ((int)(((byte)(112)))));
            this._lblDpi.Location = new System.Drawing.Point(700, 15);
            this._lblDpi.Name = "_lblDpi";
            this._lblDpi.Size = new System.Drawing.Size(25, 16);
            this._lblDpi.TabIndex = 8;
            this._lblDpi.Text = "DPI";
            // 
            // _cboDpi
            // 
            this._cboDpi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboDpi.FormattingEnabled = true;
            this._cboDpi.Location = new System.Drawing.Point(732, 11);
            this._cboDpi.Name = "_cboDpi";
            this._cboDpi.Size = new System.Drawing.Size(56, 25);
            this._cboDpi.TabIndex = 9;
            // 
            // _lblZoom
            // 
            this._lblZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._lblZoom.AutoSize = true;
            this._lblZoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(107)))), ((int)(((byte)(123)))));
            this._lblZoom.Location = new System.Drawing.Point(790, 15);
            this._lblZoom.Name = "_lblZoom";
            this._lblZoom.Size = new System.Drawing.Size(32, 17);
            this._lblZoom.TabIndex = 2;
            this._lblZoom.Text = "缩放";
            // 
            // _cboZoom
            // 
            this._cboZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._cboZoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboZoom.FormattingEnabled = true;
            this._cboZoom.Location = new System.Drawing.Point(830, 11);
            this._cboZoom.Name = "_cboZoom";
            this._cboZoom.Size = new System.Drawing.Size(126, 25);
            this._cboZoom.TabIndex = 3;
            // 
            // _panel
            // 
            this._panel.AutoScroll = true;
            this._panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(234)))));
            this._panel.Controls.Add(this._pic);
            this._panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._panel.Location = new System.Drawing.Point(0, 96);
            this._panel.Name = "_panel";
            this._panel.Padding = new System.Windows.Forms.Padding(20);
            this._panel.Size = new System.Drawing.Size(980, 552);
            this._panel.TabIndex = 1;
            // 
            // _pic
            // 
            this._pic.BackColor = System.Drawing.Color.White;
            this._pic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pic.Location = new System.Drawing.Point(20, 20);
            this._pic.Name = "_pic";
            this._pic.Size = new System.Drawing.Size(200, 160);
            this._pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._pic.TabIndex = 0;
            this._pic.TabStop = false;
            // 
            // _bottomPanel
            // 
            this._bottomPanel.BackColor = System.Drawing.Color.White;
            this._bottomPanel.Controls.Add(this._btnPrint);
            this._bottomPanel.Controls.Add(this._btnClose);
            this._bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._bottomPanel.Location = new System.Drawing.Point(0, 648);
            this._bottomPanel.Name = "_bottomPanel";
            this._bottomPanel.Size = new System.Drawing.Size(980, 52);
            this._bottomPanel.TabIndex = 2;
            // 
            // _btnPrint
            // 
            this._btnPrint.Location = new System.Drawing.Point(16, 10);
            this._btnPrint.Name = "_btnPrint";
            this._btnPrint.Size = new System.Drawing.Size(120, 32);
            this._btnPrint.TabIndex = 0;
            this._btnPrint.Text = "打印…";
            this._btnPrint.UseVisualStyleBackColor = true;
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnClose.Location = new System.Drawing.Point(856, 10);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(108, 32);
            this._btnClose.TabIndex = 2;
            this._btnClose.Text = "关闭";
            this._btnClose.UseVisualStyleBackColor = true;
            // 
            // ZplPreviewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._btnClose;
            this.ClientSize = new System.Drawing.Size(980, 700);
            this.Controls.Add(this._panel);
            this.Controls.Add(this._topPanel);
            this.Controls.Add(this._bottomPanel);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(720, 520);
            this.Name = "ZplPreviewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "标签预览";
            this._topPanel.ResumeLayout(false);
            this._topPanel.PerformLayout();
            this._panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._pic)).EndInit();
            this._bottomPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel _topPanel;
        private System.Windows.Forms.Label _lblTpl;
        private System.Windows.Forms.Label _lblSize;
        private System.Windows.Forms.Label _lblDpi;
        private System.Windows.Forms.ComboBox _cboDpi;
        private System.Windows.Forms.Label _lblZoom;
        private System.Windows.Forms.ComboBox _cboZoom;
        private System.Windows.Forms.Panel _panel;
        private System.Windows.Forms.PictureBox _pic;
        private System.Windows.Forms.Panel _bottomPanel;
        private System.Windows.Forms.Button _btnPrint;
        private System.Windows.Forms.Label _lblTip;
        private System.Windows.Forms.Button _btnClose;
    }
}
