using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace PlcZebraTool
{
    /// <summary>
    /// 数据采集保存这一块的纯逻辑：表头、SN 拆分、单位换算、文件名与写 Excel(.xlsx) 文件。
    /// 不依赖任何第三方库，直接按 OpenXML 最小工作簿格式读写 xlsx。
    ///
    /// 这里不碰 PLC、不碰界面，也不弹窗：算不出来就把原始字符串原样返回，
    /// 由 Core\PlcWorker 决定记什么日志。想改保存格式，只动这个文件。
    /// </summary>
    internal static class CsvExporter
    {
        /// <summary>
        /// SN 拆分后的固定列标题。PLC 给出的是一整串
        /// “Model-Serial-Julian Date-Day Time-Sleeve adjustment”，
        /// 上位机不再保存原始 SN，而是拆成这五列，标题写死，现场不用再配。
        /// </summary>
        internal static readonly string[] SnColumnHeaders =
        {
            "Model", "Serial", "Julian Date", "Day Time", "Sleeve adjustment"
        };

        /// <summary>哪个产品字段算 SN：名称是 SN 的那一项（忽略大小写与空格）</summary>
        internal static bool IsSnSource(DataField f)
        {
            if (f == null) return false;
            return string.Equals((f.Name ?? "").Trim(), "SN", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 把 SN 拆成五段。模板：W275587-00456-16026-13:09:32--0.44
        /// → W275587 / 00456 / 16026 / 13:09:32 / -0.44
        /// 最后一段是“分隔符 + 负号”，所以不能简单按 '-' 切。
        /// </summary>
        internal static string[] SplitSn(string sn, out bool parsed)
        {
            var parts = new string[SnColumnHeaders.Length];
            for (int i = 0; i < parts.Length; i++) parts[i] = "";
            parsed = false;

            string s = (sn ?? "").Trim();
            if (s.Length == 0) return parts;

            // ① 标准模板：三段 '-' 分隔 + 时间 + 可带正负号的调整值
            var m = Regex.Match(s,
                @"^(?<model>[^-]+)-(?<serial>[^-]+)-(?<julian>[^-]+)-(?<time>\d{1,2}:\d{2}(?::\d{2})?)-(?<adj>[+-]?\d+(?:\.\d+)?)$");
            if (m.Success)
            {
                parts[0] = m.Groups["model"].Value.Trim();
                parts[1] = m.Groups["serial"].Value.Trim();
                parts[2] = m.Groups["julian"].Value.Trim();
                parts[3] = m.Groups["time"].Value.Trim();
                parts[4] = m.Groups["adj"].Value.Trim();
                parsed = true;
                return parts;
            }

            // ② 兜底：先把末尾的调整值剥出来，剩下的部分再按 '-' 切
            string body = s;
            string adjust = "";
            int cut = s.LastIndexOf("--", StringComparison.Ordinal);
            if (cut > 0 && cut + 2 < s.Length)
            {
                adjust = "-" + s.Substring(cut + 2).Trim();
                body = s.Substring(0, cut).TrimEnd('-');
            }
            else
            {
                int dash = s.LastIndexOf('-');
                if (dash > 0 && dash + 1 < s.Length)
                {
                    string tail = s.Substring(dash + 1).Trim();
                    double tmp;
                    if (double.TryParse(tail, NumberStyles.Float, CultureInfo.InvariantCulture, out tmp))
                    {
                        adjust = tail;
                        body = s.Substring(0, dash);
                    }
                }
            }

            var segs = body.Split('-');
            if (segs.Length >= 4)
            {
                parts[0] = segs[0].Trim();
                parts[1] = segs[1].Trim();
                parts[2] = segs[2].Trim();
                parts[3] = string.Join("-", segs.Skip(3)).Trim();
                parts[4] = adjust;
                parsed = true;
                return parts;
            }

            // ③ 实在对不上模板：整串放进 Model，至少不丢数据，日志里会提示
            parts[0] = s;
            return parts;
        }

        /// <summary>CSV 表头：字段名后面跟上单位，例如 “Current(mA)”；没填单位就只写字段名</summary>
        internal static string FieldHeader(DataField f)
        {
            if (f == null) return "";
            string name = (f.Name ?? "").Trim();
            string unit = (f.Unit ?? "").Trim();
            if (unit.Length == 0) return name;
            return name + "(" + unit + ")";
        }

        /// <summary>
        /// 单位换算：返回值 = PLC 原始值 × 字段系数。
        /// 只对数值类型生效（Byte/Int/DInt/Real），字符串和 Bool 原样返回。
        /// 系数 1 时连格式都不动，保持 PLC 读到的原样字符串。
        /// </summary>
        internal static string ApplyFactor(DataField f, string raw)
        {
            string text = (raw ?? "").Trim();
            if (f == null || text.Length == 0) return text;

            double factor = f.Factor;
            if (factor <= 0 || Math.Abs(factor - 1.0) < 1e-9) return text;
            if (f.DataType == FieldType.String || f.DataType == FieldType.Ascii || f.DataType == FieldType.Bool)
                return text;

            double v;
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                return text;   // 读到的不是数字（通讯错、空值），原样留着便于排查

            // 最多 6 位小数、去掉尾零：24.000 → 24，0.3 → 0.3，1234.5678 → 1234.5678
            return (v * factor).ToString("0.######", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 按字段表拼出一条 CSV 的表头和数值。SN 那一列展开成五列，其余一列一个值。
        /// onSnSplitFail 只在 SN 对不上模板时回调（传原始 SN 文本），由调用方决定怎么提示。
        /// </summary>
        internal static void BuildRow(IEnumerable<DataField> fields,
                                      Func<DataField, string> readRaw,
                                      List<string> headers, List<string> values,
                                      Action<string> onSnSplitFail)
        {
            if (fields == null) return;

            foreach (var f in fields)
            {
                if (f == null || !f.Enabled) continue;

                if (IsSnSource(f))
                {
                    string raw = (readRaw(f) ?? "").Trim();
                    bool parsed;
                    string[] sn = SplitSn(raw, out parsed);
                    if (!parsed && raw.Length > 0 && onSnSplitFail != null) onSnSplitFail(raw);
                    headers.AddRange(SnColumnHeaders);
                    values.AddRange(sn);
                    continue;
                }

                headers.Add(FieldHeader(f));
                values.Add(ApplyFactor(f, readRaw(f)));
            }
        }

        /// <summary>数据文件的完整路径：目录 + 按占位符生成的文件名，统一为 .xlsx</summary>
        internal static string ResolveCsvPath(CsvSettings job)
        {
            string dir = string.IsNullOrWhiteSpace(job.CsvDirectory)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data")
                : job.CsvDirectory;

            // 相对路径统一按“程序所在目录”解析，避免跟着当前工作目录乱跑
            if (!Path.IsPathRooted(dir)) dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dir);

            string name = FormatFileName(string.IsNullOrWhiteSpace(job.FileNamePattern)
                ? "ProductData_{yyyy}{MM}{dd}.xlsx"
                : job.FileNamePattern);

            return Path.Combine(dir, EnsureExcelExtension(name));
        }

        /// <summary>保证文件名以 .xlsx 结尾：旧配置里的 .csv / .xls 自动换掉，没写后缀就补上</summary>
        internal static string EnsureExcelExtension(string name)
        {
            string s = (name ?? "").Trim();
            if (s.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) return s;
            if (s.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ||
                s.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
                return s.Substring(0, s.Length - 4) + ".xlsx";
            return s + ".xlsx";
        }

        /// <summary>文件名占位符：{yyyy} {MM} {dd} {HH} {mm} {ss} 以及它们的组合</summary>
        internal static string FormatFileName(string pattern)
        {
            var now = AppTime.Now;
            string s = pattern ?? "";
            s = s.Replace("{yyyyMMddHHmmss}", AppTime.Format(now, "yyyyMMddHHmmss"));
            s = s.Replace("{yyyyMMdd}", AppTime.Format(now, "yyyyMMdd"));
            s = s.Replace("{HHmmss}", AppTime.Format(now, "HHmmss"));
            s = s.Replace("{yyyy}", AppTime.Format(now, "yyyy"));
            s = s.Replace("{MM}", AppTime.Format(now, "MM"));
            s = s.Replace("{dd}", AppTime.Format(now, "dd"));
            s = s.Replace("{HH}", AppTime.Format(now, "HH"));
            s = s.Replace("{mm}", AppTime.Format(now, "mm"));
            s = s.Replace("{ss}", AppTime.Format(now, "ss"));
            return s;
        }

        // ======================================================================
        //  Excel (.xlsx) 写入 / 读取
        //  最小 OpenXML 工作簿：一个工作表(sheet1)，单元格用 inlineStr 文本写入，
        //  这样 SN 前导零、时间、很长数字串都不会被 Excel 自动改格式。
        // ======================================================================

        private const string SheetPath = "xl/worksheets/sheet1.xml";
        private const string XmlHead = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>";
        private static readonly XNamespace MainNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

        private const string ContentTypesXml = XmlHead +
            "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
            "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
            "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
            "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
            "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
            "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
            "</Types>";

        private const string RootRelsXml = XmlHead +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
            "</Relationships>";

        // 工作簿自定义名称：记录“最后一次采集写入了几行”（第二站 1~4 行），主界面“最近一条数据”
        // 靠它知道最后一条记录包含哪几行；不进单元格，不影响 Excel 里看到的内容。
        private const string BlockRowsName = "PlcLastBlockRows";

        private static string BuildWorkbookXml(int blockRows)
        {
            if (blockRows < 1) blockRows = 1;
            return XmlHead +
                "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" " +
                "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                "<sheets><sheet name=\"Data\" sheetId=\"1\" r:id=\"rId1\"/></sheets>" +
                "<definedNames><definedName name=\"" + BlockRowsName + "\">" +
                blockRows.ToString(CultureInfo.InvariantCulture) + "</definedName></definedNames>" +
                "</workbook>";
        }

        private const string WorkbookRelsXml = XmlHead +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
            "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
            "</Relationships>";

        private const int CenteredStyleIndex = 1;

        private const string StylesXml = XmlHead +
            "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
            "<fonts count=\"1\"><font><sz val=\"11\"/><name val=\"Arial\"/></font></fonts>" +
            "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill></fills>" +
            "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
            "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
            "<cellXfs count=\"2\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyAlignment=\"1\">" +
            "<alignment horizontal=\"center\" vertical=\"center\"/></xf></cellXfs>" +
            "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
            "</styleSheet>";

        /// <summary>
        /// 把一条数据写成 Excel(.xlsx)。追加模式且文件已存在时往现有工作簿最后加一行；
        /// 覆盖模式 / 文件不存在 / 旧文件不是有效 xlsx 时重建工作簿。
        /// </summary>
        // 同一时刻只允许一个线程重写工作簿：后台写线程串行执行，也防止切换配置时
        // 旧/新 worker 的写线程同时改同一个 xlsx。
        private static readonly object WriteGate = new object();

        internal static void WriteExcel(string path, List<string> headers, List<string> values,
                                        bool includeHeader, bool append)
        {
            var rows = new List<List<string>>();
            if (values != null) rows.Add(values);
            WriteExcelRows(path, headers, rows, null, includeHeader, append);
        }

        /// <summary>
        /// 把一次采集的若干行（第二站为 1~4 行）写成一个记录块。
        /// mergeColumns 是需要在本次记录块内纵向合并的列号（从 0 开始），只对 rows.Count &gt; 1 生效。
        /// 合并列的数据只在第一行写入，其余行会被置空，避免 Excel 合并时出现冲突值。
        /// </summary>
        internal static void WriteExcelRows(string path, List<string> headers, List<List<string>> rows,
                                            IList<int> mergeColumns, bool includeHeader, bool append)
        {
            lock (WriteGate)
            {
                rows = NormalizeRows(rows, mergeColumns);

                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                if (append && File.Exists(path) && new FileInfo(path).Length > 0)
                {
                    try
                    {
                        if (AppendToWorkbook(path, headers, rows, mergeColumns, includeHeader)) return;
                    }
                    catch (InvalidDataException)
                    {
                        // 不是有效的 xlsx（旧格式或已被改坏）：下面按新工作簿重建
                    }
                    catch (XmlException)
                    {
                        // 工作表 XML 损坏：同样重建
                    }
                }

                CreateWorkbook(path, headers, rows, mergeColumns, includeHeader);
            }
        }

        /// <summary>合并列只在第一行保留值，后续行留空</summary>
        private static List<List<string>> NormalizeRows(List<List<string>> rows, IList<int> mergeColumns)
        {
            var result = new List<List<string>>();
            if (rows == null) return result;

            var mergeSet = new HashSet<int>();
            if (mergeColumns != null)
                foreach (int c in mergeColumns) if (c >= 0) mergeSet.Add(c);

            for (int r = 0; r < rows.Count; r++)
            {
                var src = rows[r];
                var copy = src != null ? new List<string>(src) : new List<string>();
                if (r > 0 && mergeSet.Count > 0)
                {
                    foreach (int c in mergeSet)
                        if (c < copy.Count) copy[c] = "";
                }
                result.Add(copy);
            }
            return result;
        }

        private static bool AppendToWorkbook(string path, List<string> headers, List<List<string>> rows,
                                             IList<int> mergeColumns, bool includeHeader)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.Read))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Update))
            {
                var entry = zip.GetEntry(SheetPath);
                if (entry == null) return false;

                XDocument doc;
                using (var es = entry.Open()) doc = XDocument.Load(es);
                if (doc.Root == null) return false;

                XNamespace ns = doc.Root.Name.Namespace;
                var sheetData = doc.Root.Element(ns + "sheetData");
                if (sheetData == null) return false;

                // 追加到旧工作簿时也把默认字体改成 Arial，并补一个“水平+垂直居中”的单元格样式
                int centerStyle = EnsureAppendStyles(zip);

                int lastRow = 0;
                int maxCols = 0;
                foreach (var r in sheetData.Elements(ns + "row"))
                {
                    int rv;
                    if (int.TryParse((string)r.Attribute("r"), out rv) && rv > lastRow) lastRow = rv;
                    foreach (var c in r.Elements(ns + "c"))
                    {
                        int ci = CellColumnIndex((string)c.Attribute("r"));
                        if (ci > maxCols) maxCols = ci;
                    }
                }

                int rowNo = lastRow;
                if (rowNo == 0 && includeHeader && headers != null && headers.Count > 0)
                {
                    rowNo++;
                    sheetData.Add(BuildRowElement(ns, rowNo, headers));
                    if (headers.Count > maxCols) maxCols = headers.Count;
                }

                int firstDataRow = rowNo + 1;
                int addedRows = 0;
                var mergeSet = MergeColumnSet(mergeColumns);
                if (rows != null)
                {
                    foreach (var cells in rows)
                    {
                        rowNo++;
                        addedRows++;
                        sheetData.Add(BuildRowElement(ns, rowNo, cells, mergeSet, centerStyle));
                        if (cells != null && cells.Count > maxCols) maxCols = cells.Count;
                    }
                }

                if (addedRows > 1)
                    AppendMergeCells(doc, ns, sheetData, firstDataRow, rowNo, mergeColumns);

                var dim = doc.Root.Element(ns + "dimension");
                if (dim != null)
                    dim.SetAttributeValue("ref", "A1:" + ColumnName(Math.Max(1, maxCols)) + Math.Max(1, rowNo));

                byte[] bytes = ToXmlBytes(doc);
                entry.Delete();
                var newEntry = zip.CreateEntry(SheetPath, CompressionLevel.Optimal);
                using (var ws = newEntry.Open()) ws.Write(bytes, 0, bytes.Length);
                UpdateWorkbookBlockRows(zip, rows != null ? rows.Count : 0);
                return true;
            }
        }

        /// <summary>
        /// 把合并范围追加到 sheet 的 mergeCells 节点。OpenXML 要求 mergeCells 必须排在 sheetData 之后
        /// 且在 phoneticPr / conditionalFormatting 等节点之前，这里按 schema 顺序找插入点。
        /// </summary>
        private static void AppendMergeCells(XDocument doc, XNamespace ns, XElement sheetData,
                                             int firstRow, int lastRow, IList<int> mergeColumns)
        {
            if (mergeColumns == null || mergeColumns.Count == 0 || lastRow <= firstRow) return;

            var root = doc.Root;
            if (root == null) return;

            var mergeCells = root.Element(ns + "mergeCells");
            if (mergeCells == null)
            {
                mergeCells = new XElement(ns + "mergeCells");
                var beforeMerge = new HashSet<string>(StringComparer.Ordinal)
                {
                    "sheetPr", "dimension", "sheetViews", "sheetFormatPr", "cols", "sheetData",
                    "sheetCalcPr", "sheetProtection", "protectedRanges", "scenarios", "autoFilter",
                    "sortState", "dataConsolidate", "customSheetViews"
                };
                var children = root.Elements().ToList();
                int insertAt = -1;
                bool seenSheetData = false;
                for (int i = 0; i < children.Count; i++)
                {
                    if (children[i] == sheetData) { seenSheetData = true; continue; }
                    if (!seenSheetData) continue;
                    if (!beforeMerge.Contains(children[i].Name.LocalName)) { insertAt = i; break; }
                }
                if (insertAt >= 0) children[insertAt].AddBeforeSelf(mergeCells);
                else root.Add(mergeCells);
            }

            var existing = new HashSet<string>(StringComparer.Ordinal);
            foreach (var mc in mergeCells.Elements(ns + "mergeCell"))
            {
                string rv = (string)mc.Attribute("ref");
                if (!string.IsNullOrEmpty(rv)) existing.Add(rv);
            }

            foreach (int col in mergeColumns)
            {
                if (col < 0) continue;
                string c = ColumnName(col + 1);
                string range = c + firstRow + ":" + c + lastRow;
                if (existing.Contains(range)) continue;
                mergeCells.Add(new XElement(ns + "mergeCell", new XAttribute("ref", range)));
                existing.Add(range);
            }
            mergeCells.SetAttributeValue("count", mergeCells.Elements(ns + "mergeCell").Count());
        }

        private static void CreateWorkbook(string path, List<string> headers, List<List<string>> rows,
                                           IList<int> mergeColumns, bool includeHeader)
        {
            if (File.Exists(path)) File.Delete(path);

            using (var fs = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.Read))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                AddXmlEntry(zip, "[Content_Types].xml", ContentTypesXml);
                AddXmlEntry(zip, "_rels/.rels", RootRelsXml);
                AddXmlEntry(zip, "xl/workbook.xml", BuildWorkbookXml(rows != null ? rows.Count : 0));
                AddXmlEntry(zip, "xl/_rels/workbook.xml.rels", WorkbookRelsXml);
                AddXmlEntry(zip, "xl/styles.xml", StylesXml);

                var sheet = BuildSheetXml(headers, rows, mergeColumns, includeHeader);
                byte[] bytes = ToXmlBytes(sheet);
                var entry = zip.CreateEntry(SheetPath, CompressionLevel.Optimal);
                using (var s = entry.Open()) s.Write(bytes, 0, bytes.Length);
            }
        }

        private static void AddXmlEntry(ZipArchive zip, string entryName, string xml)
        {
            var entry = zip.CreateEntry(entryName, CompressionLevel.Optimal);
            using (var s = entry.Open())
            {
                byte[] bytes = new UTF8Encoding(false).GetBytes(xml);
                s.Write(bytes, 0, bytes.Length);
            }
        }

        private static XDocument BuildSheetXml(List<string> headers, List<List<string>> rows,
                                               IList<int> mergeColumns, bool includeHeader)
        {
            var sheetData = new XElement(MainNs + "sheetData");
            int rowNo = 0;
            int maxCols = 0;

            if (includeHeader && headers != null && headers.Count > 0)
            {
                rowNo++;
                sheetData.Add(BuildRowElement(MainNs, rowNo, headers));
                maxCols = headers.Count;
            }

            int firstDataRow = rowNo + 1;
            int rowCount = 0;
            var mergeSet = MergeColumnSet(mergeColumns);
            if (rows != null)
            {
                foreach (var cells in rows)
                {
                    rowNo++;
                    rowCount++;
                    sheetData.Add(BuildRowElement(MainNs, rowNo, cells, mergeSet, CenteredStyleIndex));
                    if (cells != null && cells.Count > maxCols) maxCols = cells.Count;
                }
            }

            var root = new XElement(MainNs + "worksheet",
                new XAttribute(XNamespace.Xmlns + "r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"),
                new XElement(MainNs + "dimension",
                    new XAttribute("ref", "A1:" + ColumnName(Math.Max(1, maxCols)) + Math.Max(1, rowNo))),
                sheetData);

            if (rowCount > 1 && mergeColumns != null && mergeColumns.Count > 0)
            {
                var mergeCells = new XElement(MainNs + "mergeCells");
                foreach (int col in mergeColumns)
                {
                    if (col < 0) continue;
                    string c = ColumnName(col + 1);
                    mergeCells.Add(new XElement(MainNs + "mergeCell",
                        new XAttribute("ref", c + firstDataRow + ":" + c + rowNo)));
                }
                if (mergeCells.HasElements)
                {
                    mergeCells.SetAttributeValue("count", mergeCells.Elements(MainNs + "mergeCell").Count());
                    root.Add(mergeCells);
                }
            }

            return new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), root);
        }

        private static HashSet<int> MergeColumnSet(IList<int> mergeColumns)
        {
            var set = new HashSet<int>();
            if (mergeColumns != null)
                foreach (int c in mergeColumns) if (c >= 0) set.Add(c);
            return set;
        }

        private static XElement BuildRowElement(XNamespace ns, int rowNo, IList<string> cells,
                                                ISet<int> centeredColumns = null, int centerStyle = -1)
        {
            var row = new XElement(ns + "row", new XAttribute("r", rowNo));
            if (cells == null) return row;

            for (int i = 0; i < cells.Count; i++)
            {
                string text = SanitizeXmlText(cells[i] ?? "");
                var t = new XElement(ns + "t",
                    new XAttribute(XNamespace.Xml + "space", "preserve"),
                    text);
                var c = new XElement(ns + "c",
                    new XAttribute("r", ColumnName(i + 1) + rowNo));
                if (centerStyle >= 0 && centeredColumns != null && centeredColumns.Contains(i))
                    c.Add(new XAttribute("s", centerStyle));
                c.Add(new XAttribute("t", "inlineStr"), new XElement(ns + "is", t));
                row.Add(c);
            }
            return row;
        }

        /// <summary>
        /// 追加数据前统一工作簿样式：所有数据字体改为 Arial；确保存在居中的单元格样式（返回其样式索引）。
        /// 旧文件只有 1 个 cellXfs，这里补 1 个水平和垂直都居中的样式，用于合并列。
        /// </summary>
        private static int EnsureAppendStyles(ZipArchive zip)
        {
            var entry = zip.GetEntry("xl/styles.xml");
            if (entry == null) return -1;

            XDocument doc;
            using (var es = entry.Open()) doc = XDocument.Load(es);
            if (doc.Root == null) return -1;

            XNamespace ns = doc.Root.Name.Namespace;
            var fonts = doc.Root.Element(ns + "fonts");
            if (fonts != null)
            {
                var font = fonts.Elements(ns + "font").FirstOrDefault();
                if (font != null)
                {
                    var name = font.Element(ns + "name");
                    if (name == null)
                    {
                        name = new XElement(ns + "name");
                        font.Add(name);
                    }
                    name.SetAttributeValue("val", "Arial");
                }
            }

            var xfs = doc.Root.Element(ns + "cellXfs");
            if (xfs == null) return -1;
            var list = xfs.Elements(ns + "xf").ToList();
            int idx = -1;
            for (int i = 0; i < list.Count; i++)
            {
                var al = list[i].Element(ns + "alignment");
                if (al != null
                    && string.Equals((string)al.Attribute("horizontal"), "center", StringComparison.OrdinalIgnoreCase)
                    && string.Equals((string)al.Attribute("vertical"), "center", StringComparison.OrdinalIgnoreCase))
                {
                    idx = i;
                    break;
                }
            }
            if (idx < 0)
            {
                xfs.Add(new XElement(ns + "xf",
                    new XAttribute("numFmtId", "0"),
                    new XAttribute("fontId", "0"),
                    new XAttribute("fillId", "0"),
                    new XAttribute("borderId", "0"),
                    new XAttribute("xfId", "0"),
                    new XAttribute("applyAlignment", "1"),
                    new XElement(ns + "alignment",
                        new XAttribute("horizontal", "center"),
                        new XAttribute("vertical", "center"))));
                idx = list.Count;
                xfs.SetAttributeValue("count", idx + 1);
            }

            byte[] bytes = ToXmlBytes(doc);
            entry.Delete();
            var newEntry = zip.CreateEntry("xl/styles.xml", CompressionLevel.Optimal);
            using (var ws = newEntry.Open()) ws.Write(bytes, 0, bytes.Length);
            return idx;
        }

        private static byte[] ToXmlBytes(XDocument doc)
        {
            using (var ms = new MemoryStream())
            {
                var settings = new XmlWriterSettings
                {
                    Encoding = new UTF8Encoding(false),
                    Indent = false,
                    OmitXmlDeclaration = false
                };
                using (var xw = XmlWriter.Create(ms, settings)) doc.Save(xw);
                return ms.ToArray();
            }
        }

        /// <summary>去掉 XML 1.0 不允许的控制字符，避免 PLC 异常字符把文件写坏</summary>
        private static string SanitizeXmlText(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                if (c == '\t' || c == '\n' || c == '\r' ||
                    (c >= 0x20 && c <= 0xD7FF) || (c >= 0xE000 && c <= 0xFFFD))
                    sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>列号从 1 开始：1→A，26→Z，27→AA</summary>
        private static string ColumnName(int index)
        {
            var sb = new StringBuilder();
            int n = index;
            while (n > 0)
            {
                n--;
                sb.Insert(0, (char)('A' + n % 26));
                n /= 26;
            }
            return sb.Length == 0 ? "A" : sb.ToString();
        }

        /// <summary>从单元格坐标（如 C12）里取列号，从 1 开始；取不到返回 0</summary>
        private static int CellColumnIndex(string cellRef)
        {
            if (string.IsNullOrEmpty(cellRef)) return 0;
            int col = 0;
            foreach (char c in cellRef)
            {
                if (c >= 'A' && c <= 'Z') col = col * 26 + (c - 'A' + 1);
                else if (c >= 'a' && c <= 'z') col = col * 26 + (c - 'a' + 1);
                else break;
            }
            return col;
        }

        /// <summary>把本次采集写入的行数记录到工作簿的 definedName，供主界面读取“最后一条记录块”</summary>
        private static void UpdateWorkbookBlockRows(ZipArchive zip, int blockRows)
        {
            try
            {
                var entry = zip.GetEntry("xl/workbook.xml");
                if (entry == null) return;
                XDocument doc;
                using (var es = entry.Open()) doc = XDocument.Load(es);
                if (doc.Root == null) return;

                XNamespace ns = doc.Root.Name.Namespace;
                var definedNames = doc.Root.Element(ns + "definedNames");
                if (definedNames == null)
                {
                    definedNames = new XElement(ns + "definedNames");
                    var sheets = doc.Root.Element(ns + "sheets");
                    if (sheets != null) sheets.AddAfterSelf(definedNames);
                    else doc.Root.Add(definedNames);
                }
                var dn = definedNames.Elements(ns + "definedName")
                    .FirstOrDefault(e => string.Equals((string)e.Attribute("name"), BlockRowsName, StringComparison.Ordinal));
                if (dn == null)
                {
                    dn = new XElement(ns + "definedName", new XAttribute("name", BlockRowsName));
                    definedNames.Add(dn);
                }
                dn.Value = Math.Max(1, blockRows).ToString(CultureInfo.InvariantCulture);

                byte[] bytes = ToXmlBytes(doc);
                entry.Delete();
                var newEntry = zip.CreateEntry("xl/workbook.xml", CompressionLevel.Optimal);
                using (var ws = newEntry.Open()) ws.Write(bytes, 0, bytes.Length);
            }
            catch
            {
                // 仅记录最后一条记录块行数用；写不进去也不影响数据本身，读取时按合并区域兜底
            }
        }

        private static int ReadWorkbookBlockRows(ZipArchive zip)
        {
            try
            {
                var entry = zip.GetEntry("xl/workbook.xml");
                if (entry == null) return 0;
                XDocument doc;
                using (var es = entry.Open()) doc = XDocument.Load(es);
                if (doc.Root == null) return 0;
                XNamespace ns = doc.Root.Name.Namespace;
                var dn = doc.Root.Elements(ns + "definedNames").Elements(ns + "definedName")
                    .FirstOrDefault(e => string.Equals((string)e.Attribute("name"), BlockRowsName, StringComparison.Ordinal));
                if (dn == null) return 0;
                int n;
                return int.TryParse((dn.Value ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n) && n > 0 ? n : 0;
            }
            catch { return 0; }
        }

        /// <summary>
        /// 从 xlsx 里读出“最后一条记录块”：表头 + 最后 N 行（N = 本次采集写入行数，第二站 1~4）。
        /// 同时返回记录块里被纵向合并的列号（从 0 开始）。旧文件没写行数时按合并区域推断，推断不出按 1 行。
        /// </summary>
        internal static bool ReadLastRecordBlock(string path, bool includeHeader, int maxRows,
            out string[] headers, out List<string[]> rows, out HashSet<int> mergedColumns)
        {
            headers = new string[0];
            rows = new List<string[]>();
            mergedColumns = new HashSet<int>();
            if (string.IsNullOrEmpty(path) || !File.Exists(path) || maxRows < 1) return false;

            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var zip = new ZipArchive(fs, ZipArchiveMode.Read))
                {
                    var entry = zip.GetEntry(SheetPath);
                    if (entry == null || entry.Length == 0) return false;

                    XDocument doc;
                    using (var s = entry.Open()) doc = XDocument.Load(s);
                    if (doc.Root == null) return false;

                    XNamespace ns = doc.Root.Name.Namespace;
                    var sheetData = doc.Root.Element(ns + "sheetData");
                    if (sheetData == null) return false;

                    string[] shared = ReadSharedStrings(zip);
                    var all = new List<KeyValuePair<int, string[]>>();
                    int seqRow = 0;
                    foreach (var r in sheetData.Elements(ns + "row"))
                    {
                        int rn;
                        if (!int.TryParse((string)r.Attribute("r"), out rn)) rn = seqRow + 1;
                        seqRow = rn;
                        all.Add(new KeyValuePair<int, string[]>(rn, ParseRowCells(ns, r, shared)));
                    }
                    if (all.Count == 0) return false;

                    int dataStart = 0;
                    if (includeHeader)
                    {
                        headers = all[0].Value;
                        dataStart = 1;
                    }
                    int dataCount = all.Count - dataStart;
                    if (dataCount <= 0) return false;

                    var merges = ReadMergeRanges(doc, ns);   // 1-based: startCol, startRow, endCol, endRow
                    int lastRowNo = all[all.Count - 1].Key;
                    int blockRows = ReadWorkbookBlockRows(zip);
                    if (blockRows <= 0)
                    {
                        int blockStartRow = lastRowNo;
                        foreach (var m in merges)
                            if (m[3] == lastRowNo && m[1] < lastRowNo && m[1] < blockStartRow) blockStartRow = m[1];
                        blockRows = lastRowNo - blockStartRow + 1;
                    }
                    if (blockRows < 1) blockRows = 1;
                    if (blockRows > maxRows) blockRows = maxRows;
                    if (blockRows > dataCount) blockRows = dataCount;

                    int firstBlockIndex = all.Count - blockRows;
                    int blockFirstRowNo = all[firstBlockIndex].Key;
                    for (int i = firstBlockIndex; i < all.Count; i++) rows.Add(all[i].Value);

                    foreach (var m in merges)
                    {
                        if (m[3] != lastRowNo || m[1] < blockFirstRowNo || m[1] >= m[3]) continue;
                        for (int c = m[0]; c <= m[2]; c++)
                            if (c >= 1) mergedColumns.Add(c - 1);
                    }
                    return rows.Count > 0;
                }
            }
            catch { return false; }
        }

        /// <summary>读合并区域，返回 [startCol, startRow, endCol, endRow]（列/行均从 1 开始）</summary>
        private static List<int[]> ReadMergeRanges(XDocument doc, XNamespace ns)
        {
            var list = new List<int[]>();
            var mergeCells = doc.Root.Element(ns + "mergeCells");
            if (mergeCells == null) return list;
            foreach (var mc in mergeCells.Elements(ns + "mergeCell"))
            {
                string reference = (string)mc.Attribute("ref") ?? "";
                string[] parts = reference.Split(':');
                int c1, r1, c2, r2;
                if (!TryParseCellRef(parts[0], out c1, out r1)) continue;
                if (parts.Length < 2 || !TryParseCellRef(parts[1], out c2, out r2))
                {
                    c2 = c1; r2 = r1;
                }
                list.Add(new[] { c1, r1, c2, r2 });
            }
            return list;
        }

        private static bool TryParseCellRef(string reference, out int col, out int row)
        {
            col = 0; row = 0;
            if (string.IsNullOrEmpty(reference)) return false;
            string s = reference.Trim().ToUpperInvariant();
            int i = 0;
            while (i < s.Length && s[i] >= 'A' && s[i] <= 'Z')
            {
                col = col * 26 + (s[i] - 'A' + 1);
                i++;
            }
            if (i == 0 || i >= s.Length) return false;
            return int.TryParse(s.Substring(i), NumberStyles.Integer, CultureInfo.InvariantCulture, out row) && row > 0;
        }

        /// <summary>
        /// 从 xlsx 里读出表头行和最后一条数据行（主界面“最近一条数据”显示用，不用打开 Excel）。
        /// 读不到/不是有效 xlsx 返回 false。
        /// </summary>
        internal static bool ReadLastDataRow(string path, out string[] headers, out string[] values)
        {
            headers = new string[0];
            values = new string[0];
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;

            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var zip = new ZipArchive(fs, ZipArchiveMode.Read))
                {
                    var entry = zip.GetEntry(SheetPath);
                    if (entry == null || entry.Length == 0) return false;

                    XDocument doc;
                    using (var s = entry.Open()) doc = XDocument.Load(s);
                    if (doc.Root == null) return false;

                    XNamespace ns = doc.Root.Name.Namespace;
                    var sheetData = doc.Root.Element(ns + "sheetData");
                    if (sheetData == null) return false;

                    XElement firstRow = null;
                    XElement lastRow = null;
                    foreach (var r in sheetData.Elements(ns + "row"))
                    {
                        if (firstRow == null) firstRow = r;
                        lastRow = r;
                    }
                    if (lastRow == null) return false;

                    string[] shared = ReadSharedStrings(zip);
                    headers = ParseRowCells(ns, firstRow, shared);
                    values = ParseRowCells(ns, lastRow, shared);
                    if (ReferenceEquals(firstRow, lastRow)) headers = new string[0];
                    return values.Length > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private static string[] ReadSharedStrings(ZipArchive zip)
        {
            var entry = zip.GetEntry("xl/sharedStrings.xml");
            if (entry == null) return null;
            using (var s = entry.Open())
            {
                var doc = XDocument.Load(s);
                if (doc.Root == null) return null;
                XNamespace ns = doc.Root.Name.Namespace;
                return doc.Root.Elements(ns + "si")
                    .Select(si => string.Concat(si.Descendants(ns + "t").Select(t => t.Value)))
                    .ToArray();
            }
        }

        private static string[] ParseRowCells(XNamespace ns, XElement row, string[] shared)
        {
            var list = new List<string>();
            if (row == null) return list.ToArray();

            int maxCol = 0;
            foreach (var c in row.Elements(ns + "c"))
            {
                int ci = CellColumnIndex((string)c.Attribute("r"));
                if (ci > maxCol) maxCol = ci;
            }
            if (maxCol == 0) maxCol = row.Elements(ns + "c").Count();
            for (int i = 0; i < maxCol; i++) list.Add("");

            int seq = 0;
            foreach (var c in row.Elements(ns + "c"))
            {
                int ci = CellColumnIndex((string)c.Attribute("r"));
                if (ci <= 0) ci = ++seq; else seq = ci;
                string val = CellText(ns, c, shared);
                while (list.Count < ci) list.Add("");
                list[ci - 1] = val;
            }
            return list.ToArray();
        }

        private static string CellText(XNamespace ns, XElement c, string[] shared)
        {
            string type = (string)c.Attribute("t") ?? "";
            if (type == "inlineStr")
            {
                var isEl = c.Element(ns + "is");
                return isEl == null ? "" : string.Concat(isEl.Descendants(ns + "t").Select(t => t.Value));
            }

            string v = (string)c.Element(ns + "v") ?? "";
            if (type == "s")
            {
                int idx;
                if (int.TryParse(v, out idx) && shared != null && idx >= 0 && idx < shared.Length)
                    return shared[idx] ?? "";
                return "";
            }
            return v;
        }
    }
}
