using System;
using System.Collections.Generic;

namespace PlcZebraTool
{
    /// <summary>
    /// 条码字段读取：把配置里启用的条码字段读出来（每段只读一次 PLC），顺序和值都保留。
    /// 只负责读值，不拼完整条码、不打印——读到的值交给标签字段映射按字段名取值，
    /// 打印交给 Core\ZebraPrinter。
    /// </summary>
    internal static class BarcodeEngine
    {
        /// <summary>
        /// 把每个启用的条码字段读出来（每段只读一次 PLC），每段取值后去首尾空格。
        /// 返回的列表按配置顺序排列，供标签字段映射按段名取值。
        /// </summary>
        internal static List<KeyValuePair<DataField, string>> ReadValues(
            IEnumerable<DataField> segments, Func<DataField, string> read)
        {
            var list = new List<KeyValuePair<DataField, string>>();
            if (segments == null || read == null) return list;
            foreach (var seg in segments)
            {
                if (seg == null || !seg.Enabled) continue;
                list.Add(new KeyValuePair<DataField, string>(seg, (read(seg) ?? "").Trim()));
            }
            return list;
        }
    }
}
