using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;

namespace PlcZebraTool
{
    /// <summary>
    /// 把一段 ZPL 画成预览图，用来在软件里看标签长什么样（不占用打印机、不浪费标签）。
    ///
    /// 还原程度：
    ///   · 文字的位置、字号、方向、内容 —— 准；
    ///   · 条码和图形的位置、尺寸 —— 准；
    ///   · 条码内部图案、内嵌点阵图（^GFA）、打印机里的外部图（^XG）—— 由打印机生成，
    ///     这里用占位图形表示（DataMatrix 会画出定位边，看起来更接近实物）。
    ///
    /// 支持的指令：^XA ^XZ ^DF ^CI ^FO ^FT ^A0 ^FD ^FN ^FS ^FH ^BY
    ///             ^BXN ^BCN ^B3N ^QRN ^GFA ^XG ^GB ^PW ^LL
    /// 其余指令忽略，不影响版式判断。
    /// </summary>
    public static class ZplRender
    {
        private enum Kind { Text, Barcode, Image, Box }

        private class El
        {
            public Kind Kind;
            public float X, Y, W, H;
            public string Text = "";
            public float FontH, FontW;
            public int Rot;
            public string Type = "";
            public int Module;
            public int Lines;       // ^GB 线宽
            public bool Typeset;    // ^FT 定位：y 是基线（底边），不是左上角
        }

        private const string PreviewFont = "Consolas";

        /// <summary>
        /// 渲染成图片。fields：^FN 编号 → 要填的值（没给就用空串）。
        /// labelDots：返回标签内容的原始尺寸（dots），203dpi 下 ≈ 像素。
        /// </summary>
        public static Bitmap Render(string zpl, IDictionary<int, string> fields, out SizeF labelDots)
        {
            return Render(zpl, fields, 203, false, out labelDots);
        }

        /// <summary>
        /// 同 Render，但可以指定打印机 dpi，并在画面外画一圈毫米标尺 —— 这样不用打出来也知道标签多大。
        /// </summary>
        public static Bitmap Render(string zpl, IDictionary<int, string> fields, int dpi, bool withRuler, out SizeF labelDots)
        {
            if (dpi <= 0) dpi = 203;

            var els = Parse(zpl, fields);

            // 先在临时画布上量字宽，再算包围盒
            using (var probe = new Bitmap(1, 1))
            using (var pg = Graphics.FromImage(probe))
            {
                pg.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                foreach (var e in els) Measure(pg, e);
            }

            // ^FT 的 y 是基线：量出高度后整体上移
            foreach (var e in els)
            {
                if (e.Typeset && e.Kind != Kind.Box)
                {
                    bool vert = e.Kind == Kind.Text && (e.Rot == 90 || e.Rot == 270);
                    e.Y -= vert ? e.H : (e.Kind == Kind.Text && e.FontH > 0 ? e.FontH : e.H);
                }
            }

            float minX = 0, minY = 0, maxX = 0, maxY = 0;
            foreach (var e in els)
            {
                float l, t, r, b;
                Bounds(e, out l, out t, out r, out b);
                if (l < minX) minX = l;
                if (t < minY) minY = t;
                if (r > maxX) maxX = r;
                if (b > maxY) maxY = b;
            }

            // 模板里如果写了 ^PW / ^LL，那才是标签纸的宽高，比内容包围盒准
            float paperW = ScanNumber(zpl, "^PW");
            float paperH = ScanNumber(zpl, "^LL");
            if (paperW > 0) maxX = Math.Max(maxX, paperW);
            if (paperH > 0) maxY = Math.Max(maxY, paperH);

            // 画标尺时左边/上边留出尺子的位置，内容还在原来的地方
            float offX = withRuler ? 40f : 12f;
            float offY = withRuler ? 28f : 12f;
            float padR = 12f;

            SizeF dots = new SizeF(maxX - minX, maxY - minY);
            labelDots = dots;

            int w = (int)Math.Ceiling(dots.Width + offX + padR);
            int h = (int)Math.Ceiling(dots.Height + offY + padR);
            if (w < 120) w = 120;
            if (h < 90) h = 90;

            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.None;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.TranslateTransform(offX - minX, offY - minY);

                foreach (var e in els) Draw(g, e);

                if (withRuler)
                {
                    var st = g.Save();
                    g.ResetTransform();
                    g.SmoothingMode = SmoothingMode.None;
                    DrawRuler(g, offX, offY, dots.Width, dots.Height, dpi);
                    g.Restore(st);
                }
            }
            return bmp;
        }

        /// <summary>
        /// 预览统一入口：主界面大字条码区和标签模板的“预览”窗口都走这里，
        /// 保证两处取同一份 ZPL、同一套字段示例值、同一种渲染参数，不会再出现两边不一样。
        /// </summary>
        public static Bitmap RenderPreview(LabelTemplate tpl, string fallbackTemplate,
            IDictionary<string, string> sampleSegments,
            DateTime now, int dpi, bool withRuler, out SizeF labelDots)
        {
            labelDots = SizeF.Empty;

            string zpl = ResolvePreviewZpl(tpl, fallbackTemplate, now);
            if (string.IsNullOrWhiteSpace(zpl)) return null;

            var fields = LabelValues.Build(tpl, sampleSegments, now);
            return Render(zpl, fields, dpi, withRuler, out labelDots);
        }

        /// <summary>
        /// 同上，但条码字段示例值由这里统一生成：上次真实读到的优先，缺的用模拟值补齐。
        /// 主界面和标签模板预览都调这个重载，示例值的口径不会分叉。
        /// </summary>
        public static Bitmap RenderPreview(LabelTemplate tpl, string fallbackTemplate,
            IEnumerable<DataField> segmentDefs,
            IDictionary<string, string> lastSegments, StationConfig station,
            DateTime now, int dpi, bool withRuler, out SizeF labelDots)
        {
            var samples = LabelValues.SampleSegments(segmentDefs, lastSegments, station);
            return RenderPreview(tpl, fallbackTemplate, samples, now, dpi, withRuler, out labelDots);
        }

        /// <summary>
        /// 预览用 ZPL：取模板里的内容，内联模式没写时回退旧的 ZplTemplate，
        /// 再把 {datetime} / {date} / {time} / {copies} 占位符替换成示例值。
        /// </summary>
        public static string ResolvePreviewZpl(LabelTemplate tpl, string fallbackTemplate, DateTime now)
        {
            string zpl = tpl != null ? tpl.Zpl : null;

            if (string.IsNullOrWhiteSpace(zpl) && tpl != null && tpl.Mode == LabelMode.Inline)
                zpl = fallbackTemplate;

            if (string.IsNullOrWhiteSpace(zpl)) zpl = fallbackTemplate;
            if (string.IsNullOrWhiteSpace(zpl)) return null;

            return zpl
                .Replace("{datetime}", AppTime.Format(now, "yyyy-MM-dd HH:mm:ss"))
                .Replace("{date}", AppTime.Format(now, "yyyyMMdd"))
                .Replace("{time}", AppTime.Format(now, "HH:mm:ss"))
                .Replace("{copies}", "1");
        }

        // ==================================================================
        //  解析
        // ==================================================================

        private static List<El> Parse(string zpl, IDictionary<int, string> fields)
        {
            var list = new List<El>();
            if (string.IsNullOrEmpty(zpl)) return list;

            // 文件里混进过 NUL 字节；先把转义对保护起来，再按 ^ 切段
            string s = zpl.Replace("\0", "").Replace("\r", "").Replace("\n", "");
            s = s.Replace("^^", "\u0001").Replace("~~", "\u0002");

            float x = 0, y = 0, fontH = 20, fontW = 20;
            int rot = 0;
            float pw = 0, ll = 0;
            string barcode = null;
            int module = 2;
            bool typeset = false;        // 当前是 ^FT（基线）还是 ^FO（左上角）
            int fieldNo = 0;
            bool pendingField = false;   // ^FN 之后还没等到 ^FD，^FS 时用字段值补上

            string[] tokens = s.Split('^');
            for (int k = 0; k < tokens.Length; k++)
            {
                string t = tokens[k];
                if (t.Length < 2) continue;

                string cmd = t.Substring(0, 2).ToUpperInvariant();
                string rest = t.Substring(2);

                switch (cmd)
                {
                    case "FO":
                    case "FT":
                        {
                            typeset = cmd == "FT";
                            var p = rest.Split(',');
                            if (p.Length >= 2)
                            {
                                float.TryParse(p[0], out x);
                                float.TryParse(p[1], out y);
                            }
                        }
                        break;

                    case "A0":
                    case "A1":
                    case "A2":
                    case "A3":
                    case "A4":
                    case "A5":
                    case "A6":
                    case "A7":
                    case "A8":
                    case "A9":
                    case "AA":
                    case "AB":
                    case "AD":
                    case "AF":
                    case "AG":
                    case "AH":
                        {
                            // ^A0N,40,40 / ^A0B,15,15 / ^A0,35,35 —— 方向就是第一个参数的头一个字母
                            var p = rest.Split(',');
                            string head = p[0].Trim();
                            char dir = 'N';
                            if (head.Length > 0)
                            {
                                char hc = char.ToUpperInvariant(head[0]);
                                if (hc == 'N' || hc == 'R' || hc == 'I' || hc == 'B') dir = hc;
                            }
                            rot = dir == 'B' ? 270 : (dir == 'R' ? 90 : (dir == 'I' ? 180 : 0));

                            float v;
                            if (p.Length > 1 && float.TryParse(p[1], out v) && v > 0) fontH = v;
                            fontW = fontH;
                            if (p.Length > 2 && float.TryParse(p[2], out v) && v > 0) fontW = v;
                        }
                        break;

                    case "FN":
                        {
                            int n;
                            if (int.TryParse(rest.Trim(), out n))
                            {
                                fieldNo = n;
                                pendingField = true;
                            }
                        }
                        break;

                    case "FD":
                        {
                            string text = t.Substring(2).Replace("\u0001", "^").Replace("\u0002", "~");
                            text = UnHex(text);

                            if (fieldNo > 0 && fields != null)
                            {
                                string v;
                                if (fields.TryGetValue(fieldNo, out v)) text = v;
                                else text = "";
                            }

                            AddBlock(list, x, y, text, barcode, module, fontH, fontW, rot, typeset);
                            barcode = null;
                            pendingField = false;
                        }
                        break;

                    case "BX":      // DataMatrix
                        {
                            var p = rest.Split(',');
                            int m;
                            module = 6;
                            if (p.Length > 1 && int.TryParse(p[1], out m) && m > 0) module = m;
                            barcode = "DataMatrix";
                        }
                        break;

                    case "BC":      // Code128
                        {
                            var p = rest.Split(',');
                            int hh;
                            if (p.Length > 1 && int.TryParse(p[1], out hh) && hh > 0) fontH = hh;
                            barcode = "Code128";
                        }
                        break;

                    case "B3":      // Code39
                        {
                            var p = rest.Split(',');
                            int hh;
                            if (p.Length > 1 && int.TryParse(p[1], out hh) && hh > 0) fontH = hh;
                            barcode = "Code39";
                        }
                        break;

                    case "QR":
                        barcode = "QRCode";
                        break;

                    case "BY":
                        {
                            int m;
                            if (int.TryParse(rest.Trim(), out m) && m > 0) module = m;
                        }
                        break;

                    case "GF":      // ^GFA,total,a,bytesPerRow,,data
                        {
                            string body = rest.StartsWith("A", StringComparison.OrdinalIgnoreCase) ? rest.Substring(1) : rest;
                            var p = body.Split(',');
                            float total, a, c;
                            float.TryParse(p.Length > 1 ? p[1] : "0", out total);
                            float.TryParse(p.Length > 2 ? p[2] : "0", out a);
                            float.TryParse(p.Length > 3 ? p[3] : "0", out c);

                            float iw = c > 0 ? c * 8 : 80;
                            float ih = (c > 0 && a > 0) ? a / c : 80;
                            list.Add(new El { Kind = Kind.Image, X = x, Y = y, W = iw, H = ih, Text = "IMAGE" });
                        }
                        break;

                    case "XG":      // 引用打印机里的图形文件，尺寸未知，给个方框
                        {
                            var p = rest.Split(',');
                            float ww = 100, hh = 100;
                            if (p.Length > 2) { float.TryParse(p[1], out ww); float.TryParse(p[2], out hh); }
                            // ^XG 后面两个参数是放大倍数，图形本身大小未知，按 120 dots 基准放大
                            if (ww > 0 && ww <= 8 && hh > 0 && hh <= 8) { ww *= 100; hh *= 100; }
                            list.Add(new El
                            {
                                Kind = Kind.Image, X = x, Y = y,
                                W = ww > 0 ? ww : 100, H = hh > 0 ? hh : 100,
                                Text = p.Length > 0 ? p[0].Trim('"') : "GRAPHIC"
                            });
                        }
                        break;

                    case "GB":      // ^GB 框
                        {
                            var p = rest.Split(',');
                            float ww, hh, th;
                            float.TryParse(p.Length > 0 ? p[0] : "0", out ww);
                            float.TryParse(p.Length > 1 ? p[1] : "0", out hh);
                            float.TryParse(p.Length > 2 ? p[2] : "0", out th);
                            list.Add(new El { Kind = Kind.Box, X = x, Y = y, W = ww, H = hh, Lines = (int)(th > 0 ? th : 1) });
                        }
                        break;

                    case "FS":
                        // 打印机里存的格式只写 ^FN 不写 ^FD，这里按当前字体/条码类型补一个占位块
                        if (pendingField && fieldNo > 0)
                        {
                            string v = "";
                            if (fields != null) fields.TryGetValue(fieldNo, out v);
                            AddBlock(list, x, y, v ?? "", barcode, module, fontH, fontW, rot, typeset);
                            barcode = null;
                        }
                        pendingField = false;
                        fieldNo = 0;
                        break;

                    case "PW":
                        float.TryParse(rest, out pw);
                        break;

                    case "LL":
                        float.TryParse(rest, out ll);
                        break;
                }
            }

            return list;
        }

        /// <summary>按当前字体/条码类型放一个块：barcode 非空就是条码，否则是文字</summary>
        private static void AddBlock(List<El> list, float x, float y, string text,
            string barcode, int module, float fontH, float fontW, int rot, bool typeset)
        {
            if (barcode != null)
            {
                list.Add(new El
                {
                    Kind = Kind.Barcode,
                    X = x, Y = y, Type = barcode, Module = module,
                    Text = text ?? "", FontH = fontH, FontW = fontW, Typeset = typeset
                });
            }
            else
            {
                list.Add(new El
                {
                    Kind = Kind.Text,
                    X = x, Y = y, Text = text ?? "",
                    FontH = fontH, FontW = fontW, Rot = rot, Typeset = typeset
                });
            }
        }

        /// <summary>^FH 允许用 \xx 表示字符，这里还原</summary>
        private static string UnHex(string s)
        {
            if (s.IndexOf('\\') < 0) return s;
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 2 < s.Length)
                {
                    int code;
                    if (int.TryParse(s.Substring(i + 1, 2), System.Globalization.NumberStyles.HexNumber, null, out code))
                    {
                        sb.Append((char)code);
                        i += 2;
                        continue;
                    }
                }
                sb.Append(s[i]);
            }
            return sb.ToString();
        }

        // ==================================================================
        //  度量 / 绘制
        // ==================================================================

        private static Font MakeFont(float h)
        {
            float size = h * 1.05f;
            if (size < 6f) size = 6f;
            if (size > 400f) size = 400f;
            return new Font(PreviewFont, size, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        private static void Measure(Graphics g, El e)
        {
            if (e.Kind == Kind.Text)
            {
                // ZPL 的字符宽度由 ^A0 第二个参数给定，字距按 0.6 倍折算，比实测字体更贴近打印效果
                float step = e.FontW > 0 ? e.FontW * 0.6f : 0f;
                if (step >= 1f)
                {
                    e.W = Math.Max(1, (e.Text ?? "").Length) * step;
                    e.H = e.FontH > 0 ? e.FontH : 20f;
                    return;
                }

                using (var f = MakeFont(e.FontH))
                using (var fmt = new StringFormat(StringFormatFlags.NoClip | StringFormatFlags.NoWrap))
                {
                    var sz = g.MeasureString(e.Text.Length == 0 ? " " : e.Text, f, PointF.Empty, fmt);
                    e.W = sz.Width;
                    e.H = sz.Height;
                }
                return;
            }

            if (e.Kind == Kind.Barcode)
            {
                if (e.Type == "DataMatrix")
                {
                    int n = DmSize(e.Text, e.Module);
                    e.W = n;
                    e.H = n;
                }
                else if (e.Type == "QRCode")
                {
                    float side = 21 * Math.Max(2, e.Module) * 0.6f;
                    e.W = side;
                    e.H = side;
                }
                else
                {
                    int len = Math.Max(1, (e.Text ?? "").Length);
                    e.W = (len + 2) * 11f * 2f * 0.5f;
                    if (e.H <= 0) e.H = e.FontH > 0 ? e.FontH : 60;
                    e.W = (len + 3) * Math.Max(2, e.Module) * 2f;
                }
            }
        }

        /// <summary>从 ZPL 里取形如 ^PW812 的数字，取不到返回 0</summary>
        private static float ScanNumber(string zpl, string tag)
        {
            if (string.IsNullOrEmpty(zpl)) return 0;

            int i = zpl.IndexOf(tag, StringComparison.OrdinalIgnoreCase);
            if (i < 0) return 0;

            int j = i + tag.Length;
            int start = j;
            while (j < zpl.Length && (char.IsDigit(zpl[j]) || zpl[j] == '.')) j++;
            if (j == start) return 0;

            float v;
            return float.TryParse(zpl.Substring(start, j - start), out v) ? v : 0;
        }

        /// <summary>DataMatrix 边长（dots）：按内容长度估矩阵阶数，再乘模块尺寸</summary>
        private static int DmSize(string text, int module)
        {
            int len = text == null ? 0 : text.Length;
            int n;
            if (len <= 3) n = 10;
            else if (len <= 5) n = 12;
            else if (len <= 8) n = 14;
            else if (len <= 12) n = 16;
            else if (len <= 18) n = 18;
            else if (len <= 25) n = 20;
            else if (len <= 32) n = 22;
            else if (len <= 42) n = 24;
            else if (len <= 60) n = 26;
            else n = 32;

            return n * Math.Max(3, module);
        }

        /// <summary>元素占据的矩形（旋转 270° 的文字往锚点上方长）</summary>
        private static void Bounds(El e, out float left, out float top, out float right, out float bottom)
        {
            left = e.X;
            top = e.Y;

            switch (e.Kind)
            {
                case Kind.Text:
                    if (e.Rot == 90 || e.Rot == 270) { right = e.X + e.H; bottom = e.Y + e.W; }
                    else { right = e.X + e.W; bottom = e.Y + e.H; }
                    break;
                case Kind.Barcode:
                case Kind.Image:
                case Kind.Box:
                    right = e.X + e.W;
                    bottom = e.Y + e.H;
                    break;
                default:
                    right = e.X;
                    bottom = e.Y;
                    break;
            }
        }

        private static void Draw(Graphics g, El e)
        {
            switch (e.Kind)
            {
                case Kind.Text: DrawText(g, e); break;
                case Kind.Barcode: DrawBarcode(g, e); break;
                case Kind.Image: DrawImage(g, e); break;
                case Kind.Box:
                    using (var p = new Pen(Color.Black, Math.Max(1, e.Lines)))
                        g.DrawRectangle(p, e.X, e.Y, Math.Max(1, e.W), Math.Max(1, e.H));
                    break;
            }
        }

        private static void DrawText(Graphics g, El e)
        {
            if (string.IsNullOrEmpty(e.Text)) return;

            using (var f = MakeFont(e.FontH))
            using (var brush = new SolidBrush(Color.Black))
            using (var fmt = new StringFormat(StringFormatFlags.NoClip | StringFormatFlags.NoWrap))
            {
                var state = g.Save();
                try
                {
                    if (e.Rot == 90 || e.Rot == 270)
                    {
                        // ^A0R / ^A0B：竖排。^FO 是字段左上角，所以文字从锚点向下排
                        g.TranslateTransform(e.X + e.H, e.Y);
                        g.RotateTransform(90);
                    }
                    else if (e.Rot == 180)
                    {
                        g.TranslateTransform(e.X + e.W, e.Y + e.H);
                        g.RotateTransform(180);
                    }
                    else
                    {
                        g.TranslateTransform(e.X, e.Y);
                    }

                    // 整串画一次，再水平缩放到 ZPL 指定的字符宽度，保证和打印出来的字距一致
                    using (var typo = new StringFormat(StringFormat.GenericTypographic))
                    {
                        typo.FormatFlags |= StringFormatFlags.NoClip | StringFormatFlags.NoWrap;
                        var sz = g.MeasureString(e.Text, f, PointF.Empty, typo);
                        float sx = (sz.Width > 0 && e.W > 0) ? e.W / sz.Width : 1f;
                        if (sx <= 0.02f) sx = 0.02f;
                        if (sx > 20f) sx = 20f;
                        g.ScaleTransform(sx, 1f);
                        g.DrawString(e.Text, f, brush, 0, 0, typo);
                    }
                }
                finally { g.Restore(state); }
            }
        }

        private static void DrawBarcode(Graphics g, El e)
        {
            float x = e.X, y = e.Y, w = e.W, h = e.H;

            if (e.Type == "DataMatrix")
            {
                int module = Math.Max(3, e.Module);
                int n = (int)Math.Round(w / module);
                if (n < 8) n = 10;
                if (n > 48) n = 48;

                using (var p = new Pen(Color.Black, 1))
                using (var b = new SolidBrush(Color.Black))
                {
                    // 外框 + L 形定位边（DataMatrix 的左列和底行）
                    g.DrawRectangle(p, x, y, n * module, n * module);

                    int seed = (e.Text ?? "").GetHashCode();
                    var rnd = new Random(seed);
                    for (int r = 0; r < n; r++)
                    {
                        for (int c = 0; c < n; c++)
                        {
                            bool edge = (c == 0) || (r == n - 1);
                            bool solid;
                            if (edge) solid = ((r + c) % 2 == 0);
                            else if (r == 0 || c == n - 1) solid = false;
                            else solid = rnd.Next(100) < 48;

                            if (solid) g.FillRectangle(b, x + c * module, y + r * module, module, module);
                        }
                    }
                }
                return;
            }

            if (e.Type == "QRCode")
            {
                using (var p = new Pen(Color.Black, 1))
                    g.DrawRectangle(p, x, y, w, h);
                using (var b = new SolidBrush(Color.Black))
                {
                    g.FillRectangle(b, x, y, w / 4, w / 4);
                    g.FillRectangle(b, x + w * 3 / 4, y, w / 4, w / 4);
                    g.FillRectangle(b, x, y + h * 3 / 4, w / 4, h / 4);
                }
                return;
            }

            // 一维码：按内容生成粗细不一的竖条，宽度和高度是真的
            using (var b = new SolidBrush(Color.Black))
            {
                int seed = (e.Text ?? "").GetHashCode() + 7;
                var rnd = new Random(seed);
                float cx = x + 4;
                float limit = x + w - 4;
                bool bar = true;
                while (cx < limit)
                {
                    float bwd = 1 + rnd.Next(3);
                    if (cx + bwd > limit) bwd = limit - cx;
                    if (bwd > 0 && bar) g.FillRectangle(b, cx, y, bwd, h);
                    cx += bwd;
                    bar = !bar;
                }
            }
            using (var p = new Pen(Color.DimGray, 1)) { }
        }

        /// <summary>
        /// 在标签内容外围画毫米标尺（上边和左边）＋一圈虚线，标出内容实际占据的宽高。
        /// 203dpi 下 1mm ≈ 8 dots，30mm 的标签在图上看着就明显比 60mm 的窄。
        /// </summary>
        private static void DrawRuler(Graphics g, float x0, float y0, float wDots, float hDots, int dpi)
        {
            const float MmPerInch = 25.4f;
            float dotPerMm = dpi / MmPerInch;

            using (var minor = new Pen(Color.FromArgb(178, 184, 192), 1))
            using (var major = new Pen(Color.FromArgb(96, 104, 116), 1))
            using (var font = new Font("Arial", 7f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var brush = new SolidBrush(Color.FromArgb(96, 104, 116)))
            using (var dash = new Pen(Color.FromArgb(150, 156, 166), 1))
            {
                dash.DashStyle = DashStyle.Dash;

                // 内容区域轮廓：这就是标签实际占的地方
                g.DrawRectangle(dash, x0, y0, wDots, hDots);

                // 上边横尺
                for (int mm = 0; mm * dotPerMm <= wDots + 0.5f; mm++)
                {
                    float x = x0 + mm * dotPerMm;
                    bool big = mm % 10 == 0;
                    bool mid = mm % 5 == 0;
                    float len = big ? 9f : (mid ? 6f : 3f);

                    g.DrawLine(big || mid ? major : minor, x, y0 - len, x, y0);
                    if (big && mm > 0)
                    {
                        string t = mm.ToString();
                        var sz = g.MeasureString(t, font);
                        g.DrawString(t, font, brush, x - sz.Width / 2f, y0 - len - sz.Height);
                    }
                }

                // 左边竖尺（数字转 90° 竖着写，省地方）
                for (int mm = 0; mm * dotPerMm <= hDots + 0.5f; mm++)
                {
                    float y = y0 + mm * dotPerMm;
                    bool big = mm % 10 == 0;
                    bool mid = mm % 5 == 0;
                    float len = big ? 9f : (mid ? 6f : 3f);

                    g.DrawLine(big || mid ? major : minor, x0 - len, y, x0, y);
                    if (big && mm > 0)
                    {
                        string t = mm.ToString();
                        var sz = g.MeasureString(t, font);
                        var st = g.Save();
                        g.TranslateTransform(x0 - len - sz.Height, y + sz.Width / 2f);
                        g.RotateTransform(-90f);
                        g.DrawString(t, font, brush, 0, 0);
                        g.Restore(st);
                    }
                }

                // 左上角 "mm"
                g.DrawString("mm", font, brush, 6, 2);
            }
        }

        private static void DrawImage(Graphics g, El e)
        {
            var rect = new RectangleF(e.X, e.Y, Math.Max(1, e.W), Math.Max(1, e.H));

            using (var b = new SolidBrush(Color.FromArgb(28, 0, 0, 0)))
                g.FillRectangle(b, rect);

            using (var p = new Pen(Color.FromArgb(150, 150, 150), 1))
            {
                p.DashStyle = DashStyle.Dash;
                g.DrawRectangle(p, rect.X, rect.Y, rect.Width, rect.Height);
            }

            // 对角斜线，表示"这里是一张图，图案由打印机生成"
            using (var p = new Pen(Color.FromArgb(206, 206, 206), 1))
            {
                var saved = g.Clip;
                g.SetClip(rect);
                for (float d = rect.Top - rect.Width; d < rect.Bottom; d += 12f)
                    g.DrawLine(p, rect.Left - rect.Width, d, rect.Right, d + rect.Width);
                g.Clip = saved;
            }

            using (var f = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(Color.FromArgb(120, 120, 120)))
            using (var fmt = new StringFormat())
            {
                fmt.Alignment = StringAlignment.Center;
                fmt.LineAlignment = StringAlignment.Center;
                string label = e.Text == "IMAGE" ? "IMAGE" : "IMG: " + e.Text;
                if (rect.Width > 40 && rect.Height > 14)
                    g.DrawString(label, f, b, rect, fmt);
            }
        }
    }
}
