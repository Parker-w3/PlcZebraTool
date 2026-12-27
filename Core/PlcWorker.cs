using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace PlcZebraTool
{
    /// <summary>PLC 连接状态</summary>
    public enum PlcLinkState { Disconnected, Connecting, Connected, Failed }

    /// <summary>
    /// 后台轮询线程，一个人管两件事：
    /// 1) 连接管理：只有用户点过【连接】之后才去连（<see cref="ConnectAsync"/>），掉线后按配置自动重连；
    /// 2) 业务轮询：检查“请求位”的上升沿（0 → 1），执行读数据 / 打印 / 存 CSV，再按握手回写信号。
    /// 所有 PLC 操作都在这个线程里做，界面线程永远不会被阻塞。
    /// </summary>
    public partial class PlcWorker
    {
        private readonly AppConfig _cfg;
        private readonly PlcService _plc;
        private readonly Action<string, bool> _log;
        private readonly object _jobLock = new object();
        private readonly AutoResetEvent _wake = new AutoResetEvent(false);

        private Thread _thread;
        private volatile bool _running;

        // ---- Excel 后台写入队列 ----
        // PLC 轮询线程只负责读字段、预处理一行，真正重写 xlsx 放到独立线程做，
        // 避免文件越大、握手和心跳被磁盘/压缩卡住。
        private readonly object _excelLock = new object();
        private readonly Queue<ExcelWriteJob> _excelQueue = new Queue<ExcelWriteJob>();
        private readonly AutoResetEvent _excelSignal = new AutoResetEvent(false);
        private Thread _excelThread;
        private volatile bool _excelStop = true;
        private volatile bool _csvErrorPending;     // 后台写盘失败，待轮询线程尽力回写错误标志

        private sealed class ExcelWriteJob
        {
            public string Path;
            public List<string> Headers;
            public List<List<string>> Rows;         // 一次采集写入的多行（第一站 1 行，第二站 1~4 行）
            public List<int> MergeColumns;          // 需要在本记录块内纵向合并的列号（从 0 开始）
            public bool IncludeHeader;
            public bool Append;
            public bool LogResult;                  // true：写成功/失败由写线程记日志（自动采集）
            public ManualResetEventSlim Done;       // 手动采集时等待写完成
            public string Error = "";
        }

        // ---- 连接管理状态 ----
        private volatile bool _wantConnection;      // 用户是否希望保持连接
        private volatile bool _forceTry;            // 立刻尝试一次
        private volatile int _state;                // PlcLinkState
        private volatile string _lastError = "";
        private DateTime _lastAttempt = DateTime.MinValue;
        private bool _wasConnected;
        private int _failCount;

        // ---- 握手边沿检测 ----
        private short _prevStartSignal;        // 采集握手：homestart_singal 上一次的值（Int）
        private short _prevCollectSignal;      // 采集握手：Readsignal 上一次的值（Int）
        private short _heartValue;             // 采集握手：心跳当前值，0 / 1 轮流写
        private DateTime _lastHeartbeat = DateTime.MinValue;
        // 条码握手（和采集各自独立跑，点位各配各的）
        private short _prevBcStartSignal;      // 条码握手：启动信号上一次的值
        private short _prevBcCollectSignal;    // 条码握手：采集/打印请求上一次的值
        private short _bcHeartValue;           // 条码握手：心跳当前值
        private DateTime _lastBcHeartbeat = DateTime.MinValue;
        private bool _barcodeRunning;          // 条码打印进行中，防重入
        private DateTime _lastWriteWarnAt = DateTime.MinValue;   // 写失败日志的节流
        private string _lastWriteWarnText = "";
        private bool _collectRunning;          // 功能二：正在采集（防止同一次请求被处理两遍）
        private readonly object _pollGate = new object();   // 界面保存 / 切站改配置时短暂挡住后台轮询，避免配置被改到一半

        // Labels 信号里存的是标签模板名称（字符串）：兼容 S7 String（2 字节头）和普通 ASCII 字符数组，
        // 普通字符数组最多读 LabelNameMaxBytes 个字节，遇 NUL 结束。读不到就沿用软件当前模板。
        private static readonly Encoding Latin1 = Encoding.GetEncoding(28591);
        private const int LabelNameMaxBytes = 32;

        // ---- 模拟测试（不连 PLC，用本地假数据跑完整流程） ----
        private volatile bool _simMode;                                   // 模拟模式开关
        private readonly SimulationSource _sim = new SimulationSource(); // 假数据，见 Core\SimulationSource.cs

        public ZebraPrinter Printer { get; set; }
        /// <summary>PLC 通过 Labels 信号切换了当前模板时回调（主窗体用它把当前模板保存到 config.xml）</summary>
        public Action ActiveTemplateChanged { get; set; }
        /// <summary>最近一次读取/打印使用的标签模板名（主界面大标签预览用）</summary>
        public string LastLabelName { get; private set; }
        public string LastCsvFile { get; private set; }
        /// <summary>上次打印读到的各条码字段值（字段名 → 值），标签字段映射 / 预览用它当数据源</summary>
        public IDictionary<string, string> LastSegments { get; private set; }

        /// <summary>
        /// 模拟模式：打开后所有 PLC 读写都改成本地假数据，一个字节都不发给 PLC，
        /// 用界面上的三个“模拟…”按钮就能跑完整流程（拼条码 / 打印 / 界面刷新）。
        /// </summary>
        public bool SimulationMode
        {
            get { return _simMode; }
            set
            {
                if (_simMode == value) return;
                _simMode = value;
                ClearSim();
                _log(Lang.T(value ? "w.simOn" : "w.simOff"), false);
                try { _wake.Set(); } catch { }
            }
        }

        /// <summary>模拟模式下是否真的把标签送打印机（默认 false，只拼条码不打印）</summary>
        public bool SimPrintEnabled { get; set; }

        /// <summary>模拟"本次采集失败"：下一次采集走失败分支，验证错误标志写 true。只在模拟模式生效，用完自动复位。</summary>
        private volatile bool _simCollectFail;
        /// <summary>模拟"本次条码打印失败"：单独一个标志，避免和采集的失败模拟互相影响</summary>
        private volatile bool _simBarcodeFail;
        /// <summary>两个失败模拟一起置位 / 一起清除（保留给外部调试用）</summary>
        public bool SimForceFail { get { return _simCollectFail || _simBarcodeFail; } set { _simCollectFail = value; _simBarcodeFail = value; } }

        public PlcLinkState State { get { return (PlcLinkState)_state; } }
        public string LastError { get { return _lastError; } }
        public bool WantsConnection { get { return _wantConnection; } }
        public bool IsConnected { get { return _plc.IsConnected; } }

        public PlcWorker(AppConfig cfg, PlcService plc, Action<string, bool> log)
        {
            _cfg = cfg;
            _plc = plc;
            _log = log;
            LastLabelName = "";
            LastCsvFile = "";
            _state = (int)PlcLinkState.Disconnected;
        }

        public void Start()
        {
            if (_running) return;
            _running = true;
            _excelStop = false;
            _excelThread = new Thread(ExcelWriterLoop) { IsBackground = true, Name = "ExcelWriterThread" };
            _excelThread.Start();
            _thread = new Thread(Loop) { IsBackground = true, Name = "PlcPollThread" };
            _thread.Start();
        }

        public void Stop()
        {
            _running = false;
            try { _wake.Set(); } catch { }

            var t = _thread;
            if (t != null)
            {
                try { if (!t.Join(2500)) t.Abort(); }
                catch { }
            }
            _thread = null;

            // 把已经排队的行写完再退出，避免关闭程序/切配置时丢数据
            lock (_excelLock) { _excelStop = true; }
            try { _excelSignal.Set(); } catch { }
            var et = _excelThread;
            if (et != null)
            {
                try { et.Join(10000); }
                catch { }
            }
            _excelThread = null;
        }

        /// <summary>
        /// 界面线程要改配置（保存 / 切站 / 提交界面改动）时调用：等后台轮询这一轮结束再执行，
        /// 避免 worker 正在读字段列表 / 握手点位时配置被改到一半。
        /// 最多等 2 秒，等不到也照常执行，不能因为 PLC 慢把界面卡死。
        /// </summary>
        public void RunExclusive(Action action)
        {
            if (action == null) return;
            bool taken = false;
            try
            {
                taken = Monitor.TryEnter(_pollGate, 2000);
                action();
            }
            finally
            {
                if (taken) Monitor.Exit(_pollGate);
            }
        }

        /// <summary>界面点【连接】：立刻尝试，之后掉线按配置自动重连</summary>
        public void ConnectAsync()
        {
            _lastError = "";
            _failCount = 0;
            _lastAttempt = DateTime.MinValue;
            _forceTry = true;
            _wantConnection = true;
            SetState(PlcLinkState.Connecting);
            try { _wake.Set(); } catch { }
        }

        /// <summary>界面点【断开】：立即把状态改成未连接，真实断开在下一次轮询里完成</summary>
        public void DisconnectAsync()
        {
            _wantConnection = false;
            _forceTry = false;
            SetState(PlcLinkState.Disconnected);
            try { _wake.Set(); } catch { }
        }

        private void SetState(PlcLinkState s)
        {
            _state = (int)s;
        }

        /// <summary>
        /// 单个轮询步骤的护栏：出错只报一次日志（30 秒节流），连接保持；
        /// 连续 30 次都失败才认为是链路真断了，交给外层断开重连。
        /// </summary>
        private void SafePoll(Action step)
        {
            try
            {
                step();
                _pollFailCount = 0;
            }
            catch (Exception ex)
            {
                _pollFailCount++;
                WarnThrottled(Lang.F("w.pollError", ex.Message));
                if (_pollFailCount >= 30) throw;
            }
        }

        private int _pollFailCount;

        private void Loop()
        {
            while (_running)
            {
                int sleep = Math.Max(20, _cfg.Plc.PollIntervalMs);

                try
                {
                    // ---- 1. 用户点了断开 ----
                    if (!_wantConnection && _plc.IsConnected)
                    {
                        try { _plc.Disconnect(); } catch { }
                        if (_wasConnected) _log(Lang.T("w.disconnected"), false);
                        _wasConnected = false;
                        ResetMeterSignals();
                        SetState(PlcLinkState.Disconnected);
                    }

                    // ---- 2. 需要连接（用户点过连接） ----
                    if (_wantConnection && !_plc.IsConnected)
                    {
                        bool due = _forceTry ||
                                   (DateTime.Now - _lastAttempt).TotalMilliseconds >=
                                   Math.Max(500, _cfg.Plc.ReconnectIntervalMs);

                        if (due)
                        {
                            _forceTry = false;
                            _lastAttempt = DateTime.Now;
                            SetState(PlcLinkState.Connecting);

                            try
                            {
                                _plc.Connect(_cfg.Plc);
                                _wasConnected = true;
                                _failCount = 0;
                                SetState(PlcLinkState.Connected);
                                _log(Lang.F("w.connected", _cfg.Plc.Ip, _cfg.Plc.Rack, _cfg.Plc.Slot), false);
                                InitHandshake();
                            }
                            catch (Exception ex)
                            {
                                _wasConnected = false;
                                _failCount++;
                                _lastError = ex.Message;
                                SetState(PlcLinkState.Failed);

                                // 反复失败时不要刷屏：第 1 次和之后每分钟提示一次
                                if (_failCount == 1 || _failCount % 20 == 0)
                                {
                                    string tail = _cfg.Plc.AutoConnect
                                        ? Lang.F("w.retryTail", Math.Max(1, _cfg.Plc.ReconnectIntervalMs / 1000))
                                        : Lang.T("w.noAutoTail");
                                    _log(Lang.F("w.connectFail", ex.Message, tail), true);
                                }

                                if (!_cfg.Plc.AutoConnect) _wantConnection = false;
                            }
                        }
                    }

                    // ---- 3. 正常轮询（模拟模式下同样轮询，只是读写都在本地假数据里） ----
                    // 拿 _pollGate：界面保存 / 切站改配置时会短暂拿同一把锁，等这一轮跑完再改
                    lock (_pollGate)
                    {
                        if (_plc.IsConnected || _simMode)
                        {
                            if (_plc.IsConnected && State != PlcLinkState.Connected) SetState(PlcLinkState.Connected);

                            // 四个功能互相隔离：某个功能的点位没建、配错，只影响它自己，
                            // 不能把心跳和采集一起拖停（以前一条异常会跳过后面的功能并直接断开重连）
                            SafePoll(PollBarcode);        // 功能一：按字段映射打印标签
                            SafePoll(PumpHeartbeat);      // 功能二：心跳 i_heart 0/1 取反
                            SafePoll(FlushCsvErrorSignal); // 后台写盘失败时尽力回写错误标志（先于新启动信号）
                            SafePoll(PollStartSignal);    // 功能二：homestart_signal → homestart_result
                            SafePoll(PollCollectSignal);  // 功能二：Readsignal → 读字段入队 → 清 Readsignal
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log(Lang.F("w.commError", ex.Message), true);
                    try { _plc.Disconnect(); } catch { }
                    _wasConnected = false;
                    ResetMeterSignals();
                    _pollFailCount = 0;   // 重连后重新计数，别一上来就判定链路不通
                    _lastError = ex.Message;
                    SetState(_wantConnection ? PlcLinkState.Failed : PlcLinkState.Disconnected);
                }

                if (!_running) break;
                try { _wake.WaitOne(sleep); }
                catch { }
            }
        }

        /// <summary>
        /// 连接成功后把上位机负责的信号清干净，避免上次异常退出留下残余。
        /// 逐项做，互不影响：现场没建 DB100 这种配置问题，只能影响功能一，
        /// 不能把功能二的初始化一起跳过。
        /// </summary>
        private void InitHandshake()
        {
            _csvErrorPending = false;   // 重新连接后不把上次遗留的写盘失败带到新链路
            if (_cfg.BarcodeEnabled && _cfg.Barcode.Handshake != null)
            {
                // 条码握手和采集同一套角色：上位机负责的几个信号清零，避免残留
                var bhs = _cfg.Barcode.Handshake;
                ResetWordPoint(bhs.StartResult, 0);
                ResetWordPoint(bhs.CollectDone, 0);
                ResetBitPoint(bhs.ErrorFlag, bhs.ErrorValueOnOk);
            }

            var hs = _cfg.Csv.Handshake;
            if (_cfg.CollectEnabled && hs != null)
            {
                // 上位机负责的三个：启动完成、采集完成、错误标志
                ResetWordPoint(hs.StartResult, 0);
                ResetWordPoint(hs.CollectDone, 0);
                // 错误标志清成“无错误”值（现场约定 false）
                ResetBitPoint(hs.ErrorFlag, hs.ErrorValueOnOk);
            }

            ResetMeterSignals();
        }

        private void ResetBitPoint(BitPoint p, bool value)
        {
            if (p == null || !p.Enabled) return;
            try { _plc.WriteBit(p, value); }
            catch (Exception ex) { WarnThrottled(Lang.F("w.initHsItemFail", p, ex.Message)); }
        }

        private void ResetWordPoint(BitPoint p, short value)
        {
            if (p == null || !p.Enabled) return;
            try { _plc.WriteInt16(p, value); }
            catch (Exception ex) { WarnThrottled(Lang.F("w.initHsItemFail", p, ex.Message)); }
        }

        /// <summary>断开 / 重连后把本地边沿状态清掉，重连不会把旧信号当成新请求</summary>
        private void ResetMeterSignals()
        {
            _prevStartSignal = 0;
            _prevCollectSignal = 0;
            _heartValue = 0;
            _lastHeartbeat = DateTime.MinValue;
            _collectRunning = false;
            // 条码握手状态
            _prevBcStartSignal = 0;
            _prevBcCollectSignal = 0;
            _bcHeartValue = 0;
            _lastBcHeartbeat = DateTime.MinValue;
            _barcodeRunning = false;
        }

        // ==================== 模拟测试：本地假数据 ====================
        //
        //  说明：下面只在 SimulationMode = true 时被用到，真实运行时一个都不会走。
        //        界面上的“模拟启动信号 / 模拟采集请求 / 模拟条码请求”三个按钮只是往本地镜像里塞一个信号，
        //        后面 PollStartSignal / PollCollectSignal / PollBarcode 照常处理，
        //        所以模拟跑的就是现场那一套流程，不是另写一份。

        private void ClearSim()
        {
            _sim.Clear();
            ResetMeterSignals();
        }

        // 下面五个只是转到 SimulationSource，Poll* 里的写法保持不变
        private short SimReadWord(BitPoint p) { return _sim.ReadWord(p); }
        private void SimWriteWord(BitPoint p, short value) { _sim.WriteWord(p, value); }
        private bool SimReadBit(BitPoint p) { return _sim.ReadBit(p); }
        private void SimWriteBit(BitPoint p, bool value) { _sim.WriteBit(p, value); }
        private string SimField(DataField f) { return _sim.Field(f, _cfg.Current); }

        // ---- 统一读写入口：模拟模式走本地，真实模式走 PLC ----

        private bool ReadBitPoint(BitPoint p)
        {
            if (p == null || !p.Enabled) return false;
            return _simMode ? SimReadBit(p) : _plc.ReadBit(p);
        }

        private short ReadWordPoint(BitPoint p)
        {
            if (p == null || !p.Enabled) return 0;
            return _simMode ? SimReadWord(p) : _plc.ReadInt16(p);
        }

        private void WriteBitPoint(BitPoint p, bool value)
        {
            if (p == null || !p.Enabled) return;
            if (_simMode) SimWriteBit(p, value);
            else SendBit(p, value);
        }

        private void WriteWordPoint(BitPoint p, short value)
        {
            if (p == null || !p.Enabled) return;
            if (_simMode) SimWriteWord(p, value);
            else SendWord(p, value);
        }

        private string ReadFieldValue(DataField f)
        {
            if (f == null) return "";
            if (_simMode) return SimField(f);
            return _plc.ReadField(f) ?? "";
        }

        /// <summary>
        /// 批量读一组字段：真实模式走 PlcService.ReadFields（同一区域 + DB 的字段合并成一次报文），
        /// 模拟模式逐字段取假数据。每个字段只读一次。
        /// </summary>
        private Dictionary<DataField, string> ReadFieldSnapshot(IEnumerable<DataField> fields)
        {
            var result = new Dictionary<DataField, string>();
            if (fields == null) return result;

            var list = fields.Where(f => f != null && f.Enabled).ToList();
            if (list.Count == 0) return result;

            if (_simMode)
            {
                foreach (var f in list) result[f] = SimField(f) ?? "";
                return result;
            }
            return _plc.ReadFields(list);
        }

        /// <summary>从快照里取值，取不到按空串处理</summary>
        private static string SnapshotValue(Dictionary<DataField, string> snapshot, DataField f)
        {
            string v;
            if (f != null && snapshot != null && snapshot.TryGetValue(f, out v)) return v ?? "";
            return "";
        }

        // ---- 界面上的三个“模拟…”按钮 ----

        /// <summary>模拟 PLC 给启动信号（homestart_singal = 1）</summary>
        public void SimulateStart()
        {
            if (!_cfg.CollectEnabled) return;   // 当前站没开采集功能，模拟也不触发
            var hs = _cfg.Csv.Handshake;
            if (hs == null || hs.StartSignal == null) return;
            SimWriteWord(hs.StartSignal, 1);
            _log(Lang.T("w.simStart"), false);
            try { _wake.Set(); } catch { }
        }

        /// <summary>模拟 PLC 给采集信号（Readsignal = 1）</summary>
        public void SimulateCollect()
        {
            if (!_cfg.CollectEnabled) return;   // 当前站没开采集功能，模拟也不触发
            var hs = _cfg.Csv.Handshake;
            if (hs == null || hs.CollectSignal == null) return;
            SimWriteWord(hs.CollectSignal, 1);
            _log(Lang.T("w.simCollect"), false);
            try { _wake.Set(); } catch { }
        }

        /// <summary>模拟 PLC 给条码请求（CollectSignal 写 1）</summary>
        public void SimulateBarcode()
        {
            if (!_cfg.BarcodeEnabled) return;   // 当前站没开条码功能，模拟也不触发
            var hs = _cfg.Barcode.Handshake;
            if (hs == null || hs.CollectSignal == null) return;
            SimWriteWord(hs.CollectSignal, 1);
            _log(Lang.T("w.simBarcode"), false);
            try { _wake.Set(); } catch { }
        }

        /// <summary>模拟一次失败的采集请求：下一次采集强制走失败分支，验证错误标志写 true</summary>
        public void SimulateCollectFail()
        {
            if (!_cfg.CollectEnabled) return;
            if (_cfg.Csv.Handshake == null || _cfg.Csv.Handshake.CollectSignal == null) return;
            _simCollectFail = true;
            SimulateCollect();
        }

        /// <summary>模拟一次失败的条码请求：下一次打印强制走失败分支，验证错误标志写 true</summary>
        public void SimulateBarcodeFail()
        {
            if (!_cfg.BarcodeEnabled) return;
            if (_cfg.Barcode.Handshake == null || _cfg.Barcode.Handshake.CollectSignal == null) return;
            _simBarcodeFail = true;
            SimulateBarcode();
        }

        /// <summary>模拟 PLC 复位启动信号（homestart_signal 由 1 变 0），触发启动完成位复位</summary>
        public void SimulateStartReset()
        {
            if (!_cfg.CollectEnabled) return;
            var hs = _cfg.Csv.Handshake;
            if (hs == null || hs.StartSignal == null) return;
            SimWriteWord(hs.StartSignal, 0);
            _log(Lang.T("w.simStartReset"), false);
            try { _wake.Set(); } catch { }
        }

        /// <summary>模拟心跳翻转一次（i_heart 0↔1），用于验证心跳写入和 PLC 链路</summary>
        public void SimulateHeartbeat()
        {
            if (!_cfg.CollectEnabled) return;
            var hs = _cfg.Csv.Handshake;
            if (hs == null || hs.Heartbeat == null) return;
            short v = SimReadWord(hs.Heartbeat);
            SimWriteWord(hs.Heartbeat, (short)(v == 0 ? 1 : 0));
            HeartbeatForSim = (short)(v == 0 ? 1 : 0);
            _log(Lang.F("w.simHeartbeat", HeartbeatForSim), false);
        }

        /// <summary>供界面显示的最近一次模拟心跳值</summary>
        public short HeartbeatForSim { get; private set; }

        /// <summary>重置模拟数据：清空所有假点位、序号归零、清掉上次条码/CSV 记录，从头调试</summary>
        public void ResetSimData()
        {
            _sim.Reset();
            ResetMeterSignals();
            LastLabelName = "";
            LastCsvFile = "";
            LastSegments = null;
            SimForceFail = false;
            _log(Lang.T("w.simReset"), false);
            try { _wake.Set(); } catch { }
        }

        // ==================== 功能一：读条码字段 → 按模板字段映射打印 ====================

        /// <summary>
        /// 请求脉冲的公共时序（条码打印 / 数据采集共用）：
        /// 读到请求位 1 的上升沿 → 加锁执行 action（返回 null 成功，否则是错误信息）→
        /// 写错误标志、完成位置 1 → 把请求位清 0；
        /// PLC 自己把请求位清 0 后，再把完成位清 0，等下一次请求。
        /// </summary>
        private void PollPulse(MeterHandshake hs, ref short prev, ref bool running,
            string reqLogKey, Func<string> action)
        {
            if (hs == null || hs.CollectSignal == null || !hs.CollectSignal.Enabled) return;
            if (running) return;        // 上一轮还没清请求位，不重复执行

            short sig = ReadWordPoint(hs.CollectSignal);

            if (sig == 1 && prev != 1)
            {
                running = true;
                try
                {
                    lock (_jobLock)
                    {
                        _log(Lang.T(reqLogKey), false);

                        string err;
                        try { err = action(); }
                        catch (Exception ex) { err = ex.Message; }

                        // 错误标志：成功写 ErrorValueOnOk，失败写 ErrorValueOnFail（现场约定）
                        if (hs.ErrorFlag != null && hs.ErrorFlag.Enabled)
                            WriteBitPoint(hs.ErrorFlag, err == null ? hs.ErrorValueOnOk : hs.ErrorValueOnFail);

                        // 完成位：启用时处理结束置 1
                        if (hs.CollectDone != null && hs.CollectDone.Enabled) WriteWordPoint(hs.CollectDone, 1);

                        // 关键回执：把请求位清 0，否则 PLC 会一直认为有请求
                        WriteWordPoint(hs.CollectSignal, 0);
                    }
                }
                finally
                {
                    running = false;
                    prev = 0;   // 已清 0，等 PLC 下一次给 1
                }
                return;
            }

            // PLC 自己把请求位清 0 后，顺便把完成位也清 0
            if (sig == 0 && prev == 1)
            {
                if (hs.CollectDone != null && hs.CollectDone.Enabled) WriteWordPoint(hs.CollectDone, 0);
            }

            prev = sig;
        }

        /// <summary>
        /// 条码打印握手（和数据采集同一套角色，点位各配各的）：
        /// PLC 把 CollectSignal 写 1 → 上位机读字段打印标签 → 写错误标志 / 完成位 → 把 CollectSignal 清 0。
        /// </summary>
        private void PollBarcode()
        {
            if (!_cfg.BarcodeEnabled) return;   // 当前站没有条码功能
            PollPulse(_cfg.Barcode.Handshake, ref _prevBcCollectSignal, ref _barcodeRunning,
                "w.barcodeReq",
                delegate
                {
                    string labelName;
                    string err = BuildAndPrint(true, out labelName);
                    bool realPrint = !(_simMode && !SimPrintEnabled);
                    if (err == null)
                        _log(realPrint ? Lang.F("w.barcodeOk", labelName) : Lang.F("w.barcodeBuilt", labelName), false);
                    else
                        _log(Lang.F("w.barcodeFail", err), true);
                    return err;
                });
        }

        /// <summary>
        /// 读条码字段 → 记下字段值 → 按模板字段映射打印。返回 null 表示成功。
        ///
        /// 条码打印只负责打印标签，不写 CSV（写 CSV 是数据采集那一功能的事）。
        /// Segments 里每个字段从 PLC 读一次，读到的值记在 LastSegments：
        ///   作为标签字段映射的数据来源——模板里某个 ^FN 选了“条码字段”，就按字段名取值。
        /// 不再把多个字段拼接成一个完整条码。
        /// </summary>
        private string BuildAndPrint(bool doPrint, out string labelName)
        {
            labelName = "";

            try
            {
                if (_simMode && _simBarcodeFail) { _simBarcodeFail = false; return Lang.T("w.simForcedFail"); }

                // 每个字段只读一次 PLC（同一区域 + DB 的字段会合并成一次报文）
                var snapshot = ReadFieldSnapshot(_cfg.Barcode.Segments);
                var read = BarcodeEngine.ReadValues(_cfg.Barcode.Segments, f => SnapshotValue(snapshot, f));

                // 字段名 → 值，给标签字段映射按字段名取值用
                var segments = LabelValues.ToLookup(read);

                bool hasValue = false;
                foreach (var kv in read)
                {
                    if (!string.IsNullOrEmpty(kv.Value)) { hasValue = true; break; }
                }
                if (!hasValue)
                    return Lang.T("w.emptyBarcode");

                LastSegments = segments;

                // 用当前选中的标签模板；模板库为空时退回内联 ZPL（老配置行为不变）
                var label = _cfg.Barcode.ActiveLabel;
                labelName = label != null ? (label.Name ?? "") : "";
                LastLabelName = labelName;

                if (!doPrint) return null;   // 只是手动读取预览

                // 模拟模式且没勾真打印：不送打印机，由调用处记一条已生成
                if (_simMode && !SimPrintEnabled) return null;

                // Labels 握手点位：PLC 可以给一个模板名称，优先用这个模板。
                // 没绑定角色 / 未启用 / 读不到数据 / 名称在模板库里找不到，都沿用当前模板。
                bool labelFromSignal = false;
                var labelPoint = _cfg.Barcode.Handshake != null ? _cfg.Barcode.Handshake.LabelName : null;
                if (labelPoint != null && labelPoint.Enabled)
                {
                    string signalLabelName = ReadLabelNamePoint(labelPoint);
                    if (!string.IsNullOrWhiteSpace(signalLabelName))
                    {
                        var picked = FindLabelTemplate(_cfg.Barcode.Templates, signalLabelName);
                        if (picked != null)
                        {
                            label = picked;
                            labelFromSignal = true;
                            labelName = label.Name ?? "";
                            LastLabelName = labelName;
                        }
                        else
                        {
                            _log(Lang.F("w.labelSignalUnknown", signalLabelName, label != null ? label.Name : "-"), true);
                        }
                    }
                }

                // 打印前检查字段映射：引用的条码字段必须存在，否则打出来是缺内容的标签
                string mapErr = LabelValues.Validate(label, _cfg.Barcode.Segments);
                if (mapErr != null) return mapErr;

                var printer = Printer ?? ZebraPrinter.FromConfig(_cfg.Printer);

                if (labelFromSignal && label != null)
                {
                    // PLC 通过 Labels 信号指定了模板：把它设为软件当前使用的标签
                    bool templateChanged = !string.Equals(_cfg.Barcode.ActiveTemplate, label.Name, StringComparison.OrdinalIgnoreCase);
                    _cfg.Barcode.ActiveTemplate = label.Name;
                    _log(Lang.F("w.labelSignal", label.Name), false);
                    if (templateChanged)
                    {
                        var notify = ActiveTemplateChanged;
                        if (notify != null) { try { notify(); } catch { } }
                    }

                    // 存储格式模板：先把 ZPL 定义（^DF...）下发到打印机，保证打印机里存的是这个版式；
                    // 内联模板打印时会直接带完整 ZPL，不需要额外下发
                    if (label.Mode == LabelMode.Stored && !string.IsNullOrWhiteSpace(label.Zpl))
                    {
                        printer.SendRaw(AppConfig.NormalizeNewLines(label.Zpl));
                        _log(Lang.F("w.labelSent", label.Name), false);
                    }
                }

                printer.PrintTemplate(label, _cfg.Barcode.Copies, segments, AppTime.Now);
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 读 Labels 信号里的标签模板名称。兼容两种 PLC 存法：
        ///   1) S7 String：前 2 字节是“最大长度 / 实际长度”，按实际长度读后面的字符；
        ///   2) 普通 ASCII 字符数组：从点位地址读最多 LabelNameMaxBytes 字节，遇 NUL（或空白）结束。
        /// 读失败、点位未启用、模拟模式都返回空串，调用方会沿用软件当前模板。
        /// </summary>
        private string ReadLabelNamePoint(BitPoint p)
        {
            if (p == null || !p.Enabled) return "";
            if (_simMode) return "";

            // 1) 先看前两字节像不像 S7 String 的头
            try
            {
                byte[] head = _plc.ReadBytes(p.Area, p.DbNumber, p.ByteOffset, 2);
                int maxLen = head[0];
                int actual = head[1];
                if (maxLen >= 1 && maxLen <= 254 && actual <= maxLen)
                {
                    if (actual == 0) return "";
                    byte[] data = _plc.ReadBytes(p.Area, p.DbNumber, p.ByteOffset + 2, actual);
                    string s = Latin1.GetString(data).Trim('\0', ' ').Trim('"');
                    if (IsLabelNameText(s)) return s;
                }
            }
            catch
            {
                // 不是 S7 String 或首两字节读取失败：继续按普通 ASCII 字符数组读
            }

            // 2) 普通字符数组：按 32 → 16 → 8 字节逐步缩短重试，兼容 DB 末尾剩余空间不够 32 字节的情况
            int[] sizes = { LabelNameMaxBytes, 16, 8 };
            foreach (int n in sizes)
            {
                try
                {
                    byte[] raw = _plc.ReadBytes(p.Area, p.DbNumber, p.ByteOffset, n);
                    string s = Latin1.GetString(raw);
                    int zero = s.IndexOf('\0');
                    if (zero >= 0) s = s.Substring(0, zero);
                    s = s.Trim('\0', ' ').Trim('"');
                    if (s.Length == 0) return "";
                    if (IsLabelNameText(s)) return s;
                }
                catch
                {
                    // 本次长度读越界，换短一点再试
                }
            }
            return "";
        }

        /// <summary>标签模板名只接受可见 ASCII 字符（模板名一般就是 ETI01 这种）</summary>
        private static bool IsLabelNameText(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length > 64) return false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c < 0x20 || c > 0x7E) return false;
            }
            return true;
        }

        /// <summary>在当前站的模板库（_cfg.Barcode.Templates）里按名称找模板，忽略大小写和首尾空格</summary>
        private static LabelTemplate FindLabelTemplate(IList<LabelTemplate> templates, string name)
        {
            if (templates == null || string.IsNullOrEmpty(name)) return null;
            string key = name.Trim();
            foreach (var t in templates)
            {
                if (t == null) continue;
                if (string.Equals((t.Name ?? "").Trim(), key, StringComparison.OrdinalIgnoreCase))
                    return t;
            }
            return null;
        }

        /// <summary>界面上的“手动读取/手动打印”（不参与 PLC 握手）</summary>
        public void ManualBarcode(bool doPrint)
        {
            lock (_jobLock)
            {
                string labelName;
                string err = BuildAndPrint(doPrint, out labelName);
                if (err == null)
                    _log(Lang.F(doPrint ? "w.manualPrintOk" : "w.manualReadOk", labelName), false);
                else
                    _log(Lang.F("w.manualFail", err), true);
            }
        }

        // ==================== 功能二：读产品数据 → 存 CSV（DB31 本地 MES） ====================
        //
        //  现场 DB31 的 6 个信号（除错误标志是 Bool 外都是 Int，按“字”读写）：
        //    i_heart           心跳       上位机定时写 0 / 1 取反，维持链路          → PumpHeartbeat()
        //    homestart_singal  启动信号   PLC 写 1                                   → PollStartSignal()
        //    homestart_result  启动完成   收到启动：先把 ReadError_add 清成正常值，再写 1
        //    Readsignal        采集信号   PLC 写 1，上位机采集完必须写 0 清掉        → PollCollectSignal()
        //    Readfinish_Done   采集完成   暂不使用（配置里 Enabled = false）
        //    ReadError_add     错误标志   采集中出错写 true；采集正常 / 收到启动信号时清除写 false
        //
        //  三个 Poll 方法都在后台轮询线程里跑，界面不会卡。

        /// <summary>
        /// 心跳：每 HeartbeatIntervalMs 把 i_heart 在 0 / 1 之间取反写一次。
        /// 只要连着 PLC 就一直发，PLC 侧靠它判断上位机还活着。
        /// </summary>
        private void PumpHeartbeat()
        {
            // 采集和条码两套握手逻辑一致、互相独立：都按各自的功能开关决定要不要发心跳，
            // 点位各配各的。关掉其中一个功能，只停它自己的心跳，不碰另一个的点位。
            var csv = _cfg.CollectEnabled && _cfg.Csv != null ? _cfg.Csv.Handshake : null;
            PumpOneHeartbeat(csv, ref _heartValue, ref _lastHeartbeat);

            var bc = _cfg.BarcodeEnabled && _cfg.Barcode != null ? _cfg.Barcode.Handshake : null;
            PumpOneHeartbeat(bc, ref _bcHeartValue, ref _lastBcHeartbeat);
        }

        private void PumpOneHeartbeat(MeterHandshake hs, ref short value, ref DateTime last)
        {
            // 功能开关已在调用处过滤；这里只看点位自身 Enabled
            if (hs == null) return;
            if (hs.Heartbeat == null || !hs.Heartbeat.Enabled) return;
            if (hs.HeartbeatIntervalMs <= 0) return;

            if ((DateTime.Now - last).TotalMilliseconds < hs.HeartbeatIntervalMs) return;
            last = DateTime.Now;

            value = (short)(value == 0 ? 1 : 0);
            WriteWordPoint(hs.Heartbeat, value);   // 心跳每秒一次，不刷日志
        }

        /// <summary>
        /// 启动握手：PLC 把 homestart_singal 写 1，上位机按顺序做两件事：
        ///   ① 把错误标志 ReadError_add 清成正常值（上一轮采集如果报过错，新一轮启动先清掉）；
        ///   ② 写 homestart_result = 1，告诉 PLC 上位机已就绪。
        /// PLC 把 homestart_singal 清 0 之后，上位机也把 homestart_result 清 0，等下一次启动。
        /// </summary>
        private void PollStartSignal()
        {
            // 采集握手
            if (_cfg.CollectEnabled)
                PollOneStartSignal(_cfg.Csv.Handshake, ref _prevStartSignal);
            // 条码握手：各自独立的一套点位
            if (_cfg.BarcodeEnabled)
                PollOneStartSignal(_cfg.Barcode.Handshake, ref _prevBcStartSignal);
        }

        private void PollOneStartSignal(MeterHandshake hs, ref short prev)
        {
            if (hs == null) return;
            if (hs.StartSignal == null || !hs.StartSignal.Enabled) return;

            short sig = ReadWordPoint(hs.StartSignal);

            if (sig == 1 && prev != 1)
            {
                // ① 先清错误标志 ReadError_add（写 ErrorValueOnOk，现场约定是 false）
                if (hs.ErrorFlag != null && hs.ErrorFlag.Enabled)
                    WriteBitPoint(hs.ErrorFlag, hs.ErrorValueOnOk);

                // ② 再回 homestart_result = 1
                if (hs.StartResult != null && hs.StartResult.Enabled) WriteWordPoint(hs.StartResult, 1);

                _log(Lang.T("w.startSignal"), false);

                if (_simMode && hs.StartSignal != null) SimWriteWord(hs.StartSignal, 0);   // 模拟 PLC 复位
            }
            else if (sig == 0 && prev == 1)
            {
                if (hs.StartResult != null && hs.StartResult.Enabled) WriteWordPoint(hs.StartResult, 0);
            }

            prev = sig;
        }

        /// <summary>
        /// 采集握手：PLC 把 Readsignal 写 1 → 上位机读产品数据、组装一行并放入后台写队列 →
        /// 写错误标志（读字段/入队出错写 ErrorValueOnFail，默认 true；正常写 ErrorValueOnOk，默认 false）→
        /// 把 Readsignal 写 0（不清就会一直采集）。写 Excel 的实际耗时不占用本线程和握手等待时间。
        /// </summary>
        private void PollCollectSignal()
        {
            if (!_cfg.CollectEnabled) return;   // 当前站没有采集功能，或运行页开关关着
            PollPulse(_cfg.Csv.Handshake, ref _prevCollectSignal, ref _collectRunning,
                "w.collectReq",
                delegate
                {
                    _sim.Next();         // 模拟模式下让每组假数据都不一样

                    // 只做读 PLC 字段 + 组装行 + 入队，写 xlsx 交给后台线程，
                    // 这样握手回执立刻返回，不会因为文件越来越大把心跳/采集拖慢。
                    string file;
                    List<string> headers;
                    List<List<string>> rows;
                    List<int> mergeColumns;
                    string err = PrepareCollectBlock(out file, out headers, out rows, out mergeColumns);
                    if (err != null)
                    {
                        _log(Lang.F("w.csvFail", err), true);
                        return err;
                    }

                    bool includeHeader = _cfg.Csv.IncludeHeader;
                    bool append = _cfg.Csv.Append;
                    if (EnqueueExcelWrite(file, headers, rows, mergeColumns, includeHeader, append, true, null) == null)
                    {
                        err = Lang.T("w.csvQueueStopped");
                        _log(Lang.F("w.csvFail", err), true);
                        return err;
                    }
                    return null;
                });
        }

        // ==================== 数据保存工具（实现都在 Core\CsvExporter.cs） ====================

        /// <summary>
        /// 读一次产品数据并组装成本次要写 Excel 的记录块（不写盘）。返回 null 表示成功。
        /// 真正写 Excel 由后台 ExcelWriterThread 完成。
        /// 两站采集流程已拆开：第一站在 PlcWorker.CollectStation1.cs（单行），
        /// 第二站在 PlcWorker.CollectStation2.cs（按产品数量组装 1~4 行并可纵向合并），互不影响。
        /// </summary>
        private string PrepareCollectBlock(out string filePath, out List<string> headers,
            out List<List<string>> rows, out List<int> mergeColumns)
        {
            mergeColumns = null;
            if (_cfg.Current != null && _cfg.Current.No == 2)
                return PrepareCsvRowStation2(out filePath, out headers, out rows, out mergeColumns);

            List<string> values;
            string err = PrepareCsvRowStation1(out filePath, out headers, out values);
            rows = new List<List<string>>();
            if (err == null && values != null) rows.Add(values);
            return err;
        }

        private ExcelWriteJob EnqueueExcelWrite(string path, List<string> headers, List<List<string>> rows,
            List<int> mergeColumns, bool includeHeader, bool append, bool logResult, ManualResetEventSlim done)
        {
            var job = new ExcelWriteJob
            {
                Path = path,
                Headers = headers,
                Rows = rows,
                MergeColumns = mergeColumns,
                IncludeHeader = includeHeader,
                Append = append,
                LogResult = logResult,
                Done = done
            };

            lock (_excelLock)
            {
                if (_excelStop) return null;
                _excelQueue.Enqueue(job);
            }
            try { _excelSignal.Set(); } catch { }
            return job;
        }

        /// <summary>后台 Excel 写线程：单线程串行写，保证同一文件不会被并发重写</summary>
        private void ExcelWriterLoop()
        {
            while (true)
            {
                ExcelWriteJob job = null;
                lock (_excelLock)
                {
                    if (_excelQueue.Count > 0) job = _excelQueue.Dequeue();
                    else if (_excelStop) break;
                }

                if (job == null)
                {
                    try { _excelSignal.WaitOne(); } catch { }
                    continue;
                }

                try
                {
                    CsvExporter.WriteExcelRows(job.Path, job.Headers, job.Rows, job.MergeColumns, job.IncludeHeader, job.Append);
                    LastCsvFile = job.Path;
                    if (job.LogResult) _log(Lang.F("w.csvOk", job.Path), false);
                }
                catch (Exception ex)
                {
                    job.Error = ex.Message;
                    if (job.LogResult)
                    {
                        _csvErrorPending = true;
                        _log(Lang.F("w.csvFail", job.Error), true);
                    }
                }
                finally
                {
                    if (job.Done != null)
                    {
                        try { job.Done.Set(); } catch { }
                    }
                }
            }
        }

        /// <summary>后台写 Excel 失败后，在下一次轮询里把采集错误标志写成失败值（尽力回写）</summary>
        private void FlushCsvErrorSignal()
        {
            if (!_csvErrorPending) return;
            _csvErrorPending = false;

            if (!_cfg.CollectEnabled || _cfg.Csv == null || _cfg.Csv.Handshake == null) return;
            var hs = _cfg.Csv.Handshake;
            if (hs.ErrorFlag == null || !hs.ErrorFlag.Enabled) return;
            WriteBitPoint(hs.ErrorFlag, hs.ErrorValueOnFail);
        }

        public void ManualCsv(out string error)
        {
            string file = "";
            ExcelWriteJob job = null;
            ManualResetEventSlim done = null;

            // 读 PLC 字段 + 入队时占用 _jobLock；真正写盘在后台线程，等待结果时释放锁，
            // 避免手动采集刚好撞上写大文件时把自动轮询/握手也堵住。
            lock (_jobLock)
            {
                List<string> headers;
                List<List<string>> rows;
                List<int> mergeColumns;
                error = PrepareCollectBlock(out file, out headers, out rows, out mergeColumns);

                if (error == null)
                {
                    bool includeHeader = _cfg.Csv.IncludeHeader;
                    bool append = _cfg.Csv.Append;
                    done = new ManualResetEventSlim(false);
                    job = EnqueueExcelWrite(file, headers, rows, mergeColumns, includeHeader, append, false, done);
                    if (job == null)
                    {
                        error = Lang.T("w.csvQueueStopped");
                        done.Dispose();
                        done = null;
                    }
                }
            }

            if (job != null && done != null)
            {
                using (done)
                {
                    if (!done.Wait(15000))
                        error = Lang.T("w.csvWriteTimeout");
                    else
                        error = job.Error;
                }
            }

            if (error == null) _log(Lang.F("w.manualCsvOk", file), false);
            else _log(Lang.F("w.manualCsvFail", error), true);
        }

        // ==================== 数据文件路径（实现见 Core\CsvExporter.cs） ====================

        public static string ResolveCsvPath(CsvSettings job) { return CsvExporter.ResolveCsvPath(job); }
        // ==================== 安全写信号（写失败只记日志，不影响主流程） ====================

        private void SendBit(BitPoint p, bool value)
        {
            try { _plc.WriteBit(p, value); }
            catch (Exception ex) { WarnThrottled(Lang.F("w.writeBitFail", p, value, ex.Message)); }
        }

        /// <summary>
        /// 心跳 500ms 写一次，点位配错时会疯狂刷日志；
        /// 同一个原因 30 秒内只记一条，第二次起静默，避免把运行日志刷爆。
        /// </summary>
        private void WarnThrottled(string text)
        {
            if (text == _lastWriteWarnText && (DateTime.Now - _lastWriteWarnAt).TotalSeconds < 30) return;
            _lastWriteWarnText = text;
            _lastWriteWarnAt = DateTime.Now;
            _log(text, true);
        }

        private void SendWord(BitPoint p, short value)
        {
            try { _plc.WriteInt16(p, value); }
            catch (Exception ex) { WarnThrottled(Lang.F("w.writeIntFail", p, ex.Message)); }
        }
    }
}
