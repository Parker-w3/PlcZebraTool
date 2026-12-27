using System;
using System.Collections.Generic;
using System.Globalization;

namespace PlcZebraTool
{
    /// <summary>界面语言</summary>
    public enum UiLang { Zh, En }

    /// <summary>
    /// 界面文字的中英文对照表。所有界面上的字都从这里取，切换语言时立刻刷新。
    /// 键名和设计器里的控件名一一对应（去掉前面的下划线），例如 _btnConnect → "btnConnect"，
    /// 卡片的标题/说明用 "控件名.Title" / "控件名.Hint"。
    /// </summary>
    public static class Lang
    {
        /// <summary>当前语言，默认中文</summary>
        public static UiLang Current = UiLang.Zh;

        public static bool IsEn { get { return Current == UiLang.En; } }

        /// <summary>存到配置文件里的语言代码</summary>
        public static string Code { get { return Current == UiLang.En ? "en" : "zh"; } }

        private static readonly Dictionary<string, string> Zh = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> En = new Dictionary<string, string>();

        private static void A(string key, string zh, string en)
        {
            Zh[key] = zh;
            En[key] = en;
        }

        static Lang()
        {
            // ---------- 顶部标题 ----------
            A("lblTitle", "PLC 条码打印 / 数据采集", "PLC Barcode / Data Collection");
            A("plcPill", "未连接", "Not connected");

            // ---------- PLC 连接卡片 ----------
            A("cardPlc.Title", "PLC 连接", "PLC connection");
            A("cardPlc.Hint", "点【连接】后才会开始通讯", "Communication starts after you click Connect");
            A("lblIp", "IP 地址", "IP address");
            A("lblRack", "机架", "Rack");
            A("lblSlot", "插槽", "Slot");
            A("lblCpu", "CPU", "CPU");
            A("btnConnect", "连接", "Connect");
            A("btnDisconnect", "断开", "Disconnect");
            A("chkAutoConnect", "掉线自动重连", "Auto-reconnect");

            // ---------- 打印机卡片 ----------
            A("cardPrinter.Title", "Zebra 打印机", "Zebra Printer");
            A("cardPrinter.Hint", "驱动 RAW 或网络 9100", "Driver RAW or network port 9100");
            A("lblMode", "方式", "Mode");
            A("lblPrinter", "打印机 / IP", "Printer / IP");
            A("lblPort", "端口", "Port");
            A("btnRefresh", "刷新", "Refresh");
            A("btnTestPrint", "测试打印", "Test print");
            A("btnTestConn", "测试连接", "Test link");
            A("lblPrinterIp", "打印机 IP", "Printer IP");
            A("lblPrinterName", "打印机名称", "Printer name");
            A("lblPrnStatus", "未测试", "Not tested");
            A("prn.idle", "未测试", "Not tested");
            A("prn.ok", "连接正常", "Connected");
            A("prn.fail", "连接失败", "Failed");
            A("mode.driver", "Windows 驱动", "Windows driver");
            A("mode.network", "网络 (TCP)", "Network (TCP)");

            // ---------- 页签 ----------
            A("tabRun", "运行", "Run");
            A("tabSetup", "设置", "Setup");
            A("tabLabel", "标签模板", "Labels");
            A("log.cfgRepaired", "配置里有非法字符，已自动修复并保存：{0}", "Config had invalid characters, repaired and saved: {0}");
            A("log.cfgBroken", "配置读取失败，已备份原文件并回退默认：{0}", "Config unreadable, backed up and reset to defaults: {0}");

            // ---------- 运行页 ----------
            A("cardRunSeg.Title", "条码打印", "Barcode printing");
            A("cardRunSeg.Hint", "读取 PLC 字段并打印标签", "Reads PLC fields and prints the label");
            A("cardRunCsv.Title", "数据采集", "Data collection");
            A("cardRunCsv.Hint", "读取产品数据，自动保存到文件", "Reads product data and saves it to a file");
            A("run.needConnect", "未连接", "Not connected");
            A("run.station", "第{0}站 · {1}    功能：{2}", "Station {0} - {1}    Functions: {2}");
            A("run.featCollect", "数据采集", "Data collection");
            A("run.featBarcode", "条码打印", "Barcode printing");
            A("run.featNone", "本站未启用功能", "no function enabled");
            A("run.featSwitchedOff", "功能已关闭", "switched off");
            A("cardStation.Title", "本机站点", "This station");
            A("lblStation", "本机所在站", "Station");
            A("lblStationHint", "每站各有一套配置，按站切换后编辑，改完点【保存配置】。", "Each station has its own settings. Switch station, edit, then press Save.");
            A("colStNo", "站号", "No.");
            A("colStName", "站名", "Name");
            A("colStCollect", "数据采集", "Data collection");
            A("colStBarcode", "条码打印", "Barcode printing");
            A("btnAddStation", "新增站", "Add");
            A("btnDelStation", "删除站", "Remove");
            A("set.stationNone", "无功能", "none");
            A("set.stationItem", "第{0}站  {1}    [{2}]", "Station {0}  {1}    [{2}]");
            A("set.curStation", "当前站：第{0}站 {1}", "Current station: {0} {1}");
            A("log.stationChanged", "本机站点已改为：第{0}站 {1}", "This PC now runs station {0} {1}");
            A("run.simMode", "模拟模式：用下方按钮触发流程", "Simulation: trigger with the buttons below");
            A("run.waitRequest", "等待 PLC 请求 {0}", "Waiting for PLC request {0}");
            A("run.waitCollect", "等待采集信号 {0}", "Waiting for collect signal {0}");
            A("run.willSave", "尚未保存，将写入：{0}", "Not saved yet, will write to: {0}");
            A("run.noBarcode", "还没有打印过标签", "No label printed yet");
            A("lblBigCap", "最近打印的标签", "Last printed label");
            A("lblCsvCap", "数据文件", "Data file");
            A("lblRecCap", "最近一条数据", "Latest record");
            A("rec.none", "还没有采集到数据", "No record collected yet");
            A("rec.blockCap", "最近一次采集（{0} 行）", "Latest record ({0} rows)");
            A("colRecField", "字段", "Field");
            A("colRecRow1", "第1行", "Row 1");
            A("colRecRow2", "第2行", "Row 2");
            A("colRecRow3", "第3行", "Row 3");
            A("colRecRow4", "第4行", "Row 4");

            // ---------- 分组框标题（工业风用 GroupBox，键名 = 控件名去掉下划线） ----------
            A("cardRunSeg", "条码打印", "Barcode printing");
            A("cardRunCsv", "数据采集", "Data collection");
            A("cardDevice", "设备连接", "Device connection");
            A("dev.grpPlc", "PLC 连接（西门子 S7）", "PLC connection (Siemens S7)");
            A("dev.grpPrinter", "Zebra 打印机", "Zebra printer");
            A("cardSegGrid", "条码数据字段", "Barcode data fields");
            A("cardFields", "产品数据字段", "Product data fields");
            A("cardHs", "握手信号点位", "Handshake signals");
            A("cardZpl", "ZPL 打印模板", "ZPL template");
            A("cardCsvSet", "Excel 保存设置", "Excel settings");

            // ---------- 设置页 ----------
            A("cardDevice.Title", "设备连接", "Device connection");            A("cardHs.Title", "握手信号点位", "Handshake signals");
            A("cardHs.Hint", "请求位 PLC 写 ｜ 忙碌 / 完成 / 结果字 上位机写",
                             "Request: PLC writes | Busy / Done / Result: HMI writes");
            A("lblSegHsTag", "条码打印", "Barcode printing");
            A("lblCsvHsTag", "数据采集", "Data collection");

            // ---------- 心跳 i_heart ----------
            A("lblHeartInt", "心跳间隔(ms)", "Interval (ms)");

            // ---------- 日志折叠 ----------
            A("log.expand", "运行日志 ▾", "Runtime log ▾");
            A("log.collapse", "运行日志 ▴", "Runtime log ▴");

            // ---------- 条码打印工具条 ----------
            A("chkSegEnabled", "启用", "Enable");
            A("lblCopies", "份数", "Copies");
            A("btnReadPreview", "手动读取预览", "Preview");
            A("btnPrint", "手动打印", "Print now");
            A("btnAddSeg", "新增", "Add");
            A("btnDelSeg", "删除", "Del");
            A("btnUp", "上移", "Up");
            A("btnDown", "下移", "Down");

            // ---------- 条码段表格 ----------
            A("cardSegGrid.Title", "条码数据字段", "Barcode data fields");
            A("cardSegGrid.Hint", "每个字段从 PLC 读一次，读到后写一行 Excel，并可在标签模板里按字段名选用", "Each field is read once, written as one Excel row and usable in label templates");
            A("colSegEnabled", "启用", "Use");
            A("colSegName", "名称", "Name");
            A("colSegArea", "区域", "Area");
            A("colSegDb", "DB号", "DB");
            A("colSegOffset", "字节", "Byte");
            A("colSegType", "类型", "Type");
            A("colSegLen", "长", "Len");
            A("colSegBit", "位", "Bit");

            // ---------- 条码打印握手 ----------
            A("cardSegHs.Title", "握手信号点位", "Handshake signals");
            A("cardSegHs.Hint", "请求位 PLC 写 ｜ 忙碌 / 完成 / 结果字 上位机写",
                                  "Request: PLC writes | Busy / Done / Result: HMI writes");
            A("colSegHsName", "信号名称", "Signal");
            A("colSegHsEnabled", "启用", "Use");
            A("colSegHsArea", "区域", "Area");
            A("colSegHsDb", "DB号", "DB");
            A("colSegHsOffset", "字节", "Byte");
            A("colSegHsBit", "位", "Bit");

            // ---------- ZPL 模板 ----------
            A("cardZpl.Title", "ZPL 打印模板", "ZPL template");
            A("cardZpl.Hint", "", "");
            A("zplTip", "占位符：{datetime} 时间 ｜ {copies} 份数；条码内容用 ^FN 字段映射",
                        "Placeholders: {datetime} | {copies}; barcode content uses ^FN field mapping");
            A("btnRestoreZpl", "恢复默认", "Default");

            // ---------- 数据采集工具条 ----------
            A("chkCsvEnabled", "启用", "Enable");
            A("btnAddFld", "新增行", "Add row");
            A("btnDelFld", "删除行", "Delete row");
            A("btnManualCsv", "单次采集", "Collect once");
            A("cardSim", "模拟测试", "Simulation");
            A("cardRunStatus", "设备状态", "Device status");
            A("run.deviceInfo", "PLC {0}  ·  IP {1}  ·  机架 {2} / 插槽 {3}", "PLC {0}  ·  IP {1}  ·  Rack {2} / Slot {3}");
            A("btnDebug", "调试工具", "Debug tools");
            A("btnDebugHide", "收起调试", "Hide debug");
            A("lblSaveHint", "改完记得点右侧【保存配置】，否则不生效", "Click Save on the right, otherwise changes are lost");
            A("settings.title", "设置", "Settings");
            A("tabDev", "设备连接", "Device");
            A("tabHs", "握手信号", "Handshake signals");
            A("tabJob1", "条码打印", "Barcode printing");
            A("tabJob2", "数据采集", "Data collection");
            A("tabJob2S1", "数据采集（第一站）", "Data collection (Station 1)");
            A("tabJob2S2", "数据采集（第二站）", "Data collection (Station 2)");
            A("cardCollectS2", "产品数量与条码行", "Quantity & barcode rows");
            A("lblQtyTag", "产品数量(1~4)", "Quantity (1-4)");
            A("chkQtyEnabled", "启用", "Use");
            A("lblQtyArea", "区域", "Area");
            A("lblQtyDb", "DB号", "DB");
            A("lblQtyOffset", "字节", "Byte");
            A("lblQtyType", "类型", "Type");
            A("lblQtyLen", "长度", "Len");
            A("lblQtyBit", "位", "Bit");
            A("snRowFmt", "第{0}行", "Row {0}");
            A("lblCsvHintS2", "每个字段只读一次；勾选“合并”跨行合并，未勾选每行填同一个值；文件名可用 {yyyy}{MM}{dd}，自动保存为 .xlsx。",
                              "Each field is read once; merged columns span the rows, others repeat on every row; file name may contain {yyyy}{MM}{dd}; saved as .xlsx.");
            A("tabSim", "调试", "Debug");
            A("setup.savedAt", "已保存 {0}", "Saved at {0}");
            A("chkSim", "模拟模式", "Simulation mode");
            A("btnSimStart", "模拟启动信号", "Sim start");
            A("btnSimCollect", "模拟采集请求", "Sim collect");
            A("btnSimBarcode", "模拟条码请求", "Sim barcode");
            A("chkSimPrint", "模拟时也真打印", "Print in simulation");
            A("lblSimHint", "勾选后不连 PLC，用本地假数据跑流程，便于调试。", "Runs the flow with local sample data, no PLC needed.");
            A("cardGuide", "使用说明", "Quick guide");
            A("lblGuide", "1. 上方选本机所在站并勾选本站功能，每台电脑只选自己那一站。\r\n2. 填 PLC 的 IP / 机架 / 插槽并勾“自动连接”，打印机按现场方式配置；改完点右下角【保存配置】。\r\n3. 到【握手信号】页核对各站点位，与 PLC 程序地址一致；到【条码打印】/【数据采集】页维护字段和标签模板。\r\n4. 调试：点【调试工具】勾“模拟模式”，不连 PLC / 打印机也能用按钮跑通启动、心跳、采集、条码及失败流程。",
                "1. Select this PC's station above and tick its functions; each PC picks only its own station.\r\n2. Set PLC IP / rack / slot and tick Auto connect; configure the printer for the site; click Save at the bottom right.\r\n3. On the Handshake tab check points against the PLC program; on Barcode / Collection tabs maintain fields and label templates.\r\n4. Debug: click Debug tools, tick Simulation mode to run start, heartbeat, collect, barcode and failure flows without a PLC or printer.");
            A("cardSimSignals", "信号与流程模拟", "Signal & flow simulation");
            A("btnSimStartReset", "模拟启动复位", "Sim start reset");
            A("btnSimHeartbeat", "模拟心跳翻转", "Sim heartbeat");
            A("btnSimCollectFail", "模拟采集失败", "Sim collect fail");
            A("btnSimBarcodeFail", "模拟条码失败", "Sim barcode fail");
            A("btnSimManualCollect", "手动采集一次", "Collect once");
            A("btnSimManualPrint", "手动打印一次", "Print once");
            A("btnSimResetData", "重置模拟数据", "Reset sim data");
            A("cardSimHelp", "调试说明", "Debug guide");
            A("sim.grpCommon", "公共信号", "Common signals");
            A("sim.grpCollect", "数据采集", "Data collection");
            A("sim.grpBarcode", "条码打印", "Barcode printing");
            A("lblSimHelp", "先勾选“模拟模式（不连 PLC）”，按钮按功能分三组：\r\n\r\n" +
                 "【公共信号】启动信号 / 启动复位：验 homestart 握手与结果置位；心跳翻转：验 i_heart 写入；重置：清空假数据从头调试。\r\n\r\n" +
                 "【数据采集】模拟请求 / 模拟失败：走采集存 Excel 的成功 / 失败分支（错误标志写 false / true）；手动采集：不握手直接跑，查字段配置。\r\n\r\n" +
                 "【条码打印】模拟请求 / 模拟失败：走读字段打印的成功 / 失败分支（错误标志写 false / true）；手动打印：按当前模板直接打，查字段和模板。顶部“模拟时也真打印”勾上才把标签真送打印机，否则只生成内容。\r\n\r\n" +
                 "所有操作只用本地假数据，不访问 PLC。",
                "Tick Simulation mode first - buttons are grouped by function:\r\n\r\n" +
                "[Common signals] Start / start reset: verify the homestart handshake and result; heartbeat: verify i_heart writes; reset: clear fake data.\r\n\r\n" +
                "[Data collection] Sim collect / sim collect fail: run the collect-to-Excel success / failure path (error flag false / true); collect once: skip handshake to check fields.\r\n\r\n" +
                "[Barcode printing] Sim barcode / sim barcode fail: run the read-and-print success / failure path (error flag false / true); print once: print with the current template to check fields. Tick Print in simulation at the top to actually send labels.\r\n\r\n" +
                "All actions use local fake data only - the PLC is never accessed.");

            // ---------- 产品数据表格 ----------
            A("cardFields.Title", "产品数据字段", "Product data fields");
            A("cardFields.Hint", "每一行对应 Excel 的一列；名称为 SN 的那一行会自动拆成 Model / Serial / Julian Date / Day Time / Sleeve adjustment 五列",
                                  "Each row is one Excel column; the row named SN is split into Model / Serial / Julian Date / Day Time / Sleeve adjustment");
            A("colFldEnabled", "启用", "Use");
            A("colFldName", "列名", "Column");
            A("colFldUnit", "单位", "Unit");
            A("colFldFactor", "系数", "Factor");
            A("colFldArea", "区域", "Area");
            A("colFldDb", "DB号", "DB");
            A("colFldOffset", "字节", "Byte");
            A("colFldType", "类型", "Type");
            A("colFldLen", "长", "Len");
            A("colFldBit", "位", "Bit");
            A("colFldMerge", "合并", "Merge");
            A("colSnRow", "条码名称", "Barcode name");
            A("colSnEnabled", "启用", "Use");
            A("colSnArea", "区域", "Area");
            A("colSnDb", "DB号", "DB");
            A("colSnOffset", "字节", "Byte");
            A("colSnType", "类型", "Type");
            A("colSnLen", "长度", "Len");
            A("colSnBit", "位", "Bit");

            // ---------- 数据采集握手 ----------
            A("cardCsvHs.Title", "握手信号点位", "Handshake signals");
            A("cardCsvHs.Hint", "", "");
            A("csvHsTip", "· 请求位被 PLC 清 0 之后才会处理下一条\r\n· 结果字 0 = 成功，1 = 失败，不用可以取消启用\r\n· 与条码打印点位完全独立，可以用不同的 DB",
                           "· The next request is handled only after the PLC clears the request bit\r\n· Result word: 0 = OK, 1 = fail; clear its Use box if unused\r\n· Independent from job 1 - a different DB can be used");
            A("colCsvHsName", "信号名称", "Signal");
            A("colCsvHsEnabled", "启用", "Use");
            A("colCsvHsArea", "区域", "Area");
            A("colCsvHsDb", "DB号", "DB");
            A("colCsvHsOffset", "字节", "Byte");
            A("colCsvHsBit", "位", "Bit");

            // ---------- 握手表：新增/删除行、角色列、删除提示 ----------
            A("btnAddSegHs", "新增行", "Add row");
            A("btnDelSegHs", "删除行", "Delete row");
            A("btnAddCsvHs", "新增行", "Add row");
            A("btnDelCsvHs", "删除行", "Delete row");
            A("colSegHsRole", "绑定角色", "Bound role");
            A("colCsvHsRole", "绑定角色", "Bound role");
            A("hs.extraRole", "（额外）", "(Extra)");
            A("hs.customName", "自定义", "Custom");
            A("hs.cannotDeleteTitle", "不能删除", "Cannot delete");
            A("hs.cannotDelete", "这一行绑定了固定信号（{0}），是 PLC 握手必需的，不能删除。\r\n" +
                                 "如果现场没有这个信号，把这行的“启用”列取消勾选即可，程序会自动跳过它。",
                                "This row is bound to a fixed signal ({0}) required by the PLC handshake and cannot be deleted.\r\n" +
                                "If the signal is not used on site, clear the \"Use\" checkbox on this row and the program will skip it automatically.");

            // ---------- CSV 设置 ----------
            A("cardCsvSet.Title", "Excel 保存设置", "Excel settings");
            A("cardCsvSet.Hint", "", "");
            A("lblCsvDir", "目录", "Folder");
            A("btnBrowse", "浏览…", "Browse…");
            A("lblCsvName", "文件名", "File name");
            A("chkAppend", "追加写入", "Append");
            A("chkHeader", "包含表头", "Include header");
            A("lblCsvHint", "文件名可用 {yyyy}{MM}{dd} 表示日期，时间取本机时间，自动保存为 .xlsx。", "File name may contain {yyyy}{MM}{dd}; saved as .xlsx automatically.");

            // ---------- 日志 / 底栏 ----------
            A("cardLog.Title", "运行日志", "Runtime log");
            A("cardLog.Hint", "", "");
            A("btnClearLog", "清空", "Clear");
            A("btnOpenLog", "打开日志目录", "Log folder");
            A("lblLast", "当前模板：—", "Current template: —");
            A("btnReload", "重新加载配置", "Reload config");
            A("btnSave", "保存配置", "Save config");
            A("last.prefix", "当前模板：", "Current template: ");

            // ---------- 状态胶囊 ----------
            A("status.disconnected", "未连接", "Not connected");
            A("status.sim", "模拟中", "Simulation");
            A("status.connecting", "连接中…", "Connecting…");
            A("status.connected", "已连接", "Connected");
            A("status.failed", "连接失败", "Connect failed");

            // ---------- 主界面日志 ----------
            A("log.started", "程序已启动", "Program started");
            A("log.needIp", "请先填写 PLC 的 IP 地址", "Please enter the PLC IP address first");
            A("log.testPrint", "测试打印已发送：{0}", "Test label sent: {0}");
            A("log.testPrintFail", "测试打印失败：{0}", "Test print failed: {0}");
            A("log.selfTest", "已发送测试标签到 {0}，请确认打印机出纸", "Self-test label sent to {0}");
            A("log.plcNotConnected", "PLC 未连接：请先点【连接】", "PLC not connected - click Connect first");
            A("log.saved", "配置已保存：{0}", "Config saved: {0}");
            A("log.saveFail", "保存配置失败：{0}", "Failed to save config: {0}");
            A("log.reloaded", "配置已重新加载：{0}", "Config reloaded: {0}");
            A("log.reloadFail", "重新加载配置失败：{0}", "Failed to reload config: {0}");
            A("log.openDirFail", "打开目录失败：{0}", "Failed to open the folder: {0}");
            A("log.printerListFail", "读取打印机列表失败：{0}", "Failed to read the printer list: {0}");
            A("log.langChanged", "界面语言：{0}", "UI language: {0}");
            A("folder.csv", "选择 Excel 文件保存目录", "Select the Excel output folder");

            // ---------- 后台线程日志 ----------
            A("w.disconnected", "已断开 PLC 连接", "PLC disconnected");
            A("w.connected", "PLC 已连接：{0}（机架 {1}，插槽 {2}）", "PLC connected: {0} (rack {1}, slot {2})");
            A("w.connectFail", "PLC 连接失败：{0}{1}", "PLC connection failed: {0}{1}");
            A("w.retryTail", "，将在 {0} 秒后自动重试", ", retrying in {0} s");
            A("w.noAutoTail", "（未开启自动重连，请检查后手动再点连接）",
                             " (auto-reconnect is off; check the PLC and click Connect again)");
            A("w.commError", "通讯异常：{0}", "Communication error: {0}");
            A("w.initHsItemFail", "握手点位初始化失败（{0}）：{1}", "Handshake reset failed ({0}): {1}");
            A("w.pollError", "轮询出错（保持连接，连续失败才重连）：{0}", "Polling error (connection kept, reconnect only after repeated failures): {0}");
            A("w.barcodeReq", "检测到条码打印请求", "Barcode print request received");
            A("w.barcodeOk", "标签已打印：{0}", "Label printed: {0}");
            A("w.barcodeFail", "条码处理失败：{0}", "Barcode job failed: {0}");
            A("w.labelSignal", "Labels 信号指定标签模板：{0}（已设为当前模板）", "Labels signal selected label template: {0} (set as active)");
            A("w.labelSignalUnknown", "Labels 信号读到的模板名“{0}”不存在，沿用当前模板“{1}”",
                                     "Label template \"{0}\" from Labels signal not found, using current template \"{1}\"");
            A("w.labelSent", "已下发标签模板到打印机：{0}", "Label template sent to printer: {0}");
            A("w.manualPrintOk", "手动打印成功，模板：{0}", "Manual print OK, template: {0}");
            A("w.manualReadOk", "手动读取成功，模板：{0}", "Manual read OK, template: {0}");
            A("w.manualFail", "手动执行失败：{0}", "Manual run failed: {0}");
            A("w.startSignal", "收到启动信号 homestart_singal = 1：已清除 ReadError_add，已回写 homestart_result = 1",
                               "Start signal homestart_singal = 1: ReadError_add cleared, homestart_result = 1");
            A("w.mapSegMissing", "标签字段 ^FN{0} 取的条码字段“{1}”不存在或未启用，已取消打印，请检查【标签模板 → 字段映射】",
                                 "Label field ^FN{0} uses barcode segment \"{1}\" which does not exist or is disabled; print cancelled - check Label Library field mapping");
            A("w.mapSegEmpty", "标签字段 ^FN{0} 还没有选择条码字段，已取消打印，请检查【标签模板 → 字段映射】",
                               "Label field ^FN{0} has no barcode field selected; print cancelled - check Label Library field mapping");
            A("w.collectReq", "收到采集信号 Readsignal = 1，开始采集产品数据",
                              "Collect signal Readsignal = 1, reading product data");
            A("w.csvOk", "数据已保存：{0}", "Data saved: {0}");
            A("w.snSplitFail", "SN 格式无法识别，已整段写入 Model 列：{0}", "SN format not recognized, written to Model column: {0}");
            A("w.csvFail", "数据保存失败：{0}", "Failed to save data: {0}");
            A("w.s2QtyFallback", "第二站数量字段读取无效（值：“{0}”），按 4 行保存", "Station 2 quantity read invalid (\"{0}\"), saving 4 rows");
            A("w.s2SnNotConfigured", "第二站条码点位 {0} 未填写 DB 号，请先到【设置 → 数据采集】表格中填写 SN 点位", "Station 2 SN point {0} has no DB number; fill in the SN points on Settings > Data collection first");
            A("w.csvQueueStopped", "数据保存队列已停止", "Data writer has been stopped");
            A("w.csvWriteTimeout", "等待数据写入超时", "Timed out waiting for data writer");
            A("w.manualCsvOk", "单次采集已保存：{0}", "Single collect saved: {0}");
            A("w.simOn", "已进入模拟模式：不会再访问 PLC，用“模拟…”按钮跑流程", "Simulation mode ON - the PLC is not used, trigger with the Sim buttons");
            A("w.simOff", "已退出模拟模式", "Simulation mode OFF");
            A("w.simStart", "【模拟】PLC 给了启动信号 homestart_singal = 1", "[Sim] PLC start signal homestart_singal = 1");
            A("w.simCollect", "【模拟】PLC 给了采集信号 Readsignal = 1", "[Sim] PLC collect request Readsignal = 1");
            A("w.simBarcode", "【模拟】PLC 给了条码请求", "[Sim] PLC barcode request");
            A("w.simStartReset", "【模拟】PLC 复位了启动信号 homestart_singal", "[Sim] PLC reset start signal homestart_singal");
            A("w.simHeartbeat", "【模拟】心跳翻转：i_heart = {0}", "[Sim] heartbeat toggled: i_heart = {0}");
            A("w.simReset", "【模拟】已重置模拟数据和上次结果", "[Sim] simulation data and last results cleared");
            A("w.simForcedFail", "【模拟】强制失败（调试用）", "[Sim] forced failure (debug)");
            A("w.simManualFail", "【模拟】手动操作失败：{0}", "[Sim] manual operation failed: {0}");
            A("w.barcodeBuilt", "标签已生成：{0}（模拟模式未打印）", "Label prepared: {0} (not printed in simulation)");
            A("log.simOff", "请先勾上“模拟模式（不连 PLC）”", "Tick Simulation first");
            A("w.manualCsvFail", "手动保存失败：{0}", "Manual save failed: {0}");
            A("w.writeBitFail", "写信号失败 {0} = {1}：{2}", "Failed to write signal {0} = {1}: {2}");
            A("w.writeIntFail", "写结果字失败 {0}：{1}", "Failed to write the result word {0}: {1}");
            A("w.emptyBarcode", "读取到的条码字段全部为空，请检查字段点位配置",
                                 "All barcode fields read empty - check the field settings");
            A("w.noFields", "没有启用任何数据字段", "No data field is enabled");

            // ---------- 标签模板窗口 ----------
            // ---------- 标签预览 ----------
            A("preview.title", "标签预览", "Label Preview");
            A("preview.lblTpl", "模板：{0}", "Template: {0}");
            A("preview.lblSize", "标签尺寸：{0} × {1} mm（{2} × {3} dots）", "Label size: {0} × {1} mm ({2} × {3} dots)");
            A("preview.dpi", "DPI", "DPI");
            A("preview.realSize", "实际大小 (1:1)", "Actual size (1:1)");
            A("preview.lblZoom", "缩放", "Zoom");
            A("preview.fit", "适应窗口", "Fit window");
            A("preview.btnPrint", "打印…", "Print...");
            A("preview.tip", "条码图案与图形仅供示意，实际由打印机生成", "Barcode patterns and graphics are illustrative; the printer renders them");
            A("preview.noZpl", "这套模板里没有 ZPL 内容", "This template has no ZPL content");
            A("preview.renderFail", "预览失败：{0}", "Preview failed: {0}");
            A("preview.printed", "已发送到打印机：{0}", "Sent to printer: {0}");
            A("preview.printFail", "打印失败：{0}", "Print failed: {0}");
            A("msg.close", "关闭", "Close");
            A("labelForm.btnPreview", "预览", "Preview");

            A("labelForm.title", "标签模板库", "Label Library");
            A("labelForm.grpList", "标签模板", "Templates");
            A("labelForm.grpDetail", "模板内容", "Template");
            A("labelForm.btnImport", "导入 .ZPL", "Import .ZPL");
            A("labelForm.btnNew", "新建", "New");
            A("labelForm.btnCopy", "复制", "Duplicate");
            A("labelForm.btnDelete", "删除", "Delete");
            A("labelForm.btnSetActive", "设为当前使用的标签", "Use this label");
            A("labelForm.lblName", "名称", "Name");
            A("labelForm.lblMode", "方式", "Mode");
            A("labelForm.lblStored", "存储名", "Stored name");
            A("labelForm.lblZpl", "ZPL 内容", "ZPL content");
            A("labelForm.btnFormat", "格式化 ZPL", "Format ZPL");
            A("labelForm.formatted", "已格式化 ZPL：每条命令一行，共 {0} 行。", "ZPL formatted: one command per line, {0} lines.");
            A("labelForm.lblFields", "字段号 = 模板里的 ^FN 号；内容选“条码字段”时从右侧选字段。不清楚点【示例】",
                "Field = ^FN number; pick a barcode field at right. Press Example for details");
            A("labelForm.colSegment", "条码字段", "Barcode field");
            A("labelForm.btnExample", "查看示例", "Example");
            A("labelForm.segMissing", "设置里没有这一段", "not in settings");
            A("labelForm.exampleTitle", "字段映射示例 — {0}", "Field mapping example - {0}");
            A("labelForm.exIntro", "模板「{0}」按当前设置生成的具体内容。示例值优先用上次打印读到的数据，没有就用模拟数据。",
                "Concrete values for template \"{0}\" using the current settings. Sample data: last printed values first, otherwise simulated.");
            A("labelForm.exStep1", "① 条码数据字段：上位机从 PLC 的这些位置读数据，读到后用于标签打印（在【设置 → 条码打印】里维护）",
                "1. Barcode data fields: read from these PLC addresses and used for label printing (Settings - Barcode)");
            A("labelForm.exSample", "示例值", "sample");
            A("labelForm.exNoSegments", "（还没有配置条码数据字段）", "(no barcode data fields configured)");
            A("labelForm.exStep2Inline", "② 标签字段：模板里每个 ^FN 位置填什么（位置 = ZPL 里的坐标，单位是打印机点数）",
                "2. Label fields: what each ^FN prints (position = ZPL coordinate in printer dots)");
            A("labelForm.exStep2Stored", "② 标签字段：打印机里存好的格式，每个 ^FN 位置填什么",
                "2. Label fields: what each ^FN of the stored format prints");
            A("labelForm.exFromSegment", "取条码字段「{0}」", "barcode field \"{0}\"");
            A("labelForm.exSegNotFound", "条码字段「{0}」在设置里不存在或未启用", "field \"{0}\" is missing or disabled in settings");
            A("labelForm.exFromTime", "取本机时间", "PC clock");
            A("labelForm.exFromFixed", "固定文本", "fixed text");
            A("labelForm.exPrint", "打印内容", "prints");
            A("labelForm.exPos", "位置", "at");
            A("labelForm.exPosNone", "（模板 ZPL 里没有用到这个 ^FN，这一行不起作用）", "(not used in the template ZPL - this row has no effect)");
            A("labelForm.exUnmapped", "模板里用了这个 ^FN，但上面的映射表里没有它 → 打印为空。点【加一行】，字段号填 {0}，内容选「条码字段」，再选字段名",
                "used in the template but missing from the mapping - prints empty. Press Add row, field {0}, value Barcode field, pick a field");
            A("labelForm.exStep3", "③ 实际发给打印机的 ZPL（字段已经填好）", "3. ZPL actually sent to the printer (fields filled in)");
            A("labelForm.exZplFail", "ZPL 生成失败：{0}", "Failed to build ZPL: {0}");
            A("labelForm.colNo", "字段号", "Field");
            A("labelForm.colSource", "内容", "Value");
            A("labelForm.srcSegment", "条码字段", "Barcode field");
            A("labelForm.srcDateTime", "日期+时间", "Date+Time");
            A("labelForm.srcDate", "日期", "Date");
            A("labelForm.srcTime", "时间", "Time");
            A("labelForm.srcFixed", "固定文本", "Fixed text");
            A("labelForm.colText", "固定文本", "Fixed text");
            A("labelForm.btnAddField", "加一行", "Add row");
            A("labelForm.btnDelField", "删一行", "Remove row");
            A("labelForm.btnSend", "下发到打印机", "Send to printer");
            A("labelForm.btnTest", "测试打印", "Test print");
            A("labelForm.modeInline", "内联", "Inline");
            A("labelForm.modeStored", "存储", "Stored");
            A("labelForm.current", "当前使用：{0}", "In use: {0}");
            A("labelForm.hintInline", "内联：每次打印发送整套 ZPL（改动自动保存）", "Inline: full ZPL per print (auto-saved)");
            A("labelForm.hintStored", "存储：只送 ^XF + 字段值（改动自动保存）", "Stored: only ^XF + field values (auto-saved)");
            A("labelForm.importTitle", "选择 ZPL 文件", "Select ZPL file");
            A("labelForm.imported", "已导入 {0} 套标签，{1} 个失败", "Imported {0} template(s), {1} failed");
            A("labelForm.readFail", "读取文件失败：{0}", "Cannot read file: {0}");
            A("labelForm.confirmDelete", "确定删除标签 {0} 吗？", "Delete label {0}?");
            A("labelForm.lastOne", "至少要保留一套标签模板。", "Keep at least one template.");
            A("labelForm.emptyZpl", "ZPL 内容为空。", "ZPL content is empty.");
            A("labelForm.sent", "已下发标签格式：{0}", "Label format sent: {0}");
            A("labelForm.sentOk", "已下发到打印机。", "Sent to printer.");
            A("labelForm.sendFail", "打印机操作失败：{0}", "Printer error: {0}");
            A("labelForm.testOk", "已发送测试标签：{0}", "Test label sent: {0}");
            A("labelForm.activeSet", "当前使用的标签：{0}", "Label in use: {0}");
            A("labelForm.saved", "标签模板已保存（共 {0} 套，{1}）", "Templates saved ({0} total, {1})");
            A("msg.ok", "确定", "OK");
            A("msg.cancel", "取消", "Cancel");
            A("msg.info", "提示", "Notice");
            A("msg.error", "错误", "Error");
            A("msg.confirm", "确认", "Confirm");
        }

        /// <summary>某个词条是否存在（不存在就保留设计器里原来的文字）</summary>
        public static bool Has(string key)
        {
            return key != null && Zh.ContainsKey(key);
        }

        /// <summary>取词条</summary>
        public static string T(string key)
        {
            if (key == null) return "";
            string v;
            var dict = Current == UiLang.En ? En : Zh;
            return dict.TryGetValue(key, out v) ? v : key;
        }

        /// <summary>取词条并填占位符（{0} {1} …）</summary>
        public static string F(string key, params object[] args)
        {
            string fmt = T(key);
            try { return string.Format(CultureInfo.InvariantCulture, fmt, args); }
            catch { return fmt; }
        }
    }

    /// <summary>
    /// 上位机取时间统一走这里。
    /// 一律用本机时间（DateTime.Now，即工控机自己所在时区的墙上时间），不用 UTC、不用 PLC 时间——
    /// 设备发到国外时，工程机上设成当地时区，打出来的标签和 CSV 文件名就是当地时间。
    /// 所有格式化都用 InvariantCulture，避免某些地区（如泰国佛历、阿拉伯数字）把年份和数字格式搞乱。
    /// </summary>
    public static class AppTime
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>本机当前时间</summary>
        public static DateTime Now { get { return DateTime.Now; } }

        /// <summary>yyyy-MM-dd HH:mm:ss（日志、标签、CSV 都用它）</summary>
        public static string Stamp()
        {
            return Now.ToString("yyyy-MM-dd HH:mm:ss", Inv);
        }

        /// <summary>HH:mm:ss（日志行前缀）</summary>
        public static string LogStamp()
        {
            return Now.ToString("HH:mm:ss", Inv);
        }

        /// <summary>按给定 .NET 格式输出本机时间</summary>
        public static string Format(string pattern)
        {
            return Now.ToString(pattern, Inv);
        }

        /// <summary>用指定时间按给定格式输出</summary>
        public static string Format(DateTime time, string pattern)
        {
            return time.ToString(pattern, Inv);
        }

        /// <summary>本机时区相对 UTC 的偏移，例如 UTC+08:00（取本机当前时区）</summary>
        public static string ZoneText()
        {
            return ZoneText(Now);
        }

        /// <summary>指定时间在本机时区的 UTC 偏移（与传入时间配套，避免跨时区取到旧偏移）</summary>
        public static string ZoneText(DateTime time)
        {
            TimeSpan off = TimeZoneInfo.Local.GetUtcOffset(time);
            string sign = off < TimeSpan.Zero ? "-" : "+";
            if (off < TimeSpan.Zero) off = off.Negate();
            return string.Format(Inv, "UTC{0}{1:00}:{2:00}", sign, (int)off.TotalHours, off.Minutes);
        }
    }
}
