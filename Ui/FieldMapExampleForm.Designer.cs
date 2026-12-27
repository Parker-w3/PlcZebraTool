namespace PlcZebraTool
{
    partial class FieldMapExampleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FieldMapExampleForm));
            this._txt = new System.Windows.Forms.TextBox();
            this._btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // _txt
            // 
            this._txt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txt.BackColor = System.Drawing.Color.White;
            this._txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txt.Font = new System.Drawing.Font("Consolas", 10F);
            this._txt.Location = new System.Drawing.Point(12, 12);
            this._txt.Multiline = true;
            this._txt.Name = "_txt";
            this._txt.ReadOnly = true;
            this._txt.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this._txt.Size = new System.Drawing.Size(856, 560);
            this._txt.TabIndex = 0;
            this._txt.WordWrap = false;
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnClose.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this._btnClose.Location = new System.Drawing.Point(752, 586);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(116, 32);
            this._btnClose.TabIndex = 1;
            this._btnClose.Text = "关闭";
            this._btnClose.UseVisualStyleBackColor = true;
            // 
            // FieldMapExampleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(880, 630);
            this.Controls.Add(this._txt);
            this.Controls.Add(this._btnClose);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(560, 360);
            this.Name = "FieldMapExampleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "字段映射示例";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.TextBox _txt;
        private System.Windows.Forms.Button _btnClose;
    }
}
