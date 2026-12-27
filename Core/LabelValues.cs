using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace PlcZebraTool
{
    /// <summary>
    /// 标签字段映射的取值规则。打印（ZebraPrinter）和预览（ZplRender）共用这一份，
    /// 保证“预览看到的”和“打出来的”是同一套值。
    ///
    /// 模板里每个 ^FN 号对应一行映射（LabelField），值从哪来由 LabelSource 决定：
    ///   Segment              —— 条码数据字段里的某一个（按字段名取）。产品标签最常用：一个 ^FN 对应一个字段。
    ///   DateTime / Date / Time —— 本机时间
    ///   Fixed                —— 固定文本
    /// </summary>
    internal static class LabelValues
    {
        /// <summary>按映射规则算出一个字段的值</summary>
        internal static string Resolve(LabelField f, IDictionary<string, string> segments, DateTime now)
        {
            if (f == null) return "";
            switch (f.Source)
            {
                case LabelSource.Segment: return Find(segments, f.SegmentName);
                case LabelSource.DateTime: return AppTime.Format(now, "yyyy-MM-dd HH:mm:ss");
                case LabelSource.Date: return AppTime.Format(now, "yyyyMMdd");
                case LabelSource.Time: return AppTime.Format(now, "HH:mm:ss");
                default: return f.Text ?? "";
            }
        }

        /// <summary>按段名取一段的值：忽略大小写和首尾空格；找不到返回空串</summary>
        internal static string Find(IDictionary<string, string> segments, string name)
        {
            if (segments == null || string.IsNullOrEmpty(name)) return "";
            string v;
            return segments.TryGetValue(name.Trim(), out v) ? (v ?? "") : "";
        }

        /// <summary>算出模板里所有 ^FN 的值：键是 ^FN 号</summary>
        internal static Dictionary<int, string> Build(LabelTemplate tpl,
            IDictionary<string, string> segments, DateTime now)
        {
            var d = new Dictionary<int, string>();
            if (tpl == null || tpl.Fields == null) return d;
            foreach (var f in tpl.Fields)
            {
                if (f == null || f.Number <= 0) continue;
                d[f.Number] = Resolve(f, segments, now);
            }
            return d;
        }

        /// <summary>
        /// 打印前检查字段映射：选了 Segment 的字段，引用的条码段必须在【设置 → 条码打印】里存在并且已启用。
        /// 返回 null 表示没问题；否则返回错误说明——这种情况不打印，免得打出一张缺内容的标签。
        /// </summary>
        internal static string Validate(LabelTemplate tpl, IEnumerable<DataField> segments)
        {
            if (tpl == null || tpl.Fields == null) return null;
            foreach (var f in tpl.Fields)
            {
                if (f == null || f.Source != LabelSource.Segment) continue;
                if (string.IsNullOrWhiteSpace(f.SegmentName))
                    return Lang.F("w.mapSegEmpty", f.Number);
                if (CanonicalName(segments, f.SegmentName) == null)
                    return Lang.F("w.mapSegMissing", f.Number, f.SegmentName ?? "");
            }
            return null;
        }

        /// <summary>在段列表里找同名段（忽略大小写），返回它的标准写法；找不到返回 null</summary>
        internal static string CanonicalName(IEnumerable<DataField> segments, string name)
        {
            if (segments == null || string.IsNullOrEmpty(name)) return null;
            string key = name.Trim();
            foreach (var seg in segments)
            {
                if (seg == null || !seg.Enabled) continue;
                if (string.Equals((seg.Name ?? "").Trim(), key, StringComparison.OrdinalIgnoreCase))
                    return (seg.Name ?? "").Trim();
            }
            return null;
        }

        /// <summary>
        /// 把“段 + 读到的值”变成查找表：段名 → 值。只含启用的段；同名段以第一个为准。
        /// </summary>
        internal static Dictionary<string, string> ToLookup(
            IEnumerable<KeyValuePair<DataField, string>> read)
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (read == null) return d;
            foreach (var p in read)
            {
                if (p.Key == null || !p.Key.Enabled) continue;
                string name = (p.Key.Name ?? "").Trim();
                if (name.Length == 0 || d.ContainsKey(name)) continue;
                d[name] = p.Value ?? "";
            }
            return d;
        }

        /// <summary>
        /// 预览 / 测试打印用的示例段值：上次真正打印读到的值优先（看得最真实），
        /// 上次没有的段用模拟数据补（规则见 Core\SimulationSource）。
        /// </summary>
        internal static Dictionary<string, string> SampleSegments(IEnumerable<DataField> segments,
            IDictionary<string, string> last, StationConfig station = null)
        {
            var sim = new SimulationSource();
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (segments == null) return d;
            foreach (var seg in segments)
            {
                if (seg == null || !seg.Enabled) continue;
                string name = (seg.Name ?? "").Trim();
                if (name.Length == 0) continue;
                string v;
                d[name] = (last != null && last.TryGetValue(name, out v)) ? (v ?? "") : (sim.Field(seg, station) ?? "");
            }
            return d;
        }

        /// <summary>
        /// 内联模板里写了 ^FN 号但后面没跟 ^FD 的（例如 ^FO60,15^A0N,15,15^FN1^FS），
        /// 按字段映射在 ^FN 后面补上 ^FD值。已经带 ^FD 的（召回存储格式 ^XF 的写法）不动。
        /// </summary>
        internal static string FillInlineFn(string zpl, IDictionary<int, string> fields)
        {
            if (string.IsNullOrEmpty(zpl) || fields == null || fields.Count == 0) return zpl;

            // 从后往前插，前面算好的位置不会因为插入而错位
            var matches = Regex.Matches(zpl, @"\^FN(\d+)");
            for (int i = matches.Count - 1; i >= 0; i--)
            {
                Match m = matches[i];
                int n;
                if (!int.TryParse(m.Groups[1].Value, out n)) continue;

                string v;
                if (!fields.TryGetValue(n, out v)) continue;

                int fs = zpl.IndexOf("^FS", m.Index + m.Length, StringComparison.OrdinalIgnoreCase);
                int fd = zpl.IndexOf("^FD", m.Index + m.Length, StringComparison.OrdinalIgnoreCase);
                if (fd >= 0 && (fs < 0 || fd < fs)) continue;   // 这个字段已经带了数据

                zpl = zpl.Insert(m.Index + m.Length, "^FD" + ZebraPrinter.EscapeFd(v));
            }
            return zpl;
        }
    }
}
