namespace PlcZebraTool
{
    partial class LabelTemplateForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LabelTemplateForm));
            this._grpList = new System.Windows.Forms.GroupBox();
            this._lstTemplates = new System.Windows.Forms.ListBox();
            this._btnImport = new System.Windows.Forms.Button();
            this._btnNew = new System.Windows.Forms.Button();
            this._btnCopy = new System.Windows.Forms.Button();
            this._btnDelete = new System.Windows.Forms.Button();
            this._btnSetActive = new System.Windows.Forms.Button();
            this._lblCurrent = new System.Windows.Forms.Label();
            this._grpDetail = new System.Windows.Forms.GroupBox();
            this._lblName = new System.Windows.Forms.Label();
            this._txtName = new System.Windows.Forms.TextBox();
            this._lblMode = new System.Windows.Forms.Label();
            this._cboMode = new System.Windows.Forms.ComboBox();
            this._lblStored = new System.Windows.Forms.Label();
            this._txtStored = new System.Windows.Forms.TextBox();
            this._lblZpl = new System.Windows.Forms.Label();
            this._txtZpl = new System.Windows.Forms.TextBox();
            this._btnFormat = new System.Windows.Forms.Button();
            this._lblFields = new System.Windows.Forms.Label();
            this._gridFields = new PlcZebraTool.DataGrid();
            this._colFieldNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colFieldSource = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colFieldSegment = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._colFieldText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._btnAddField = new System.Windows.Forms.Button();
            this._btnDelField = new System.Windows.Forms.Button();
            this._btnExample = new System.Windows.Forms.Button();
            this._btnSend = new System.Windows.Forms.Button();
            this._btnTest = new System.Windows.Forms.Button();
            this._btnPreview = new System.Windows.Forms.Button();
            this._lblHint = new System.Windows.Forms.Label();
            this._btnOk = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._grpList.SuspendLayout();
            this._grpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridFields)).BeginInit();
            this.SuspendLayout();
            // 
            // _grpList
            // 
            this._grpList.Controls.Add(this._lstTemplates);
            this._grpList.Controls.Add(this._btnImport);
            this._grpList.Controls.Add(this._btnNew);
            this._grpList.Controls.Add(this._btnCopy);
            this._grpList.Controls.Add(this._btnDelete);
            this._grpList.Controls.Add(this._btnSetActive);
            this._grpList.Controls.Add(this._lblCurrent);
            this._grpList.Location = new System.Drawing.Point(12, 12);
            this._grpList.Name = "_grpList";
            this._grpList.Size = new System.Drawing.Size(200, 486);
            this._grpList.TabIndex = 0;
            this._grpList.TabStop = false;
            this._grpList.Text = "标签模板";
            // 
            // _lstTemplates
            // 
            this._lstTemplates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this._lstTemplates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lstTemplates.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._lstTemplates.FormattingEnabled = true;
            this._lstTemplates.IntegralHeight = false;
            this._lstTemplates.ItemHeight = 17;
            this._lstTemplates.Location = new System.Drawing.Point(8, 24);
            this._lstTemplates.Name = "_lstTemplates";
            this._lstTemplates.Size = new System.Drawing.Size(184, 330);
            this._lstTemplates.TabIndex = 0;
            // 
            // _btnImport
            // 
            this._btnImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnImport.Location = new System.Drawing.Point(8, 362);
            this._btnImport.Name = "_btnImport";
            this._btnImport.Size = new System.Drawing.Size(88, 28);
            this._btnImport.TabIndex = 1;
            this._btnImport.Text = "导入 .ZPL";
            this._btnImport.UseVisualStyleBackColor = true;
            // 
            // _btnNew
            // 
            this._btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnNew.Location = new System.Drawing.Point(104, 362);
            this._btnNew.Name = "_btnNew";
            this._btnNew.Size = new System.Drawing.Size(88, 28);
            this._btnNew.TabIndex = 2;
            this._btnNew.Text = "新建";
            this._btnNew.UseVisualStyleBackColor = true;
            // 
            // _btnCopy
            // 
            this._btnCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnCopy.Location = new System.Drawing.Point(8, 394);
            this._btnCopy.Name = "_btnCopy";
            this._btnCopy.Size = new System.Drawing.Size(88, 28);
            this._btnCopy.TabIndex = 3;
            this._btnCopy.Text = "复制";
            this._btnCopy.UseVisualStyleBackColor = true;
            // 
            // _btnDelete
            // 
            this._btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnDelete.Location = new System.Drawing.Point(104, 394);
            this._btnDelete.Name = "_btnDelete";
            this._btnDelete.Size = new System.Drawing.Size(88, 28);
            this._btnDelete.TabIndex = 4;
            this._btnDelete.Text = "删除";
            this._btnDelete.UseVisualStyleBackColor = true;
            // 
            // _btnSetActive
            // 
            this._btnSetActive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnSetActive.Location = new System.Drawing.Point(8, 428);
            this._btnSetActive.Name = "_btnSetActive";
            this._btnSetActive.Size = new System.Drawing.Size(184, 30);
            this._btnSetActive.TabIndex = 5;
            this._btnSetActive.Text = "设为当前使用的标签";
            this._btnSetActive.UseVisualStyleBackColor = true;
            // 
            // _lblCurrent
            // 
            this._lblCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._lblCurrent.AutoEllipsis = true;
            this._lblCurrent.Location = new System.Drawing.Point(8, 462);
            this._lblCurrent.Name = "_lblCurrent";
            this._lblCurrent.Size = new System.Drawing.Size(184, 18);
            this._lblCurrent.TabIndex = 6;
            this._lblCurrent.Text = "当前使用：-";
            // 
            // _grpDetail
            // 
            this._grpDetail.Controls.Add(this._lblName);
            this._grpDetail.Controls.Add(this._txtName);
            this._grpDetail.Controls.Add(this._lblMode);
            this._grpDetail.Controls.Add(this._cboMode);
            this._grpDetail.Controls.Add(this._lblStored);
            this._grpDetail.Controls.Add(this._txtStored);
            this._grpDetail.Controls.Add(this._lblZpl);
            this._grpDetail.Controls.Add(this._txtZpl);
            this._grpDetail.Controls.Add(this._btnFormat);
            this._grpDetail.Controls.Add(this._lblFields);
            this._grpDetail.Controls.Add(this._gridFields);
            this._grpDetail.Controls.Add(this._btnAddField);
            this._grpDetail.Controls.Add(this._btnDelField);
            this._grpDetail.Controls.Add(this._btnExample);
            this._grpDetail.Location = new System.Drawing.Point(220, 12);
            this._grpDetail.Name = "_grpDetail";
            this._grpDetail.Size = new System.Drawing.Size(668, 486);
            this._grpDetail.TabIndex = 1;
            this._grpDetail.TabStop = false;
            this._grpDetail.Text = "模板内容";
            // 
            // _lblName
            // 
            this._lblName.AutoSize = true;
            this._lblName.Location = new System.Drawing.Point(12, 30);
            this._lblName.Name = "_lblName";
            this._lblName.Size = new System.Drawing.Size(32, 17);
            this._lblName.TabIndex = 0;
            this._lblName.Text = "名称";
            // 
            // _txtName
            // 
            this._txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtName.Location = new System.Drawing.Point(56, 27);
            this._txtName.Name = "_txtName";
            this._txtName.Size = new System.Drawing.Size(132, 23);
            this._txtName.TabIndex = 1;
            // 
            // _lblMode
            // 
            this._lblMode.AutoSize = true;
            this._lblMode.Location = new System.Drawing.Point(196, 30);
            this._lblMode.Name = "_lblMode";
            this._lblMode.Size = new System.Drawing.Size(32, 17);
            this._lblMode.TabIndex = 2;
            this._lblMode.Text = "方式";
            // 
            // _cboMode
            // 
            this._cboMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboMode.FormattingEnabled = true;
            this._cboMode.Location = new System.Drawing.Point(240, 27);
            this._cboMode.Name = "_cboMode";
            this._cboMode.Size = new System.Drawing.Size(148, 25);
            this._cboMode.TabIndex = 3;
            // 
            // _lblStored
            // 
            this._lblStored.AutoSize = true;
            this._lblStored.Location = new System.Drawing.Point(396, 30);
            this._lblStored.Name = "_lblStored";
            this._lblStored.Size = new System.Drawing.Size(44, 17);
            this._lblStored.TabIndex = 4;
            this._lblStored.Text = "存储名";
            // 
            // _txtStored
            // 
            this._txtStored.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtStored.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtStored.Location = new System.Drawing.Point(480, 27);
            this._txtStored.Name = "_txtStored";
            this._txtStored.Size = new System.Drawing.Size(176, 23);
            this._txtStored.TabIndex = 5;
            // 
            // _lblZpl
            // 
            this._lblZpl.Location = new System.Drawing.Point(12, 62);
            this._lblZpl.Name = "_lblZpl";
            this._lblZpl.Size = new System.Drawing.Size(80, 18);
            this._lblZpl.TabIndex = 6;
            this._lblZpl.Text = "ZPL 内容";
            // 
            // _txtZpl
            // 
            this._txtZpl.AcceptsReturn = true;
            this._txtZpl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtZpl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtZpl.Font = new System.Drawing.Font("Consolas", 9F);
            this._txtZpl.Location = new System.Drawing.Point(12, 82);
            this._txtZpl.Multiline = true;
            this._txtZpl.Name = "_txtZpl";
            this._txtZpl.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this._txtZpl.Size = new System.Drawing.Size(644, 196);
            this._txtZpl.TabIndex = 7;
            this._txtZpl.WordWrap = false;
            // 
            // _btnFormat
            // 
            this._btnFormat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnFormat.Location = new System.Drawing.Point(92, 60);
            this._btnFormat.Name = "_btnFormat";
            this._btnFormat.Size = new System.Drawing.Size(120, 22);
            this._btnFormat.TabIndex = 8;
            this._btnFormat.Text = "格式化";
            this._btnFormat.UseVisualStyleBackColor = true;
            // 
            // _lblFields
            // 
            this._lblFields.Location = new System.Drawing.Point(12, 284);
            this._lblFields.Name = "_lblFields";
            this._lblFields.Size = new System.Drawing.Size(644, 34);
            this._lblFields.TabIndex = 8;
            this._lblFields.Text = "字段映射";
            // 
            // _gridFields
            // 
            this._gridFields.AllowUserToAddRows = false;
            this._gridFields.AllowUserToDeleteRows = false;
            this._gridFields.AllowUserToResizeColumns = false;
            this._gridFields.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this._gridFields.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._gridFields.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._gridFields.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridFields.BackgroundColor = System.Drawing.Color.White;
            this._gridFields.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridFields.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._gridFields.ColumnHeadersHeight = 26;
            this._gridFields.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridFields.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colFieldNo,
            this._colFieldSource,
            this._colFieldSegment,
            this._colFieldText});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(226)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._gridFields.DefaultCellStyle = dataGridViewCellStyle3;
            this._gridFields.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._gridFields.EnableHeadersVisualStyles = false;
            this._gridFields.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._gridFields.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(196)))), ((int)(((byte)(206)))));
            this._gridFields.Location = new System.Drawing.Point(12, 320);
            this._gridFields.MultiSelect = false;
            this._gridFields.Name = "_gridFields";
            this._gridFields.RowHeadersVisible = false;
            this._gridFields.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._gridFields.Size = new System.Drawing.Size(496, 152);
            this._gridFields.TabIndex = 9;
            // 
            // _colFieldNo
            // 
            this._colFieldNo.DataPropertyName = "Number";
            this._colFieldNo.HeaderText = "字段号";
            this._colFieldNo.Name = "_colFieldNo";
            // 
            // _colFieldSource
            // 
            this._colFieldSource.DataPropertyName = "Source";
            this._colFieldSource.HeaderText = "内容";
            this._colFieldSource.Name = "_colFieldSource";
            // 
            // _colFieldSegment
            // 
            this._colFieldSegment.DataPropertyName = "SegmentName";
            this._colFieldSegment.HeaderText = "条码段（选 Segment 时用）";
            this._colFieldSegment.MaxDropDownItems = 12;
            this._colFieldSegment.Name = "_colFieldSegment";
            // 
            // _colFieldText
            // 
            this._colFieldText.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._colFieldText.DataPropertyName = "Text";
            this._colFieldText.HeaderText = "固定文本（选“固定”时用）";
            this._colFieldText.Name = "_colFieldText";
            // 
            // _btnAddField
            // 
            this._btnAddField.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnAddField.Location = new System.Drawing.Point(516, 320);
            this._btnAddField.Name = "_btnAddField";
            this._btnAddField.Size = new System.Drawing.Size(140, 28);
            this._btnAddField.TabIndex = 10;
            this._btnAddField.Text = "加一行";
            this._btnAddField.UseVisualStyleBackColor = true;
            // 
            // _btnDelField
            // 
            this._btnDelField.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnDelField.Location = new System.Drawing.Point(516, 354);
            this._btnDelField.Name = "_btnDelField";
            this._btnDelField.Size = new System.Drawing.Size(140, 28);
            this._btnDelField.TabIndex = 11;
            this._btnDelField.Text = "删一行";
            this._btnDelField.UseVisualStyleBackColor = true;
            // 
            // _btnExample
            // 
            this._btnExample.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnExample.Location = new System.Drawing.Point(516, 388);
            this._btnExample.Name = "_btnExample";
            this._btnExample.Size = new System.Drawing.Size(140, 28);
            this._btnExample.TabIndex = 21;
            this._btnExample.Text = "示例";
            this._btnExample.UseVisualStyleBackColor = true;
            // 
            // _btnSend
            // 
            this._btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnSend.Location = new System.Drawing.Point(12, 512);
            this._btnSend.Name = "_btnSend";
            this._btnSend.Size = new System.Drawing.Size(140, 32);
            this._btnSend.TabIndex = 2;
            this._btnSend.Text = "下发到打印机";
            this._btnSend.UseVisualStyleBackColor = true;
            // 
            // _btnTest
            // 
            this._btnTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnTest.Location = new System.Drawing.Point(160, 512);
            this._btnTest.Name = "_btnTest";
            this._btnTest.Size = new System.Drawing.Size(110, 32);
            this._btnTest.TabIndex = 3;
            this._btnTest.Text = "测试打印";
            this._btnTest.UseVisualStyleBackColor = true;
            // 
            // _btnPreview
            // 
            this._btnPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnPreview.Location = new System.Drawing.Point(278, 512);
            this._btnPreview.Name = "_btnPreview";
            this._btnPreview.Size = new System.Drawing.Size(110, 32);
            this._btnPreview.TabIndex = 4;
            this._btnPreview.Text = "预览";
            this._btnPreview.UseVisualStyleBackColor = true;
            // 
            // _lblHint
            // 
            this._lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._lblHint.AutoEllipsis = true;
            this._lblHint.Location = new System.Drawing.Point(398, 518);
            this._lblHint.Name = "_lblHint";
            this._lblHint.Size = new System.Drawing.Size(290, 20);
            this._lblHint.TabIndex = 4;
            this._lblHint.Text = "导入后自动保存到 config.xml，下次开机模板还在";
            // 
            // _btnOk
            // 
            this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOk.Location = new System.Drawing.Point(700, 512);
            this._btnOk.Name = "_btnOk";
            this._btnOk.Size = new System.Drawing.Size(90, 32);
            this._btnOk.TabIndex = 5;
            this._btnOk.Text = "确定";
            this._btnOk.UseVisualStyleBackColor = true;
            // 
            // _btnCancel
            // 
            this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.Location = new System.Drawing.Point(796, 512);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(90, 32);
            this._btnCancel.TabIndex = 6;
            this._btnCancel.Text = "取消";
            this._btnCancel.UseVisualStyleBackColor = true;
            // 
            // LabelTemplateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(900, 556);
            this.Controls.Add(this._grpList);
            this.Controls.Add(this._grpDetail);
            this.Controls.Add(this._btnSend);
            this.Controls.Add(this._btnTest);
            this.Controls.Add(this._btnPreview);
            this.Controls.Add(this._lblHint);
            this.Controls.Add(this._btnOk);
            this.Controls.Add(this._btnCancel);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 556);
            this.Name = "LabelTemplateForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "标签模板";
            this._grpList.ResumeLayout(false);
            this._grpDetail.ResumeLayout(false);
            this._grpDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridFields)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox _grpList;
        private System.Windows.Forms.ListBox _lstTemplates;
        private System.Windows.Forms.Button _btnImport;
        private System.Windows.Forms.Button _btnNew;
        private System.Windows.Forms.Button _btnCopy;
        private System.Windows.Forms.Button _btnDelete;
        private System.Windows.Forms.Button _btnSetActive;
        private System.Windows.Forms.Label _lblCurrent;
        private System.Windows.Forms.GroupBox _grpDetail;
        private System.Windows.Forms.Label _lblName;
        private System.Windows.Forms.TextBox _txtName;
        private System.Windows.Forms.Label _lblMode;
        private System.Windows.Forms.ComboBox _cboMode;
        private System.Windows.Forms.Label _lblStored;
        private System.Windows.Forms.TextBox _txtStored;
        private System.Windows.Forms.Label _lblZpl;
        private System.Windows.Forms.TextBox _txtZpl;
        private System.Windows.Forms.Label _lblFields;
        private PlcZebraTool.DataGrid _gridFields;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFieldNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colFieldSource;
        private System.Windows.Forms.DataGridViewComboBoxColumn _colFieldSegment;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFieldText;
        private System.Windows.Forms.Button _btnAddField;
        private System.Windows.Forms.Button _btnDelField;
        private System.Windows.Forms.Button _btnExample;
        private System.Windows.Forms.Button _btnFormat;
        private System.Windows.Forms.Button _btnSend;
        private System.Windows.Forms.Button _btnTest;
        private System.Windows.Forms.Button _btnPreview;
        private System.Windows.Forms.Label _lblHint;
        private System.Windows.Forms.Button _btnOk;
        private System.Windows.Forms.Button _btnCancel;
    }
}
