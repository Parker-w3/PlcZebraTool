using System;
using System.Drawing;
using System.Windows.Forms;

namespace PlcZebraTool
{
    /// <summary>
    /// 工业上位机风格的统一配色 / 字体 / 控件样式。
    /// 设计原则：深色顶栏 + 浅灰工作区 + 白底方角面板 + 1px 实线边框 + 表格密集型行高，
    /// 不用圆角、不用阴影，避免现场看久了发虚。
    /// </summary>
    public static class Theme
    {
        // ---------- 颜色 ----------
        public static readonly Color Bg = Color.FromArgb(221, 227, 234);          // 窗口工作区底色
        public static readonly Color PanelBg = Color.White;                        // 面板底色
        public static readonly Color PanelAlt = Color.FromArgb(246, 248, 250);     // 只读区 / 表头底
        public static readonly Color Border = Color.FromArgb(154, 167, 180);       // 面板 / 输入框边框
        public static readonly Color BorderSoft = Color.FromArgb(197, 206, 214);

        public static readonly Color NavBg = Color.FromArgb(36, 49, 61);           // 顶部导航栏
        public static readonly Color NavText = Color.FromArgb(201, 212, 223);
        public static readonly Color NavActive = Color.FromArgb(30, 111, 168);     // 导航选中
        public static readonly Color NavHover = Color.FromArgb(52, 68, 84);
        public static readonly Color NavSubText = Color.FromArgb(140, 156, 170);

        public static readonly Color TextMain = Color.FromArgb(23, 32, 42);
        public static readonly Color TextSub = Color.FromArgb(91, 107, 123);

        public static readonly Color Primary = Color.FromArgb(21, 101, 168);
        public static readonly Color PrimaryHover = Color.FromArgb(27, 121, 198);
        public static readonly Color PrimaryPress = Color.FromArgb(17, 78, 130);
        public static readonly Color PrimarySoft = Color.FromArgb(223, 236, 247);

        public static readonly Color BtnFace = Color.FromArgb(242, 245, 248);
        public static readonly Color BtnFaceHover = Color.FromArgb(231, 237, 243);
        public static readonly Color BtnBorder = Color.FromArgb(154, 167, 180);

        public static readonly Color Success = Color.FromArgb(46, 158, 79);
        public static readonly Color Warn = Color.FromArgb(217, 140, 0);
        public static readonly Color Danger = Color.FromArgb(192, 57, 43);
        public static readonly Color Idle = Color.FromArgb(150, 160, 170);

        public static readonly Color GridHeader = Color.FromArgb(213, 221, 229);
        public static readonly Color GridLine = Color.FromArgb(185, 196, 206);
        public static readonly Color GridSelect = Color.FromArgb(203, 226, 245);
        public static readonly Color GridAlt = Color.FromArgb(247, 249, 251);

        public static readonly Color LogBg = Color.FromArgb(28, 32, 36);           // 日志区：黑底浅字
        public static readonly Color LogText = Color.FromArgb(212, 216, 222);
        public static readonly Color LogError = Color.FromArgb(255, 138, 128);

        // ---------- 字体 ----------
        public static readonly Font FontNormal = new Font("Microsoft YaHei UI", 9F);
        public static readonly Font FontSmall = new Font("Microsoft YaHei UI", 8.25F);
        public static readonly Font FontBold = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        public static readonly Font FontGroupTitle = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        public static readonly Font FontAppTitle = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
        public static readonly Font FontBigValue = new Font("Consolas", 20F, FontStyle.Bold);
        public static readonly Font FontMono = new Font("Consolas", 9F);

        /// <summary>
        /// 按“主 / 次 / 危险”给标准按钮上色。设计器里放的就是普通 Button，
        /// 这里只在构造时统一刷一遍样式，布局和文字仍然全在设计器里。
        /// </summary>
        public static void StyleButton(Button b, bool primary)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.UseVisualStyleBackColor = false;
            b.Font = FontNormal;
            b.Cursor = Cursors.Hand;

            if (primary)
            {
                b.BackColor = Primary;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = PrimaryPress;
                b.FlatAppearance.MouseOverBackColor = PrimaryHover;
                b.FlatAppearance.MouseDownBackColor = PrimaryPress;
            }
            else
            {
                b.BackColor = BtnFace;
                b.ForeColor = TextMain;
                b.FlatAppearance.BorderColor = BtnBorder;
                b.FlatAppearance.MouseOverBackColor = BtnFaceHover;
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 222, 230);
            }
        }

        /// <summary>顶部导航按钮：选中 = 蓝底白字，未选中 = 透明深底灰字</summary>
        public static void StyleNavButton(Button b, bool selected)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.UseVisualStyleBackColor = false;
            b.Font = FontBold;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.MouseOverBackColor = selected ? NavActive : NavHover;
            b.FlatAppearance.MouseDownBackColor = NavActive;
            b.BackColor = selected ? NavActive : NavBg;
            b.ForeColor = selected ? Color.White : NavText;
        }
    }

    /// <summary>
    /// 表格：工业风（密行高、实线格、灰表头、白/浅灰隔行）。
    /// 直接在设计器里拖这个类型即可，样式不用逐个调。
    /// </summary>
    public class DataGrid : DataGridView
    {
        public DataGrid()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            Dock = DockStyle.Fill;
            AutoGenerateColumns = false;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            AllowUserToOrderColumns = false;
            RowHeadersVisible = false;
            MultiSelect = false;
            BorderStyle = BorderStyle.FixedSingle;
            CellBorderStyle = DataGridViewCellBorderStyle.Single;
            GridColor = Theme.GridLine;
            BackgroundColor = Color.White;
            SelectionMode = DataGridViewSelectionMode.CellSelect;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            EditMode = DataGridViewEditMode.EditOnEnter;
            EnableHeadersVisualStyles = false;
            ColumnHeadersHeight = 26;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            RowTemplate.Height = 24;
            Font = Theme.FontNormal;
            AllowUserToResizeColumns = false;

            ColumnHeadersDefaultCellStyle.BackColor = Theme.GridHeader;
            ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMain;
            ColumnHeadersDefaultCellStyle.Font = Theme.FontBold;
            ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.GridHeader;
            ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMain;
            ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            DefaultCellStyle.BackColor = Color.White;
            DefaultCellStyle.ForeColor = Theme.TextMain;
            DefaultCellStyle.SelectionBackColor = Theme.GridSelect;
            DefaultCellStyle.SelectionForeColor = Theme.TextMain;
            DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
            AlternatingRowsDefaultCellStyle.BackColor = Theme.GridAlt;

            DataError += (s, e) => { e.ThrowException = false; };
        }
    }

    /// <summary>状态灯：小方块 LED + 文字，放在深色顶栏上</summary>
    public class Pill : Control
    {
        private Color _dot = Theme.Idle;

        public Color DotColor
        {
            get { return _dot; }
            set { _dot = value; Invalidate(); }
        }

        public Pill()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Theme.FontBold;
            ForeColor = Color.White;
            Height = 24;
            Width = 110;
            Text = "未连接";
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            int w = TextRenderer.MeasureText(Text, Font).Width + 26;
            if (Width != w) Width = w;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Color back = Parent != null ? Parent.BackColor : Theme.NavBg;
            using (var b = new SolidBrush(back)) g.FillRectangle(b, ClientRectangle);

            int cy = Height / 2;
            using (var b = new SolidBrush(_dot)) g.FillRectangle(b, 2, cy - 4, 8, 8);

            TextRenderer.DrawText(g, Text, Font, new Rectangle(16, 0, Width - 18, Height), ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
