using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PlcZebraTool
{
    /// <summary>
    /// 标签模板管理：现场有 ETI01 ~ ETI88 等多套标签（打印机里用 ^DF 存好的格式），
    /// 也可能直接用软件里的一套 ZPL。这个窗口负责在两者之间切换，并且不改代码就能适配。
    ///
    /// 界面在 Ui\LabelTemplateForm.Designer.cs，这里只放逻辑。
    /// </summary>
    public partial class LabelTemplateForm : Form
    {
        private readonly MainForm _owner;
        private readonly AppConfig _config;

        private List<LabelTemplate> _templates;
        private BindingList<LabelField> _fields;
        private LabelTemplate _current;
        private bool _loading;      // 正在把模板内容灌进控件
        private bool _syncing;      // 正在刷新列表，别再回头改控件
        private string _savedAt = "";   // 最近一次写盘时间，显示在底部提示里

        public LabelTemplateForm(MainForm owner)
        {
            _owner = owner;
            _config = owner.Config;

            InitializeComponent();

            InitColumns();
            ApplyLanguage();    // 先把下拉项备好，再灌模板内容
            LoadTemplates();

            _lstTemplates.SelectedIndexChanged += (s, e) => SelectTemplate();
            _cboMode.SelectedIndexChanged += (s, e) => SyncModeControls();
            _txtName.TextChanged += (s, e) => OnNameChanged();
            _txtStored.TextChanged += (s, e) => { if (!_loading && _current != null) _current.StoredName = _txtStored.Text.Trim(); };
            _txtZpl.TextChanged += (s, e) => { if (!_loading && _current != null) _current.Zpl = AppConfig.NormalizeNewLines(_txtZpl.Text); };

            _btnImport.Click += (s, e) => ImportZpl();
            _btnNew.Click += (s, e) => NewTemplate(false);
            _btnCopy.Click += (s, e) => NewTemplate(true);
            _btnDelete.Click += (s, e) => DeleteTemplate();
            _btnSetActive.Click += (s, e) => SetActive();
            _btnAddField.Click += (s, e) => AddField();
            _btnExample.Click += (s, e) => ShowFieldMapExample();
            _btnFormat.Click += (s, e) => FormatZpl();
            _btnDelField.Click += (s, e) => DeleteField();
            _btnSend.Click += (s, e) => SendToPrinter();
            _btnTest.Click += (s, e) => TestPrint();
            _btnPreview.Click += (s, e) => PreviewLabel();
            _btnOk.Click += (s, e) => SaveAndClose();
        }

        // ======================================================================
        //  初始化 / 列表刷新
        // ======================================================================

        private void InitColumns()
        {
            _colFieldSource.DataSource = SourceItems();
            _colFieldSource.DisplayMember = "Display";
            _colFieldSource.ValueMember = "Value";
            _colFieldSegment.DataSource = SegmentItems();
            _colFieldSegment.DisplayMember = "Display";   // 下拉里显示“第几段 + 段名 + PLC 地址”
            _colFieldSegment.ValueMember = "Name";         // 模板里存的是段名
            _colFieldSegment.DropDownWidth = 340;
        }

        /// <summary>
        /// “条码段”下拉的选项：设置里已启用的条码数据段名。
        /// 模板里已经引用、但设置里改了名或停用的段名也列进去——不然下拉里没有这个值，表格会一直报错。
        /// </summary>
        /// <summary>“条码段”下拉的一行：存进模板的是段名（Name），给人看的是说明（Display）</summary>
        public sealed class SegmentOption
        {
            // 必须是属性：表格下拉列按属性找显示文本和取值
            public string Name { get; set; }
            public string Display { get; set; }
        }

        /// <summary>「内容」列的下拉项：显示中文/英文名称，存进模板的仍是 LabelSource 枚举值</summary>
        private DataTable SourceItems()
        {
            var t = new DataTable();
            t.Columns.Add("Value", typeof(LabelSource));
            t.Columns.Add("Display", typeof(string));
            t.Rows.Add(LabelSource.Segment, Lang.T("labelForm.srcSegment"));
            t.Rows.Add(LabelSource.DateTime, Lang.T("labelForm.srcDateTime"));
            t.Rows.Add(LabelSource.Date, Lang.T("labelForm.srcDate"));
            t.Rows.Add(LabelSource.Time, Lang.T("labelForm.srcTime"));
            t.Rows.Add(LabelSource.Fixed, Lang.T("labelForm.srcFixed"));
            return t;
        }

        /// <summary>
        /// “条码段”下拉的选项：设置里已启用的条码数据段，每行写明“第几段 + 段名 + PLC 地址”。
        /// 模板里已经引用、但设置里改了名或停用的段名也列进去——不然下拉里没有这个值，表格会一直报错。
        /// </summary>
        private List<SegmentOption> SegmentItems()
        {
            var items = new List<SegmentOption> { new SegmentOption { Name = "", Display = "" } };
            int no = 0;
            foreach (var seg in _config.Barcode.Segments)
            {
                if (seg == null || !seg.Enabled) continue;
                string n = (seg.Name ?? "").Trim();
                if (n.Length == 0 || items.Exists(x => x.Name == n)) continue;
                no++;
                items.Add(new SegmentOption { Name = n, Display = SegmentLabel(no, seg) });
            }

            foreach (var tpl in _config.Barcode.Templates)
            {
                if (tpl == null || tpl.Fields == null) continue;
                foreach (var f in tpl.Fields)
                {
                    if (f == null || f.Source != LabelSource.Segment) continue;
                    string n = (f.SegmentName ?? "").Trim();
                    if (n.Length > 0 && !items.Exists(x => x.Name == n))
                        items.Add(new SegmentOption { Name = n, Display = n + "  (" + Lang.T("labelForm.segMissing") + ")" });
                }
            }
            return items;
        }

        /// <summary>下拉里一行怎么写：① Model   DB31.DBB12 (String, 10)</summary>
        private static string SegmentLabel(int no, DataField seg)
        {
            return Ordinal(no) + " " + (seg.Name ?? "").Trim() + "    " + seg;
        }

        /// <summary>1 → ①，2 → ② … 20 → ⑳，再往后写“第N段”</summary>
        private static string Ordinal(int no)
        {
            return no >= 1 && no <= 20 ? ((char)(0x2460 + no - 1)).ToString() : "第" + no + "段";
        }

        // ======================================================================
        //  示例：把当前模板 + 当前设置生成一份具体对照
        // ======================================================================

        private void ShowFieldMapExample()
        {
            CommitGrid();
            using (var dlg = new FieldMapExampleForm(
                Lang.F("labelForm.exampleTitle", _current != null ? _current.Name : "-"),
                BuildFieldMapExample()))
            {
                dlg.ShowDialog(this);
            }
        }

        /// <summary>
        /// 生成“字段映射示例”的文字，分三段：
        ///   ① 条码数据字段：每个字段在 PLC 的哪个地址、示例值是什么；
        ///   ② 标签字段：每个 ^FN 取哪个字段 / 取什么，打印出来是什么内容，落在标签的哪个位置；
        ///   ③ 最终发给打印机的 ZPL。
        /// 示例值和预览用的是同一套（上次真实打印的值优先）。
        /// </summary>
        private string BuildFieldMapExample()
        {
            var sb = new StringBuilder();
            var samples = SampleSegments();
            string name = _current != null ? _current.Name : "-";
            bool inline = _current != null && _current.Mode == LabelMode.Inline;
            string zpl = _current != null ? (_current.Zpl ?? "") : "";
            var nl = Environment.NewLine;

            sb.Append(Lang.F("labelForm.exIntro", name)).Append(nl).Append(nl);

            // ① 条码数据字段
            sb.Append(Lang.T("labelForm.exStep1")).Append(nl);
            var order = new List<string>();        // 字段名 → 在设置里的顺序
            int no = 0;
            foreach (var seg in _config.Barcode.Segments)
            {
                if (seg == null || !seg.Enabled) continue;
                string n = (seg.Name ?? "").Trim();
                no++;
                order.Add(n);
                string v; samples.TryGetValue(n, out v);
                sb.Append("   ").Append(Ordinal(no)).Append(' ').Append(n).Append("    ").Append(seg)
                  .Append("      ").Append(Lang.T("labelForm.exSample")).Append(' ').Append(v ?? "").Append(nl);
            }
            if (no == 0) sb.Append("   ").Append(Lang.T("labelForm.exNoSegments")).Append(nl);
            sb.Append(nl);

            // ② 标签字段
            sb.Append(Lang.T(inline ? "labelForm.exStep2Inline" : "labelForm.exStep2Stored")).Append(nl);
            var mapped = new List<int>();
            if (_current != null && _current.Fields != null)
            {
                foreach (var f in _current.Fields)
                {
                    if (f == null || f.Number <= 0) continue;
                    mapped.Add(f.Number);
                    string from;
                    switch (f.Source)
                    {
                        case LabelSource.Segment:
                            {
                                string n = (f.SegmentName ?? "").Trim();
                                int idx = order.FindIndex(x => string.Equals(x, n, StringComparison.OrdinalIgnoreCase));
                                DataField seg = null;
                                foreach (var s in _config.Barcode.Segments)
                                    if (s != null && s.Enabled && string.Equals((s.Name ?? "").Trim(), n, StringComparison.OrdinalIgnoreCase)) { seg = s; break; }
                                from = idx >= 0 && seg != null
                                    ? Lang.F("labelForm.exFromSegment", n) + "  " + seg
                                    : Lang.F("labelForm.exSegNotFound", n);
                                break;
                            }
                        case LabelSource.DateTime:
                        case LabelSource.Date:
                        case LabelSource.Time: from = Lang.T("labelForm.exFromTime"); break;
                        default: from = Lang.T("labelForm.exFromFixed") + (string.IsNullOrEmpty(f.Text) ? "" : "“" + f.Text + "”"); break;
                    }

                    string value = LabelValues.Resolve(f, samples, AppTime.Now);
                    sb.Append("   ^FN").Append(f.Number).Append("   ").Append(from)
                      .Append("      ").Append(Lang.T("labelForm.exPrint")).Append(' ').Append(value);

                    if (inline)
                    {
                        var pos = FnPositions(zpl, f.Number);
                        sb.Append("      ").Append(Lang.T("labelForm.exPos")).Append(' ')
                          .Append(pos.Count == 0 ? Lang.T("labelForm.exPosNone") : "(" + string.Join(") (", pos) + ")");
                    }
                    sb.Append(nl);
                }
            }

            // 内联模板里用了、但映射表里没有的 ^FN：打出来是空的，提示补上
            if (inline && !string.IsNullOrEmpty(zpl))
            {
                var seen = new List<int>();
                foreach (Match m in Regex.Matches(zpl, @"\^FN(\d+)"))
                {
                    int n;
                    if (!int.TryParse(m.Groups[1].Value, out n) || mapped.Contains(n) || seen.Contains(n)) continue;
                    seen.Add(n);
                    sb.Append("   ^FN").Append(n).Append("   ").Append(Lang.F("labelForm.exUnmapped", n)).Append(nl);
                }
            }
            sb.Append(nl);

            // ③ 最终 ZPL
            sb.Append(Lang.T("labelForm.exStep3")).Append(nl);
            try
            {
                string final = ZebraPrinter.BuildTemplateZpl(_current, _config.Barcode.Copies, samples, AppTime.Now);
                sb.Append(Wrap(final, 110, "   "));
            }
            catch (Exception ex)
            {
                sb.Append("   ").Append(Lang.F("labelForm.exZplFail", ex.Message)).Append(nl);
            }
            return sb.ToString();
        }

        /// <summary>内联 ZPL 里，某个 ^FN 号前面最近的 ^FO / ^FT 坐标（可能出现多次）</summary>
        private static List<string> FnPositions(string zpl, int fn)
        {
            var list = new List<string>();
            var origins = new List<KeyValuePair<int, string>>();   // 字符位置 → "x,y"
            foreach (Match m in Regex.Matches(zpl, @"\^F[OT](-?\d+),(-?\d+)"))
                origins.Add(new KeyValuePair<int, string>(m.Index, m.Groups[1].Value + "," + m.Groups[2].Value));

            foreach (Match m in Regex.Matches(zpl, @"\^FN" + fn + "[^0-9]"))
            {
                string p = null;
                foreach (var o in origins)
                    if (o.Key < m.Index) p = o.Value;      // 取这个 ^FN 前面最近的一个 ^FO / ^FT
                if (p != null && !list.Contains(p)) list.Add(p);
            }
            return list;
        }

        /// <summary>长字符串每 maxChars 个字符折一行，续行加缩进</summary>
        private static string Wrap(string s, int maxChars, string indent)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\r", "").Replace("\n", "");
            var sb = new StringBuilder("   ");
            while (s.Length > maxChars)
            {
                sb.Append(s.Substring(0, maxChars)).Append(Environment.NewLine).Append(indent);
                s = s.Substring(maxChars);
            }
            sb.Append(s).Append(Environment.NewLine);
            return sb.ToString();
        }

        /// <summary>界面里当前有没有可用的条码段</summary>
        private bool HasSegments()
        {
            foreach (var seg in _config.Barcode.Segments)
                if (seg != null && seg.Enabled && !string.IsNullOrWhiteSpace(seg.Name)) return true;
            return false;
        }

        /// <summary>按顺序取第 index 个已启用的条码段（从 0 数），没有就返回 null</summary>
        private DataField SegmentAt(int index)
        {
            int i = 0;
            foreach (var seg in _config.Barcode.Segments)
            {
                if (seg == null || !seg.Enabled) continue;
                if (i == index) return seg;
                i++;
            }
            return null;
        }

        /// <summary>预览 / 测试打印用的条码段示例值：上次真实打印的值优先，没有就用模拟数据</summary>
        private Dictionary<string, string> SampleSegments()
        {
            IDictionary<string, string> last = null;
            try { if (_owner.Worker != null) last = _owner.Worker.LastSegments; }
            catch { }
            return LabelValues.SampleSegments(_config.Barcode.Segments, last, _config.Current);
        }

        private void LoadTemplates()
        {
            _templates = new List<LabelTemplate>();
            foreach (var t in _config.Barcode.Templates)
                if (t != null) _templates.Add(t.Clone());

            // 配置里一套都没有时先给一套默认标签，列表不会是空的，导入前也能直接预览
            if (_templates.Count == 0)
            {
                _templates.Add(new LabelTemplate
                {
                    Name = "Default",
                    Mode = LabelMode.Inline,
                    Zpl = AppConfig.DefaultZpl
                });
            }

            RefreshList(0);
            RefreshCurrentLabel();
        }

        /// <summary>重建左侧列表。列表选中事件在重建时被屏蔽，最后由这里统一刷新内容。</summary>
        private void RefreshList(int select)
        {
            _syncing = true;
            try
            {
                _lstTemplates.BeginUpdate();
                _lstTemplates.Items.Clear();
                foreach (var t in _templates) _lstTemplates.Items.Add(t);
                _lstTemplates.EndUpdate();

                if (_templates.Count > 0)
                {
                    if (select < 0 || select >= _templates.Count) select = 0;
                    _lstTemplates.SelectedIndex = select;
                }
            }
            finally { _syncing = false; }

            SelectTemplate();
        }

        private void RefreshCurrentLabel()
        {
            string name = _config.Barcode.ActiveTemplate;
            var act = _config.Barcode.ActiveLabel;
            if (act != null) name = act.Name;
            _lblCurrent.Text = Lang.F("labelForm.current", string.IsNullOrEmpty(name) ? "-" : name);
        }

        /// <summary>名称就是列表里显示的文字，改了要立刻反映出来（只改这一项，不动选中项）</summary>
        private void OnNameChanged()
        {
            if (_loading || _current == null) return;

            _current.Name = _txtName.Text.Trim();

            int idx = _lstTemplates.SelectedIndex;
            if (idx < 0 || idx >= _lstTemplates.Items.Count) return;
            if (!ReferenceEquals(_lstTemplates.Items[idx], _current)) return;

            _syncing = true;
            try { _lstTemplates.Items[idx] = _current; }
            finally { _syncing = false; }
        }

        // ======================================================================
        //  选中模板 → 控件
        // ======================================================================

        private void SelectTemplate()
        {
            if (_syncing) return;

            var t = _lstTemplates.SelectedItem as LabelTemplate;
            if (t == null) return;
            if (ReferenceEquals(t, _current)) return;

            _current = t;

            _loading = true;
            try
            {
                _txtName.Text = t.Name;
                _cboMode.SelectedIndex = t.Mode == LabelMode.Stored ? 1 : 0;
                _txtStored.Text = t.StoredName;
                _txtZpl.Text = AppConfig.NormalizeNewLines(t.Zpl);

                _fields = new BindingList<LabelField>(CloneFields(t.Fields));
                _gridFields.DataSource = _fields;
            }
            finally { _loading = false; }

            SyncModeControls();
        }

        /// <summary>把网格里改到一半的单元格先落回对象，避免点按钮时丢数据</summary>
        private void CommitGrid()
        {
            if (_current == null || _fields == null) return;

            _gridFields.EndEdit();
            _current.Fields = new List<LabelField>();
            foreach (var f in _fields)
            {
                if (f == null || f.Number <= 0) continue;
                _current.Fields.Add(new LabelField { Number = f.Number, Source = f.Source, SegmentName = f.SegmentName ?? "", Text = f.Text ?? "" });
            }
        }

        private void SyncModeControls()
        {
            if (_loading) return;

            bool stored = _cboMode.SelectedIndex == 1;
            if (_current != null) _current.Mode = stored ? LabelMode.Stored : LabelMode.Inline;

            _txtStored.Enabled = stored;
            // 字段映射两种模式都能用：存储格式用 ^XF 召回后填值；内联模板里写了 ^FN 的也会按这张表填值
            _lblHint.Text = Lang.T(stored ? "labelForm.hintStored" : "labelForm.hintInline");
        }

        private List<LabelField> CloneFields(List<LabelField> source)
        {
            var list = new List<LabelField>();
            if (source == null) return list;
            foreach (var f in source)
            {
                if (f == null) continue;
                // 段名按设置里的标准写法存，和下拉选项一致
                string seg = f.SegmentName;
                string canon = LabelValues.CanonicalName(_config.Barcode.Segments, seg);
                if (canon != null) seg = canon;
                list.Add(new LabelField { Number = f.Number, Source = f.Source, SegmentName = seg ?? "", Text = f.Text ?? "" });
            }
return list;
        }

        // ======================================================================
        //  模板库操作
        // ======================================================================

        private void ImportZpl()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "ZPL 文件 (*.zpl;*.prn;*.txt)|*.zpl;*.prn;*.txt|所有文件 (*.*)|*.*";
                dlg.Title = Lang.T("labelForm.importTitle");
                dlg.Multiselect = true;   // 一次可以把 ETI01 ~ ETI88 全选进来

                // 上次从哪个目录导入的，下次直接停在那儿
                string lastDir = _config.Barcode.LastTemplateDir;
                if (!string.IsNullOrWhiteSpace(lastDir) && Directory.Exists(lastDir))
                    dlg.InitialDirectory = lastDir;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try { _config.Barcode.LastTemplateDir = Path.GetDirectoryName(dlg.FileNames[0]); }
                catch { }

                CommitGrid();

                LabelTemplate last = null;
                int ok = 0, fail = 0;
                foreach (string file in dlg.FileNames)
                {
                    string text;
                    try { text = File.ReadAllText(file); }
                    catch (Exception ex)
                    {
                        fail++;
                        _owner.WriteLog(Lang.F("labelForm.readFail", ex.Message), true);
                        continue;
                    }

                    var tpl = BuildFromZpl(Path.GetFileNameWithoutExtension(file), text);
                    _templates.Add(tpl);
                    last = tpl;
                    ok++;
                }

                if (last != null)
                {
                    RefreshList(_templates.IndexOf(last));
                    _owner.WriteLog(Lang.F("labelForm.imported", ok, fail), false);

                    // 导入完就存进 config.xml：下次开机模板还在，不用再导一遍
                    Persist();
                }
            }
        }

        /// <summary>
        /// 把一段 .ZPL 原文变成一套模板：
        /// 带 ^DF 的是“打印机内格式定义”，按存储模式处理（读出存储名和 ^FN 字段）；
        /// 没有 ^DF 的当成整套内联 ZPL。
        /// </summary>
        private LabelTemplate BuildFromZpl(string name, string text)
        {
            var tpl = new LabelTemplate
            {
                Name = AppConfig.StripInvalidXmlChars(name),
                // .ZPL 文件末尾常有 0x00 补零，存进 config.xml 会让下次启动读不回来，导入时就清掉
                Zpl = AppConfig.StripInvalidXmlChars(AppConfig.NormalizeNewLines(text)),
                Mode = LabelMode.Inline,
                StoredName = "",
                Fields = new List<LabelField>()
            };

            var df = Regex.Match(text, @"\^DF([^^\s\x00]+)", RegexOptions.IgnoreCase);
            if (!df.Success) return tpl;

            tpl.Mode = LabelMode.Stored;
            tpl.StoredName = df.Groups[1].Value.Trim();

            // 模板里用到几个 ^FN，就生成几行字段映射。
            // 设置里有条码字段时，默认让字段按顺序对应各字段（^FN1=第1个字段、^FN2=第2个字段…），
            // 字段不够的再往后用 Fixed；没有字段时 2=时间，其余留空固定文本。
            int max = 0;
            foreach (Match m in Regex.Matches(text, @"\^FN(\d+)", RegexOptions.IgnoreCase))
            {
                int n;
                if (int.TryParse(m.Groups[1].Value, out n) && n > max) max = n;
            }
            bool useSegments = HasSegments();
            for (int i = 1; i <= max; i++)
            {
                var seg = useSegments ? SegmentAt(i - 1) : null;
                tpl.Fields.Add(new LabelField
                {
                    Number = i,
                    Source = seg != null ? LabelSource.Segment
                           : (i == 2 ? LabelSource.DateTime : LabelSource.Fixed),
                    SegmentName = seg != null ? (seg.Name ?? "").Trim() : "",
                    Text = ""
                });
            }
            return tpl;
        }

        private void NewTemplate(bool copyCurrent)
        {
            CommitGrid();

            LabelTemplate tpl;
            if (copyCurrent && _current != null)
            {
                tpl = _current.Clone();
                tpl.Name = _current.Name + "-copy";
            }
            else
            {
                tpl = new LabelTemplate
                {
                    Name = "Template" + (_templates.Count + 1),
                    Mode = LabelMode.Inline,
                    Zpl = AppConfig.DefaultZpl
                };
            }

            _templates.Add(tpl);
            RefreshList(_templates.IndexOf(tpl));
            Persist();
        }

        private void DeleteTemplate()
        {
            if (_current == null) return;
            if (_templates.Count <= 1)
            {
                MessageBox.Show(this, Lang.T("labelForm.lastOne"), Lang.T("msg.info"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, Lang.F("labelForm.confirmDelete", _current.Name), Lang.T("msg.confirm"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int idx = _templates.IndexOf(_current);
            _current = null;
            _templates.RemoveAt(idx < 0 ? 0 : idx);
            RefreshList(idx >= _templates.Count ? _templates.Count - 1 : idx);
            Persist();
        }

        private void SetActive()
        {
            CommitGrid();
            if (_current == null) return;

            _config.Barcode.ActiveTemplate = _current.Name;
            PushToConfig();
            RefreshCurrentLabel();
            Persist();
            _owner.WriteLog(Lang.F("labelForm.activeSet", _current.Name), false);
        }

        private void AddField()
        {
            if (_fields == null) return;
            int next = 1;
            foreach (var f in _fields) if (f.Number >= next) next = f.Number + 1;
            // 有条码数据段时，新行默认取第一段（最常用），没有段就先留成固定文本
            var first = SegmentAt(0);
            _fields.Add(new LabelField
            {
                Number = next,
                Source = first != null ? LabelSource.Segment : LabelSource.Fixed,
                SegmentName = first != null ? (first.Name ?? "").Trim() : "",
                Text = ""
            });
        }

        private void DeleteField()
        {
            if (_fields == null || _gridFields.CurrentRow == null) return;
            int i = _gridFields.CurrentRow.Index;
            if (i >= 0 && i < _fields.Count) _fields.RemoveAt(i);
        }

        // ======================================================================
        //  下发 / 测试
        // ======================================================================

        /// <summary>把 ZPL 原文发给打印机：^DF 定义会被存进打印机 E: 盘，之后就能用 ^XF 召回</summary>
        private void SendToPrinter()
        {
            CommitGrid();

            string zpl = AppConfig.NormalizeNewLines(_txtZpl.Text);
            if (string.IsNullOrWhiteSpace(zpl))
            {
                MessageBox.Show(this, Lang.T("labelForm.emptyZpl"), Lang.T("msg.info"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var printer = ZebraPrinter.FromConfig(_config.Printer);
                printer.SendRaw(zpl);
                _owner.WriteLog(Lang.F("labelForm.sent", _txtName.Text.Trim()), false);
                MessageBox.Show(this, Lang.T("labelForm.sentOk"), Lang.T("msg.info"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _owner.WriteLog(Lang.F("labelForm.sendFail", ex.Message), true);
                MessageBox.Show(this, Lang.F("labelForm.sendFail", ex.Message), Lang.T("msg.error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>用示例条码试打一张，验证版式和字段位置</summary>
        private void TestPrint()
        {
            CommitGrid();
            if (_current == null) return;

            try
            {
                var printer = ZebraPrinter.FromConfig(_config.Printer);
                // 字段值：上次真实打印读到的优先，没有就用模拟数据
                var segments = SampleSegments();
                printer.PrintTemplate(_current, _config.Barcode.Copies, segments, AppTime.Now);
                _owner.WriteLog(Lang.F("labelForm.testOk", _current.Name), false);
            }
            catch (Exception ex)
            {
                _owner.WriteLog(Lang.F("labelForm.sendFail", ex.Message), true);
                MessageBox.Show(this, Lang.F("labelForm.sendFail", ex.Message), Lang.T("msg.error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>开单前先看一眼版面，不占打印机也不浪费标签</summary>
        private void PreviewLabel()
        {
            CommitGrid();
            if (_current == null) return;

            using (var dlg = new ZplPreviewForm(_owner, _current))
                dlg.ShowDialog(this);
        }

        // ======================================================================
        //  保存
        // ======================================================================

        /// <summary>把窗口里的模板列表写回内存配置（还不落盘）</summary>
        private void PushToConfig()
        {
            _config.Barcode.Templates = new List<LabelTemplate>();
            foreach (var t in _templates) _config.Barcode.Templates.Add(t);

            if (_config.Barcode.Templates.Count == 0)
                _config.Barcode.Templates.Add(new LabelTemplate { Name = "Default", Zpl = AppConfig.DefaultZpl });

            if (_config.Barcode.ActiveLabel == null)
                _config.Barcode.ActiveTemplate = _config.Barcode.Templates[0].Name;

            // 老字段跟着当前内联模板走，避免两处不一致
            var act = _config.Barcode.ActiveLabel;
            if (act != null && act.Mode == LabelMode.Inline && !string.IsNullOrWhiteSpace(act.Zpl))
                _config.Barcode.ZplTemplate = act.Zpl;
        }

        /// <summary>
        /// 结构性改动（导入 / 新建 / 复制 / 删除 / 设为当前）立刻写进 config.xml。
        /// 这样导入一次就永久留在配置里，下次开机模板还在，不需要每次重新导入。
        /// </summary>
        private void Persist()
        {
            PushToConfig();
            try
            {
                _config.Save(_owner.ConfigPath);
                _savedAt = AppTime.Format(AppTime.Now, "HH:mm:ss");
                _owner.WriteLog(Lang.F("labelForm.saved", _config.Barcode.Templates.Count, _savedAt), false);
            }
            catch (Exception ex)
            {
                _owner.WriteLog(Lang.F("log.saveFail", ex.Message), true);
            }
        }

        private void SaveAndClose()
        {
            CommitGrid();
            Persist();

            DialogResult = DialogResult.OK;
            Close();
        }

        // ======================================================================
        //  语言
        // ======================================================================

        /// <summary>
        /// 把导入时挤在一行的 ZPL 格式化：每条以 ^ 开头的命令单独一行，方便阅读和改字段。
        /// 已有的换行会规整为每条命令一行，重复空行会被清掉。
        /// </summary>
        private void FormatZpl()
        {
            string src = AppConfig.NormalizeNewLines(_txtZpl.Text ?? "");
            if (string.IsNullOrWhiteSpace(src)) return;

            // 逐字符扫描：每条以 ^ 开头的命令单独一行；已有换行规整为单个换行
            var sb = new StringBuilder();
            for (int i = 0; i < src.Length; i++)
            {
                char ch = src[i];
                if (ch == '\r') continue;                       // CRLF 里的 \r 跳过，统一按 \n 处理
                if (ch == '\n')
                {
                    if (sb.Length > 0 && sb[sb.Length - 1] != '\n') sb.Append('\n');
                    continue;
                }
                if (ch == '^' && sb.Length > 0 && sb[sb.Length - 1] != '\n')
                    sb.Append('\n');                             // 命令起始另起一行
                sb.Append(ch);
            }

            // 规整：去空行、去行首行尾空白，再统一 CRLF
            string[] rawLines = sb.ToString().Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var lines = new List<string>();
            foreach (string raw in rawLines)
            {
                string line = raw.Trim();
                if (line.Length > 0) lines.Add(line);
            }
            string result = lines.Count == 0 ? "" : string.Join("\r\n", lines);

            _txtZpl.Text = result;   // TextChanged 会写回 _current.Zpl
            _owner.WriteLog(Lang.F("labelForm.formatted", lines.Count), false);
        }

        private void ApplyLanguage()
        {
            this.Text = Lang.T("labelForm.title");

            _grpList.Text = Lang.T("labelForm.grpList");
            _grpDetail.Text = Lang.T("labelForm.grpDetail");

            _btnImport.Text = Lang.T("labelForm.btnImport");
            _btnNew.Text = Lang.T("labelForm.btnNew");
            _btnCopy.Text = Lang.T("labelForm.btnCopy");
            _btnDelete.Text = Lang.T("labelForm.btnDelete");
            _btnSetActive.Text = Lang.T("labelForm.btnSetActive");

            _lblName.Text = Lang.T("labelForm.lblName");
            _lblMode.Text = Lang.T("labelForm.lblMode");
            _lblStored.Text = Lang.T("labelForm.lblStored");
            _lblZpl.Text = Lang.T("labelForm.lblZpl");
            _lblFields.Text = Lang.T("labelForm.lblFields");

            _btnAddField.Text = Lang.T("labelForm.btnAddField");
            _btnDelField.Text = Lang.T("labelForm.btnDelField");
            _btnSend.Text = Lang.T("labelForm.btnSend");
            _btnTest.Text = Lang.T("labelForm.btnTest");
            _btnPreview.Text = Lang.T("labelForm.btnPreview");
            _btnFormat.Text = Lang.T("labelForm.btnFormat");
            _btnOk.Text = Lang.T("msg.ok");
            _btnCancel.Text = Lang.T("msg.cancel");

            _colFieldNo.HeaderText = Lang.T("labelForm.colNo");
            _colFieldSource.HeaderText = Lang.T("labelForm.colSource");
            _colFieldSegment.HeaderText = Lang.T("labelForm.colSegment");
            _colFieldSource.DataSource = SourceItems();    // 切换中英文后下拉项也跟着换
            _colFieldText.HeaderText = Lang.T("labelForm.colText");
            _btnExample.Text = Lang.T("labelForm.btnExample");

            int mode = _cboMode.SelectedIndex;
            _cboMode.Items.Clear();
            _cboMode.Items.Add(Lang.T("labelForm.modeInline"));
            _cboMode.Items.Add(Lang.T("labelForm.modeStored"));
            _cboMode.SelectedIndex = mode < 0 ? 0 : mode;

            RefreshCurrentLabel();
            SyncModeControls();
        }
    }
}
