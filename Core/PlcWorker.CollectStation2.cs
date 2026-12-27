using System;
using System.Collections.Generic;
using System.Globalization;

namespace PlcZebraTool
{
    public partial class PlcWorker
    {
        /// <summary>第二站每次采集最多写入的产品行数（对应 SN1~SN4）</summary>
        private const int Station2MaxRows = 4;

        /// <summary>
        /// 第二站数据采集：
        ///   1) 读一次“产品数量”，1~4 按实际行数；读到 0 / 失败 / &gt;4 时按 4 行；
        ///   2) 读 4 个条码点位（实时读取）：名称恰好是 SN1~SN4 时，每行按第一站规则拆成固定五列；
        ///      名称是其他值（例如 Code1~Code4）时不拆分，整串写入一列，表头取名称去掉末尾序号后的部分（例如 Code）；
        ///      4 条点位全部未启用时，两者都不生成任何条码列；
        ///   3) 读产品数据字段，每个字段只读一次：勾选“合并”的列跨本记录块的多行合并，
        ///      未勾选的列在每一行写入同一个值；
        ///   4) 返回一次采集的完整记录块，由后台线程一次写入 Excel。
        /// </summary>
        private string PrepareCsvRowStation2(out string filePath, out List<string> headers,
            out List<List<string>> rows, out List<int> mergeColumns)
        {
            filePath = "";
            headers = new List<string>();
            rows = new List<List<string>>();
            mergeColumns = new List<int>();

            try
            {
                if (_simMode && _simCollectFail) { _simCollectFail = false; return Lang.T("w.simForcedFail"); }

                var csv = _cfg.Csv;
                var qtyField = csv.QuantityField;
                var snFields = EnsureStation2SnFields(csv.SnFields);

                // SN 点位只能在【设置 → 数据采集】表格里填写；启用了但没填 DB 号的视为未配置，直接报错避免乱读
                foreach (var sf in snFields)
                {
                    if (sf == null || !sf.Enabled) continue;
                    if (sf.Area == PlcArea.DB && sf.DbNumber <= 0)
                        return Lang.F("w.s2SnNotConfigured", sf.Name ?? "");
                }

                var productFields = new List<DataField>();
                if (csv.Fields != null)
                {
                    foreach (var f in csv.Fields)
                        if (f != null && f.Enabled) productFields.Add(f);
                }

                // 一次性批量读：数量 + 4 个 SN 点位 + 产品字段（同一 DB 合并报文）
                var readList = new List<DataField>();
                if (qtyField != null && qtyField.Enabled) readList.Add(qtyField);
                foreach (var sf in snFields) if (sf != null && sf.Enabled) readList.Add(sf);
                readList.AddRange(productFields);
                var snapshot = ReadFieldSnapshot(readList);

                int rowCount = Station2MaxRows;
                if (qtyField != null && qtyField.Enabled)
                {
                    string qtyRaw = (SnapshotValue(snapshot, qtyField) ?? "").Trim();
                    int parsed;
                    if (int.TryParse(qtyRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed)
                        && parsed >= 1 && parsed <= Station2MaxRows)
                    {
                        rowCount = parsed;
                    }
                    else
                    {
                        rowCount = Station2MaxRows;
                        _log(Lang.F("w.s2QtyFallback", qtyRaw), false);
                    }
                }
                else
                {
                    rowCount = Station2MaxRows;
                    _log(Lang.F("w.s2QtyFallback", ""), false);
                }

                // 4 条条码点位全部未勾选“启用”时，行里没有条码数据：不生成任何条码列，只保存后面的产品数据字段
                bool hasSnColumns = false;
                foreach (var sf in snFields)
                    if (sf != null && sf.Enabled) { hasSnColumns = true; break; }

                // 只有 4 个点位名称恰好是 SN1~SN4 时才拆成固定五列；其他名称（如 Code1~Code4）整串一列，表头去掉末尾序号
                bool splitSn = IsStation2SnSplitNames(snFields);

                // 表头：有启用的条码点位时按规则加 SN 五列或单个条码列 + 产品数据字段；否则只有产品数据字段（按界面顺序）
                if (hasSnColumns)
                {
                    if (splitSn) headers.AddRange(CsvExporter.SnColumnHeaders);
                    else headers.Add(Station2BarcodeHeader(snFields));
                }
                int col = headers.Count;
                foreach (var f in productFields)
                {
                    headers.Add(CsvExporter.FieldHeader(f));
                    if (f.MergeRows) mergeColumns.Add(col);
                    col++;
                }

                // 组装本次的 N 行
                for (int r = 0; r < rowCount; r++)
                {
                    var row = new List<string>();

                    if (hasSnColumns)
                    {
                        string snRaw = "";
                        if (r < snFields.Count && snFields[r] != null && snFields[r].Enabled)
                            snRaw = (SnapshotValue(snapshot, snFields[r]) ?? "").Trim();

                        if (splitSn)
                        {
                            bool parsed;
                            string[] snParts = CsvExporter.SplitSn(snRaw, out parsed);
                            if (!parsed && snRaw.Length > 0)
                                _log(Lang.F("w.snSplitFail", snRaw), true);
                            row.AddRange(snParts);
                        }
                        else
                        {
                            row.Add(snRaw);
                        }
                    }

                    foreach (var f in productFields)
                    {
                        string value = CsvExporter.ApplyFactor(f, SnapshotValue(snapshot, f));
                        // 合并列只在第一行写值，后续行留空，由 Excel 的 mergeCells 合并显示
                        if (f.MergeRows && r > 0) value = "";
                        row.Add(value);
                    }
                    rows.Add(row);
                }

                filePath = ResolveCsvPath(csv);
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 只有 4 个条码点位名称恰好是 SN1、SN2、SN3、SN4（顺序不限、忽略大小写和首尾空格）时才拆分五列；
        /// 其它名称（例如 Code1~Code4）都不拆分，整串写一列。
        /// </summary>
        private static bool IsStation2SnSplitNames(IList<DataField> snFields)
        {
            if (snFields == null || snFields.Count != Station2MaxRows) return false;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var f in snFields)
            {
                if (f == null) return false;
                string n = (f.Name ?? "").Trim();
                if (n.Length != 3
                    || !n.StartsWith("SN", StringComparison.OrdinalIgnoreCase)
                    || n[2] < '1' || n[2] > '4')
                    return false;
                if (!seen.Add(n)) return false;
            }
            return seen.Count == Station2MaxRows;
        }

        /// <summary>
        /// 不拆分时条码列的表头：取条码点位名称去掉末尾序号（例如 Code1~Code4 → Code）。
        /// 取不到合法名称时退回 “Code”。
        /// </summary>
        private static string Station2BarcodeHeader(IList<DataField> snFields)
        {
            if (snFields != null)
            {
                foreach (var f in snFields)
                {
                    if (f == null) continue;
                    string name = (f.Name ?? "").Trim();
                    int end = name.Length;
                    while (end > 0 && char.IsDigit(name[end - 1])) end--;
                    string baseName = name.Substring(0, end).Trim();
                    if (baseName.Length > 0) return baseName;
                }
            }
            return "Code";
        }

        /// <summary>第二站 SN 点位固定按 4 行处理：缺少的补未启用的空占位行，多的截掉</summary>
        private static List<DataField> EnsureStation2SnFields(List<DataField> configured)
        {
            var list = new List<DataField>();
            if (configured != null)
            {
                foreach (var f in configured)
                    if (f != null) list.Add(f);
            }
            while (list.Count < Station2MaxRows)
            {
                int no = list.Count + 1;
                list.Add(new DataField
                {
                    Name = "SN" + no, Unit = "", Enabled = false, Area = PlcArea.DB,
                    DbNumber = 0, ByteOffset = 0, DataType = FieldType.String,
                    Length = 254, BitOffset = 0, Factor = 1
                });
            }
            if (list.Count > Station2MaxRows)
                list.RemoveRange(Station2MaxRows, list.Count - Station2MaxRows);
            return list;
        }
    }
}
