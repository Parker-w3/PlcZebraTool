using System;
using System.Windows.Forms;

namespace PlcZebraTool
{
    /// <summary>
    /// 字段映射示例：把“当前模板 + 当前设置”生成一份具体对照给操作工看，
    /// 文字由 LabelTemplateForm 生成，这个窗口只负责显示。界面在 Ui\FieldMapExampleForm.Designer.cs。
    /// </summary>
    public partial class FieldMapExampleForm : Form
    {
        public FieldMapExampleForm(string title, string text)
        {
            InitializeComponent();
            Text = title;
            _txt.Text = text ?? "";
            _txt.Select(0, 0);
            _btnClose.Click += (s, e) => Close();
        }
    }
}
