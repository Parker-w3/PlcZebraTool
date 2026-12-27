using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PlcZebraTool
{
    /// <summary>
    /// 标签预览：把当前模板的 ZPL 画成图片，开单前先看一眼版面对不对，不用浪费标签。
    /// 界面在 Ui\ZplPreviewForm.Designer.cs。
    /// </summary>
    public partial class ZplPreviewForm : Form
    {
        private readonly MainForm _owner;
        private readonly AppConfig _config;
        private readonly LabelTemplate _tpl;

        private Bitmap _bmp;
        private SizeF _dots;
        private string _zpl;
        private bool _loading;

        public ZplPreviewForm(MainForm owner, LabelTemplate tpl)
        {
            _owner = owner;
            _config = owner.Config;
            _tpl = tpl;

            InitializeComponent();

            ApplyLanguage();
            InitZoom();
            InitDpi();

            _cboZoom.SelectedIndexChanged += (s, e) => ApplyZoom();
            _panel.Resize += (s, e) => CenterCanvas();
            _cboDpi.SelectedIndexChanged += (s, e) =>
            {
                if (_loading) return;

                // 换了分辨率，毫米尺寸和标尺都要跟着重算
                _config.Printer.Dpi = CurrentDpi();
                RenderLabel();
                ApplyZoom();
            };
            _btnPrint.Click += (s, e) => PrintPreview();
            _btnClose.Click += (s, e) => Close();

            RenderLabel();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyZoom();
        }

        // ======================================================================
        //  渲染
        // ======================================================================

        private void RenderLabel()
        {
            var now = AppTime.Now;
            _zpl = ZplRender.ResolvePreviewZpl(_tpl, _config.Barcode.ZplTemplate, now);
            if (string.IsNullOrWhiteSpace(_zpl))
            {
                _lblTpl.Text = Lang.F("preview.lblTpl", _tpl != null ? _tpl.Name : "-");
                _lblSize.Text = Lang.T("preview.noZpl");
                _pic.Image = null;
                return;
            }

            try
            {
                int dpi = CurrentDpi();
                IDictionary<string, string> last = null;
                try { if (_owner.Worker != null) last = _owner.Worker.LastSegments; } catch { }

                // 和主界面大字标签区共用同一个渲染入口，保证两处预览完全一致
                _bmp = ZplRender.RenderPreview(_tpl, _config.Barcode.ZplTemplate,
                    _config.Barcode.Segments, last, _config.Current, now, dpi, true, out _dots);
                _pic.Image = _bmp;

                string name = _tpl != null ? _tpl.Name : "-";
                _lblTpl.Text = Lang.F("preview.lblTpl", name);
                _lblSize.Text = Lang.F("preview.lblSize",
                    Mm(_dots.Width, dpi).ToString("0.0"),
                    Mm(_dots.Height, dpi).ToString("0.0"),
                    (int)Math.Round(_dots.Width),
                    (int)Math.Round(_dots.Height));
            }
            catch (Exception ex)
            {
                _owner.WriteLog(Lang.F("preview.renderFail", ex.Message), true);
                _lblSize.Text = Lang.F("preview.renderFail", ex.Message);
            }
        }

        /// <summary>当前选的打印机分辨率</summary>
        private int CurrentDpi()
        {
            if (_cboDpi == null || _cboDpi.SelectedItem == null) return _config.Printer.Dpi > 0 ? _config.Printer.Dpi : 203;

            int dpi;
            if (int.TryParse(_cboDpi.SelectedItem.ToString(), out dpi) && dpi > 0) return dpi;
            return 203;
        }

        private static float Mm(float dots, int dpi)
        {
            return dpi <= 0 ? dots : dots / dpi * 25.4f;
        }

        // ======================================================================
        //  缩放 / 打印
        // ======================================================================

        private void InitDpi()
        {
            _loading = true;
            _cboDpi.Items.Clear();
            _cboDpi.Items.Add("203");
            _cboDpi.Items.Add("300");
            _cboDpi.Items.Add("600");

            int dpi = _config.Printer.Dpi > 0 ? _config.Printer.Dpi : 203;
            int idx = _cboDpi.Items.IndexOf(dpi.ToString());
            if (idx < 0)
            {
                _cboDpi.Items.Add(dpi.ToString());
                idx = _cboDpi.Items.Count - 1;
            }
            _cboDpi.SelectedIndex = idx;
            _loading = false;
        }

        private void InitZoom()
        {
            _loading = true;
            _cboZoom.Items.Clear();
            _cboZoom.Items.Add("50%");
            _cboZoom.Items.Add("75%");
            _cboZoom.Items.Add("100%");
            _cboZoom.Items.Add("150%");
            _cboZoom.Items.Add("200%");
            _cboZoom.Items.Add("400%");
            _cboZoom.Items.Add(Lang.T("preview.realSize"));
            _cboZoom.Items.Add(Lang.T("preview.fit"));
            _cboZoom.SelectedIndex = 2;
            _loading = false;
        }

        private void ApplyZoom()
        {
            if (_loading || _bmp == null) return;

            int w = _bmp.Width, h = _bmp.Height;
            float scale;
            int idx = _cboZoom.SelectedIndex;

            if (idx == _cboZoom.Items.Count - 2)
            {
                // 实际大小：屏幕上 1mm 就是 1mm（图片像素 = dots，所以要按屏幕 dpi 折算）
                float screenDpi = 96f;
                try
                {
                    using (var gg = CreateGraphics()) screenDpi = gg.DpiX;
                }
                catch { }

                scale = screenDpi / CurrentDpi();
                if (scale < 0.1f) scale = 0.1f;
                if (scale > 4f) scale = 4f;
            }
            else if (idx == _cboZoom.Items.Count - 1)
            {
                // 适应窗口
                int availW = _panel.ClientSize.Width - _panel.Padding.Horizontal - 4;
                int availH = _panel.ClientSize.Height - _panel.Padding.Vertical - 4;
                if (availW < 40) availW = 400;
                if (availH < 40) availH = 300;
                scale = Math.Min((float)availW / w, (float)availH / h);
                if (scale > 1f) scale = 1f;
                if (scale < 0.1f) scale = 0.1f;
            }
            else
            {
                scale = new float[] { 0.5f, 0.75f, 1f, 1.5f, 2f, 4f }[Math.Max(0, Math.Min(5, idx))];
            }

            _pic.Size = new Size(Math.Max(20, (int)(w * scale)), Math.Max(20, (int)(h * scale)));
            CenterCanvas();
        }

        /// <summary>标签画面在预览区里居中，看着像一张真的标签纸</summary>
        private void CenterCanvas()
        {
            if (_pic == null || _panel == null) return;

            int x = (_panel.ClientSize.Width - _pic.Width) / 2;
            int y = (_panel.ClientSize.Height - _pic.Height) / 2;
            if (x < _panel.Padding.Left) x = _panel.Padding.Left;
            if (y < _panel.Padding.Top) y = _panel.Padding.Top;
            _pic.Location = new Point(x, y);
        }

        private void PrintPreview()
        {
            if (_bmp == null) return;

            using (var doc = new PrintDocument())
            using (var dlg = new PrintDialog())
            {
                doc.DocumentName = _tpl != null ? _tpl.Name : "Label";

                // 纸型按标签尺寸设（0.01 英寸为单位），203dpi → dots / 203 * 100
                try
                {
                    int dpi = CurrentDpi();
                    float pw = _bmp.Width / (float)dpi * 100f;
                    float ph = _bmp.Height / (float)dpi * 100f;
                    if (pw > 10 && ph > 10)
                        doc.DefaultPageSettings.PaperSize = new PaperSize("Label", (int)pw, (int)ph);
                }
                catch { }

                doc.PrintPage += (s, e) =>
                {
                    var b = e.MarginBounds;
                    float ratio = Math.Min((float)b.Width / _bmp.Width, (float)b.Height / _bmp.Height);
                    int w = (int)(_bmp.Width * ratio);
                    int h = (int)(_bmp.Height * ratio);
                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    e.Graphics.DrawImage(_bmp,
                        b.X + (b.Width - w) / 2,
                        b.Y + (b.Height - h) / 2,
                        w, h);
                    e.HasMorePages = false;
                };

                dlg.Document = doc;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    doc.Print();
                    _owner.WriteLog(Lang.F("preview.printed", dlg.PrinterSettings.PrinterName), false);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, Lang.F("preview.printFail", ex.Message), Lang.T("msg.error"),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ======================================================================
        //  语言
        // ======================================================================

        private void ApplyLanguage()
        {
            Text = Lang.T("preview.title");
            _lblZoom.Text = Lang.T("preview.lblZoom");
            _btnPrint.Text = Lang.T("preview.btnPrint");
            _btnClose.Text = Lang.T("msg.close");
            _lblTip.Text = Lang.T("preview.tip");
            _lblTpl.Text = Lang.F("preview.lblTpl", _tpl != null ? _tpl.Name : "-");

            _lblDpi.Text = Lang.T("preview.dpi");

            Theme.StyleButton(_btnPrint, true);
            Theme.StyleButton(_btnClose, false);
        }
    }
}
