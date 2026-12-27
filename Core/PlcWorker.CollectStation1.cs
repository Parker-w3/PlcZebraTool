using System;
using System.Collections.Generic;

namespace PlcZebraTool
{
    public partial class PlcWorker
    {
        /// <summary>
        /// 第一站数据采集：沿用现有“字段列表”模式——读一次产品数据字段并组装成一行。
        /// 第一站流程已固定，第二站改动不要动这个文件。
        /// </summary>
        private string PrepareCsvRowStation1(out string filePath, out List<string> headers, out List<string> values)
        {
            filePath = "";
            headers = new List<string>();
            values = new List<string>();

            try
            {
                if (_simMode && _simCollectFail) { _simCollectFail = false; return Lang.T("w.simForcedFail"); }

                // 字段先一次性批量读好（同一 DB 只发一次报文）；表头、SN 拆五列、单位换算都在 CsvExporter 里
                var fieldSnapshot = ReadFieldSnapshot(_cfg.Csv.Fields);
                CsvExporter.BuildRow(_cfg.Csv.Fields, f => SnapshotValue(fieldSnapshot, f), headers, values,
                    raw => _log(Lang.F("w.snSplitFail", raw), true));

                if (headers.Count == 0) return Lang.T("w.noFields");

                filePath = ResolveCsvPath(_cfg.Csv);
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
