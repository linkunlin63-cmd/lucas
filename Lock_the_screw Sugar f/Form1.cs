using HslCommunication.Profinet.Omron;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Lock_the_screw.foolSampleSql;
using static Lock_the_screw.Struct;
using Lock_the_screw.SQL;
using System.Threading;
using System.Collections.Concurrent;
using Lock_the_screw.Model;

namespace Lock_the_screw
{
    public partial class Form1 : System.Windows.Forms.Form
    {


        private bool isComboBoxReady = false;
        private ListBoxLogger _logger1;
        private ListBoxLogger _logger2;
        private CancellationTokenSource _plcResetCts;//复位
        private CancellationTokenSource _leftCts;//left
        private CancellationTokenSource _rightCts;//右工位
        private CancellationTokenSource _plcResetrightCts;//复位

        //private CancellationTokenSource _cts;
        private FormResizeHelper resizeHelper;
        private System.Windows.Forms.Timer checkTimer;
        // 为每个扫码枪声明独立的 SerialPort 实例
        private readonly SerialPort spLeftMain = new SerialPort();
        private readonly SerialPort spLeftActuator = new SerialPort();
        private readonly SerialPort spRightMain = new SerialPort();
        public static IPlcCommunicator plc;//plcnx
        AppSettingsReader reader = new AppSettingsReader();
        int MainLength = Convert.ToInt32(ConfigurationManager.AppSettings["MainLength"]);
        int ActuatorLength = Convert.ToInt32(ConfigurationManager.AppSettings["ActuatorLength"]);
        int DelayAlertTime = Convert.ToInt32(ConfigurationManager.AppSettings["delayTIME"]);
        string LineUI = ConfigurationManager.AppSettings["LINE"];
        string MachineNoUI = ConfigurationManager.AppSettings["MachineName"];
        string GB = ConfigurationManager.AppSettings["GB"];
        string NA = ConfigurationManager.AppSettings["NA"];
        string EU = ConfigurationManager.AppSettings["EU"];
        string[] FDWords = new string[2];
        string[] FD = new string[3];

        private ConcurrentQueue<string> barcodeQueue = new ConcurrentQueue<string>();
        private StringBuilder barcodeBuffer = new StringBuilder();// 全局缓冲区，用于存储传入的数据
        private ConcurrentQueue<string> barcodeSubQueue = new ConcurrentQueue<string>();
        private StringBuilder barcodeSubBuffer = new StringBuilder();

        private ConcurrentQueue<string> barcodeSubRIGHTQueue = new ConcurrentQueue<string>();
        private StringBuilder barcodeSubRIGHTBuffer = new StringBuilder();
        // 用于在两个方法之间传递第一个条码
        private string leftMainBarcode;

        string WorkOrder;
        string WorkOrderright;
        string SampleFLAG;
        string SampleFLAGRIGHT;
        String MaintenanceResult;
        String MaintenanceResultRight;

        foolSampleSql samplesql = new foolSampleSql();
        private volatile bool isResetting = false; // volatile 确保多线程可见性
        private volatile bool aa = false;
        private volatile bool bb = false;
        private volatile bool isResettingRight = false; // volatile 确保多线程可见性

        private bool isLeftMainHandlerAttached = false;
        private bool isLeftActutorHandlerAttached = false;
        private bool isRightMainHandlerAttached = false;
        #region//PLCdata
        public class PlcData
        {
            public float A1 { get; set; }
            public float A2 { get; set; }
            public float A3 { get; set; }
            public float B1 { get; set; }
            public float B2 { get; set; }
            public float B3 { get; set; }
            public int Value { get; set; }
            public string JobNo { get; set; } // 添加这个以存储扫码结果
            public string FinalResult { get; set; }
        }
        public class PlcDataM4
        {
            public float A4 { get; set; }
            public float A5 { get; set; }

            public float B4 { get; set; }
            public float B5 { get; set; }

            public int Value { get; set; }
            public string JobNo { get; set; } // 添加这个以存储扫码结果
            public string FinalResult { get; set; }
        }
        #endregion
        public Form1()
        {
            InitializeComponent();
            if (!HslCommunication.Authorization.SetAuthorizationCode("b23b00e2-ce46-4bfc-b33c-71c47c2c11c2"))
            {
                System.Windows.Forms.MessageBox.Show("HslCommunication 授权码无效，请联系开发者获取授权码。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // 假设窗体的初始宽度和高度
            resizeHelper = new FormResizeHelper(this.Width, this.Height);
            // 写入所有控件信息到 Tag
            resizeHelper.WriteInTags(this);
            // 在构造函数或 Load 事件中初始化 Loggers
            _logger1 = new ListBoxLogger(listBox1);
            _logger2 = new ListBoxLogger(listBox2);

            try
            {
                AppSettingsReader reader = new AppSettingsReader();
                string PLC = reader.GetValue("ip_plc", typeof(string)).ToString();
                int _port = (int)reader.GetValue("port_plc", typeof(int));

                var client = new OmronFinsUdp(PLC, _port);
                plc = new HslPlcCommunicator(client);
                System.Windows.Forms.Timer myTimer = new System.Windows.Forms.Timer();
                myTimer.Interval = 2000;  // 设置 1 秒触发一次
                myTimer.Tick += Mytime_Tick2;
                myTimer.Start();
                InitSqlChecker();

            }
            catch (Exception ex)
            {

                _logger1.LogInfo(ex.Message, false);
            }

        }


        #region//resize
        private void Form1_Resize(object sender, EventArgs e)
        {
            resizeHelper.HandleResize(this);
        }
        #endregion
        #region//formload
        private async void Form1_Load(object sender, EventArgs e)
        {
            textBox_MainSN_M4.ReadOnly = true;
            textBox_MainSN_M3.ReadOnly = true;
            textBox_Actuator_SN.ReadOnly = true;
            //plc.Write(PLCArea.Allow_To_PLCRun, false);
            //textBox_MainSN_M4.ReadOnly = true;
            // 在程序启动时，启动后台任务来监听PLC复位信号
            _plcResetCts = new CancellationTokenSource();
            _plcResetrightCts = new CancellationTokenSource();
            //_leftCts = new CancellationTokenSource();//左工站
            //_rightCts = new CancellationTokenSource();
            Task.Run(() => CheckD22Loop(_plcResetCts.Token));
            Task.Run(() => CheckD23Loop(_plcResetrightCts.Token));
            string LINE = reader.GetValue("LINE", typeof(string)).ToString();
            string MachineName = reader.GetValue("MachineName", typeof(string)).ToString();
            LineTSC_result_label.Text = LINE;
            MachineName_result_label.Text = MachineName;
            string AH1 = reader.GetValue("A1_High", typeof(string)).ToString();
            string AL1 = reader.GetValue("A1_Low", typeof(string)).ToString();
            string TH1 = reader.GetValue("T1_High", typeof(string)).ToString();
            string TL1 = reader.GetValue("T1_Low", typeof(string)).ToString();
            string AH2 = reader.GetValue("A2_High", typeof(string)).ToString();
            string AL2 = reader.GetValue("A2_Low", typeof(string)).ToString();
            string T2 = reader.GetValue("T2_High", typeof(string)).ToString();
            string TL2 = reader.GetValue("T2_Low", typeof(string)).ToString();
            string SHIFT1 = ConfigurationManager.AppSettings["Shift1"];
            string SHIFT2 = ConfigurationManager.AppSettings["Shift2"];
            String Foolproof1 = "GB";
            String Foolproof2 = "NA";
            String Foolproof3 = "EU";
            FDWords[0] = SHIFT1;
            FDWords[1] = SHIFT2;
            Class_comboBox.DataSource = FDWords;
            Class_comboBox.SelectedIndex = -1;
            FD[0] = Foolproof1;
            FD[1] = Foolproof2;
            FD[2] = Foolproof3;
            comboBox1_foolproof_SN.DataSource = FD;
            comboBox1_foolproof_SN.SelectedIndex = -1;
            isComboBoxReady = true; // 数据绑定完成，允许触发事件
            //左工站
            if (_leftCts != null)
            {
                _leftCts.Cancel();
                _leftCts.Dispose();
            }
            _leftCts = new CancellationTokenSource();
            Task.Run(async () => await LeftWorkStation(_leftCts.Token));

            if (_rightCts != null)
            {
                _rightCts.Cancel();
                _rightCts.Dispose();
            }
            _rightCts = new CancellationTokenSource();
            Task.Run(async () => await RightWorkStation(_rightCts.Token));//右工站
            //报错，复位，

        }
        #endregion


        #region//扫码open三个扫码枪的open
        //public async Task spLeftMainOpen()
        //{
        //    AppSettingsReader reader = new AppSettingsReader();
        //    ////左工位主体码
        //    try
        //    {
        //        if (!isLeftMainHandlerAttached)
        //        {
        //            var ConfigConfig_Left_MainSN = LoadConfig(reader, "Left_MainSN");
        //            ConfigureSerialPort(spLeftMain, ConfigConfig_Left_MainSN);
        //            if (!spLeftMain.IsOpen) spLeftMain.Open();

        //            spLeftMain.DataReceived -= ReceivespLeftMain;// 先移除，避免重复绑定
        //            spLeftMain.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.ReceivespLeftMain);
        //            isLeftMainHandlerAttached = true;

        //        }


        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        _logger1.LogInfo($"左工位主体码串口配置或打开失败：{ex.Message}", false);
        //        throw;
        //    }
        //}
        public async Task spLeftMainOpen()
        {
            AppSettingsReader reader = new AppSettingsReader();

            try
            {
                if (!isLeftMainHandlerAttached)
                {
                    var config = LoadConfig(reader, "Left_MainSN");

                    // ✅ 1. 配置失败 → 不继续
                    var ok = ConfigureSerialPort(spLeftMain, config);
                    if (!ok)
                    {
                        _logger1.LogInfo("左工位主体串口配置失败，终止打开", false);
                        return;   // ✅ 必须 return
                    }

                    // ✅ 2. 配置成功才允许 Open
                    if (!spLeftMain.IsOpen)
                        spLeftMain.Open();

                    // ✅ 3. 绑定事件
                    spLeftMain.DataReceived -= ReceivespLeftMain;
                    spLeftMain.DataReceived += ReceivespLeftMain;

                    isLeftMainHandlerAttached = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logger1.LogInfo($"左工位主体码串口配置或打开失败：{ex.Message}", false);
                throw;
            }
        }
        public async Task spLeftSubOpen()
        {
            AppSettingsReader reader = new AppSettingsReader();
            try
            {
                if (!isLeftActutorHandlerAttached)
                {
                    var config = LoadConfig(reader, "Left_ActuatorSN");

                    // ✅ 配置失败 → 不继续
                    var ok = ConfigureSerialPort(spLeftActuator, config);
                    if (!ok)
                    {
                        _logger1.LogInfo("左工位执行器串口配置失败，终止打开", false);
                        return;
                    }

                    if (!spLeftActuator.IsOpen)
                        spLeftActuator.Open();

                    spLeftActuator.DataReceived -= this.ReceivespLeftSub;
                    spLeftActuator.DataReceived += this.ReceivespLeftSub;

                    isLeftActutorHandlerAttached = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logger1.LogInfo($"左工位执行器码串口配置或打开失败：{ex.Message}", false);
                throw;
            }
        }
        public async Task spLRightOpen()
        {
            AppSettingsReader reader = new AppSettingsReader();
            try
            {
                if (!isRightMainHandlerAttached)
                {
                    var config = LoadConfig(reader, "Right_MainSN");

                    // ✅ 配置失败 → 不继续
                    var ok = ConfigureSerialPort(spRightMain, config);
                    if (!ok)
                    {
                        _logger2.LogInfo("右工位主体串口配置失败，终止打开", false);
                        return;
                    }

                    if (!spRightMain.IsOpen)
                        spRightMain.Open();

                    spRightMain.DataReceived -= this.ReceivespRight;
                    spRightMain.DataReceived += this.ReceivespRight;

                    isRightMainHandlerAttached = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logger2.LogInfo($"右工位主体码串口配置或打开失败：{ex.Message}", false);
                throw;
            }
        }


        //public async Task spLeftSubOpen()
        //{
        //    AppSettingsReader reader = new AppSettingsReader();
        //    try
        //    {
        //        if (!isLeftActutorHandlerAttached)
        //        {
        //            var config = LoadConfig(reader, "Left_ActuatorSN");
        //            ConfigureSerialPort(spLeftActuator, config);

        //            if (!spLeftActuator.IsOpen) spLeftActuator.Open();
        //            spLeftActuator.DataReceived -= this.ReceivespLeftSub;
        //            spLeftActuator.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.ReceivespLeftSub);
        //            isLeftActutorHandlerAttached = true;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        _logger1.LogInfo($"左工位执行器码串口配置或打开失败：{ex.Message}", false);
        //        throw;
        //    }
        //}
        //public async Task spLRightOpen()
        //{
        //    AppSettingsReader reader = new AppSettingsReader();
        //    try
        //    {
        //        if (!isRightMainHandlerAttached)
        //        {
        //            var config = LoadConfig(reader, "Right_MainSN");

        //            ConfigureSerialPort(spRightMain, config);

        //            if (!spRightMain.IsOpen) spRightMain.Open();
        //            spRightMain.DataReceived -= this.ReceivespRight;
        //            spRightMain.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.ReceivespRight);
        //            isRightMainHandlerAttached = true;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        _logger2.LogInfo($"右工位主体码串口配置或打开失败：{ex.Message}", false);
        //        throw;
        //    }
        //}
        #endregion
        #region//从AppSettings读取串口的配置
        private serialport LoadConfig(AppSettingsReader reader, string prefix)
        {
            try
            {

                var config = new serialport
                {
                    PortName = reader.GetValue($"PortName_{prefix}", typeof(string)).ToString(),
                    BaudRate = (int)reader.GetValue($"baud_rate_{prefix}", typeof(int)),
                    DataBits = (int)reader.GetValue($"DataBits_{prefix}", typeof(int)),
                    StopBits = (int)reader.GetValue($"StopBits_{prefix}", typeof(int)),
                    Parity = reader.GetValue($"Parity_{prefix}", typeof(string)).ToString(),
                    Timeout = 3000 // 或者从配置中读取
                };
                return config;
            }
            catch (Exception ex)
            {
                throw new ConfigurationException($"加载串口配置失败（前缀：{prefix}）", ex);
            }
        }

        private bool ConfigureSerialPort(SerialPort sp, serialport config)
        {
            try
            {
                sp.PortName = config.PortName;
                sp.BaudRate = config.BaudRate;
                sp.DataBits = config.DataBits;
                sp.StopBits = (StopBits)config.StopBits;
                sp.Parity = (Parity)Enum.Parse(typeof(Parity), config.Parity);
                sp.ReadTimeout = config.Timeout;

                return true;   
            }
            catch (Exception e)
            {
                // 记录日志，但不打开串口
                _logger1.LogInfo($"Error configuring port {config.PortName}: {e.Message}", false);
                return false;
            }
        }
        //private bool ConfigureSerialPort(SerialPort sp, serialport config)
        //{
        //    try
        //    {
        //        sp.PortName = config.PortName;
        //        sp.BaudRate = config.BaudRate;
        //        sp.DataBits = config.DataBits;
        //        sp.StopBits = (StopBits)config.StopBits;

        //        if (!Enum.TryParse(config.Parity, true, out Parity parity))
        //            throw new Exception($"Parity 配置非法：{config.Parity}");
        //        sp.Parity = parity;

        //        sp.ReadTimeout = config.Timeout;

        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        _logger1.LogInfo($"串口配置失败（{config.PortName}）：{e.Message}", false);
        //        return false;   // ✅ 必须 return
        //    }
        //}

        #endregion
        #region//left
        #region//左工位的WorkStation
        private async Task LeftWorkStation(CancellationToken cancellationToken)
        {

            while (true)
            {
                try
                {



                    // 在每次循环开始时检查取消请求
                    cancellationToken.ThrowIfCancellationRequested();

                    await TriggerScanLeft(cancellationToken);

                    // 在异步操作后检查取消请求
                    cancellationToken.ThrowIfCancellationRequested();

                    using (var cts = CancellationTokenSource.CreateLinkedTokenSource(new CancellationTokenSource(TimeSpan.FromSeconds(DelayAlertTime)).Token, cancellationToken))
                    {
                        try
                        {
                            //_logger1.LogInfo("sadsa", false);
                            if (!spLeftMain.IsOpen) spLeftMain.Open();
                            spLeftMain.Write("TU");//发送指令
                            //_logger1.LogInfo("fasong", true);
                            string barcode = await ReadSerialDataAsync(cts.Token);
                            _logger1.LogInfo(barcode, true);
                            this.Invoke(new Action(() =>
                            {
                                textBox_MainSN_M3.Text = "";
                               
                            }));
                            await ProcessBarcodeLogic(barcode);//传入进去
                        }
                        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                        {
                            // 这是外部取消，直接退出
                            return;
                        }
                        catch (OperationCanceledException)
                        {
                            _logger1.LogInfo("3s内未扫上，操作超时。", false);
                            plc.Write(PLCArea.QCode_LeftState, 3);
                        }
                        catch (Exception ex)
                        {
                            _logger1.LogInfo($"主体码串口操作异常：{ex.Message}", false);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    // 捕获所有取消请求并退出
                    return;
                }
                catch (Exception ex)
                {
                    await Task.Delay(1000);
                    continue;
                }
            }
        }
        #endregion
        #region//左工位读取扫码枪的信号

        private async Task TriggerScanLeft(CancellationToken cancellationToken)
        {
            while (!aa) // 无限循环
            {
                // 每次循环时检查取消请求
                cancellationToken.ThrowIfCancellationRequested();
                try
                {

                    if (plc.ReadInt32(PLCArea.Notification_scan_code_Left) == 1)
                    {
                        plc.Write(PLCArea.Notification_scan_code_Left, 0);
                        // 清空缓存的条码
                        this.leftMainBarcode = null;
                        ////this.leftSubBarcode = null;
                        //// 清空队列
                        while (barcodeQueue.TryDequeue(out _)) { }
                        while (barcodeSubQueue.TryDequeue(out _)) { }
                        // 清空缓冲区
                        barcodeBuffer.Clear();
                        barcodeSubBuffer.Clear();
                        this.Invoke(new Action(() => _logger1.LogInfo("请开始扫描主体码", true)));
                        return; // 找到信号，正常退出方法
                    }
                }
                catch (Exception ex)
                {
                    ////if (isResetting) return;// 每次循环开始时检查
                    //await Task.Delay(500);
                    // 等待一段时间后重试，避免循环过快
                    await Task.Delay(500, cancellationToken); // 将令牌传递给 Delay
                    continue; // 继续下一次循环
                }
                // 异步等待，避免 CPU 资源浪费
                await Task.Delay(50, cancellationToken); // 将令牌传递给 Delay
            }
            // 当循环退出（因为 isResetting 为 true）时，重置标志
            aa = false;
        }
        #endregion
        #region//左边的主体码receive
        private void ReceivespLeftMain(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // 1. 一次性读取串口中所有可用的数据。
                string receivedData = spLeftMain.ReadExisting();

                // 2. 将数据追加到缓冲区。
                barcodeBuffer.Append(receivedData);

                // 3. 检查是否接收到完整的条码（通常以回车符 '\r' 结束）。

                string bufferContent = barcodeBuffer.ToString();
                Console.WriteLine($"Received: [{receivedData}]");
                Console.WriteLine($"Buffer: [{bufferContent}]");
                if (bufferContent.Contains("\r"))
                {
                    // 4. 提取完整的条码字符串并清理。
                    string completeBarcode = bufferContent.Substring(0, bufferContent.IndexOf('\r')).Trim();

                    // 5. 清空缓冲区，为下一次扫描做准备。
                    barcodeBuffer.Clear();
                    // 5. 将完整的条码放入队列，等待 LeftWorkStation 处理
                    barcodeQueue.Enqueue(completeBarcode);

                }

            }

            catch (Exception ex)
            {
                _logger1.LogInfo($"主体码串口数据接收异常: {ex.Message}", false);
                //try
                //{
                //    if (!spLeftMain.IsOpen) spLeftMain.Open();
                //}
                //catch (Exception openEx)
                //{
                //    _logger1.LogInfo($"主体码尝试重新打开串口失败: {openEx.Message}", false);
                //}

            }

        }
        #region//左边主体码的缓存
        async Task<string> ReadSerialDataAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (barcodeQueue.TryDequeue(out string barcode))
                {
                    return barcode; // 成功读取到数据，立即返回
                }

                // 短暂休眠，避免在队列为空时CPU过载
                await Task.Delay(50, cancellationToken);
            }

            // 如果循环因超时被取消，抛出异常
            cancellationToken.ThrowIfCancellationRequested();
            return null; // 不可达
        }
        #endregion
        #endregion
        #region//左工位主体码扫码流程
        private async Task ProcessBarcodeLogic(string barcode)
        {
            if (isResetting) return;

            if (Sure_button.Visible)
            {
                this.Invoke(new Action(() =>
                {
                    MessageBox.Show("当前流程未确认，请先点击确认按钮。",
                       "流程未完成",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Warning);
                }));
                return;
            }
           
            CleanView1();
            int pIndex = barcode.IndexOf("P");
            if (pIndex < 0)
            {
                _logger1.LogInfo("请扫描正确的主体码", false);
                plc.Write(PLCArea.QCode_LeftState, 2);
                this.Invoke(new Action(() => textBox_MainSN_M3.Text = ""));
                return;
            }

            string mainCode = barcode.Substring(pIndex);

            // 检查条码长度
            if (mainCode.Length != MainLength)
            {
                _logger1.LogInfo("主体码长度不对", false);
                plc.Write(PLCArea.QCode_LeftState, 2);
                this.Invoke(new Action(() => textBox_MainSN_M3.Text = ""));
                return;
            }

            string fd = string.Empty;
            this.Invoke(new Action(() =>
            {
                textBox_MainSN_M3.Text = mainCode;//左边主体码显示出来
                fd = comboBox1_foolproof_SN.Text;//左边的防呆的combox
            }));
            string selectedRegion = fd.ToUpper();
            bool isRegionMatch = false;

            if (selectedRegion == "NA" && mainCode.Contains(NA))
                isRegionMatch = true;
            else if (selectedRegion == "EU" && mainCode.Contains(EU))
                isRegionMatch = true;
            else if (selectedRegion == "GB" && mainCode.Contains(GB))
                isRegionMatch = true;

            if (!isRegionMatch)
            {
                _logger1.LogInfo("左主体码区域错误或不符合所选区域要求", false);
                this.Invoke(new Action(() => textBox_MainSN_M3.Text = ""));
                plc.Write(PLCArea.QCode_LeftState, 2);
                return;
            }
            //开始进行主体码防呆的判断
            string leftMainSN = mainCode.Substring(0, MainLength);
            //string leftMainSN = mainCode.Substring(0, 5);
            SampleModel sample = new SampleModel { JobNo = leftMainSN };
            var sampleResult = samplesql.QuerySampleResult(sample);
            int a = samplesql.CheackM3sampleName(leftMainSN);
            //_logger1.LogInfo($"状态: {sampleResult.Status}, 结果: {sampleResult.MaintenanceResult}", false);

            if (sampleResult != null && sampleResult.Status=="OK")
            {
                if (a != 0)
                {
                    //防呆的产品开始做
                    _logger1.LogInfo("防呆产品 " + leftMainSN, true);
                    MaintenanceResult = sampleResult.MaintenanceResult; // 防呆产品的实际的结果
                    WorkOrder = "12345";
                    SampleFLAG = "Y";//防呆样品
                    plc.Write(PLCArea.QCode_LeftState, 1);
                    //_logger1.LogInfo("扫上了", true);
                    await OnPLCLeft(true);
                    if (isResetting) return;
                }
                else
                {
                    _logger1.LogInfo("左主体防呆产品不是本工站的防呆样品", false);
                    this.Invoke(new Action(() => textBox_MainSN_M3.Text = ""));
                    plc.Write(PLCArea.QCode_LeftState, 10);
                    return;
                }
            }
            else
            {

                await ValidateAndProcessNormalBarcode(leftMainSN);//开始主体码的工站前一站进行判断
                if (isResetting) return;
            }
        }
        private async Task ValidateAndProcessNormalBarcode(string mainSN, bool force = false)
        {
            if (isResetting) return;
            if (force)
            {
                _logger1.LogInfo("强制执行模式已激活。", false);
                WorkOrder = "FORCE_MODE";
                SampleFLAG = "N";
                this.leftMainBarcode = mainSN;
                await LeftWorkStation_Sub();
                if (isResetting) return;
                return;
            }
            RivertModel riv = new RivertModel { JobNo = mainSN };
            AttachmentModel attach = new AttachmentModel { JobNo = mainSN };
            SqlLast sql = new SqlLast();

            // 注意：这里的数据库查询方法可能需要改为异步版本，以避免阻塞UI线程
            string workOrder1 = sql.QueryAoiResult(riv);//前一站
            string workOrder2 = sql.QueryRMGResultM3(attach);//本站查询本站的结果是否通过或者锁定

            if (workOrder1.Equals("ng"))
            {
                _logger1.LogInfo($"{mainSN} 上一站不合格或不存在", false);
                this.Invoke(new Action(() => textBox_MainSN_M3.Text = ""));
                plc.Write(PLCArea.QCode_LeftState, 4);
            }
            else if (!workOrder2.Equals("ok"))
            {
                _logger1.LogInfo(workOrder2, false);
                this.Invoke(new Action(() => textBox_MainSN_M3.Text = ""));
                plc.Write(PLCArea.QCode_LeftState, workOrder2.Equals("FAIL") ? 5 : 6);
            }
            else
            {
                //正常的本工站
                WorkOrder = workOrder1;
                _logger1.LogInfo("主体码验证成功，正在等待执行器码...", true);
                SampleFLAG = "N";
                this.leftMainBarcode = mainSN;//主体码的缓存
                await LeftWorkStation_Sub();//开始执行器的码
                if (isResetting) return;
            }
        }
        #endregion


        #region//执行器的码的receive

        private void ReceivespLeftSub(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string receivedData = spLeftActuator.ReadExisting();
                barcodeSubBuffer.Append(receivedData);
                string bufferContent = barcodeSubBuffer.ToString();
                if (bufferContent.Contains("\r"))
                {
                    string completeBarcode = bufferContent.Substring(0, bufferContent.IndexOf('\r')).Trim();
                 
                    barcodeSubBuffer.Clear();
                    barcodeSubQueue.Enqueue(completeBarcode);
                }
            }
            catch (Exception ex)
            {
                _logger1.LogInfo($"附属件码串口数据接收异常: {ex.Message}", false);
            }
        }
        #endregion
        #region//执行器的缓存
        async Task<string> ReadSerialDataAsync(CancellationToken cancellationToken, ConcurrentQueue<string> queue)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (queue.TryDequeue(out string barcode))
                {
                    return barcode;
                }
                await Task.Delay(50, cancellationToken);
            }
            cancellationToken.ThrowIfCancellationRequested();
            return null;
        }
        #endregion
        #region//左工位执行器码的流程
        private async Task LeftWorkStation_Sub()
        {
            if (isResetting) return; // 方法开始时检查
            _logger1.LogInfo("请扫描执行器码", true);

            using (var cts = CancellationTokenSource.CreateLinkedTokenSource(new CancellationTokenSource(TimeSpan.FromSeconds(DelayAlertTime)).Token))
            {
                try
                {
                    if (isResetting) return;
                    if (!spLeftActuator.IsOpen) spLeftActuator.Open();
                    spLeftActuator.Write("T");
                    if (isResetting) return;
                   // 等待数据
                   string subBarcode = await ReadSerialDataAsync(cts.Token, barcodeSubQueue);
                    _logger1.LogInfo(subBarcode, true);
                    //_logger1.LogInfo($"Length: {subBarcode.Length}", true);
                    if (isResetting) return; // await 之后检查
                    // 如果代码执行到这里，说明成功收到数据。
                    this.Invoke(new Action(() =>
                    {
                        textBox_Actuator_SN.Text = ""; // 清空旧数据
                        textBox_Actuator_SN.Text = subBarcode;
                    }));
                    // 两个码都已成功，进行最终处理
                    await FinalizeProcess(this.leftMainBarcode, subBarcode);
                    if (isResetting) return; // await 之后检查
                }
                catch (TaskCanceledException)
                {
                    _logger1.LogInfo("3s内未扫上，执行器码操作超时。", false);
                    plc.Write(PLCArea.QCode_LeftState, 3);
                }
                catch (Exception ex)
                {
                    _logger1.LogInfo($"左工位执行器流程异常：{ex.Message}", false);
                }
                //finally
                //{
                //    _cts.Dispose();
                //    _cts = null;
                //}
            }
        }
        #endregion
        #region//执行器的码扫码的一些卡站
        private async Task FinalizeProcess(string mainBarcode, string subBarcode)
        {
            if (isResetting) return; // 方法开始时检查
            // 步骤1: 验证附属件码的格式和长度
            int pIndex = subBarcode.IndexOf("P");
            if (pIndex < 0 || subBarcode.Length != ActuatorLength)
            {
                _logger1.LogInfo("执行器码格式不正确或长度不足。", false);
                plc.Write(PLCArea.QCode_LeftState, 2); // 错误码 7: 格式/长度错误
                this.Invoke(new Action(() => textBox_Actuator_SN.Text = ""));
                return;
            }
            string leftActuatorSN = subBarcode.Substring(0, ActuatorLength);
            // 步骤2: 根据区域码进行验证没gbnaeu的区分

            SqlLast sqlHandler = new SqlLast();
            int isActuatorUsed = sqlHandler.CheackM3XZQ(leftActuatorSN);
            if (isActuatorUsed > 0)
            {
                _logger1.LogInfo($"该执行器 {leftActuatorSN} 已使用。", false);
                plc.Write(PLCArea.QCode_LeftState, 7); // 新的错误码 8: 条码已使用
                this.Invoke(new Action(() => textBox_Actuator_SN.Text = ""));
                return;
            }

            int isMainBarcodeBound = sqlHandler.CheackM3XZQmainsn(mainBarcode);
            if (isMainBarcodeBound == 0)
            {
                _logger1.LogInfo("上一站主体码没有在绑定表里找到。", false);
                plc.Write(PLCArea.QCode_LeftState, 8); // 新的错误码 10: 上一站绑定失败
                this.Invoke(new Action(() => textBox_Actuator_SN.Text = ""));
                return;
            }

            try
            {
                _logger1.LogInfo("所有验证通过，流程成功结束。", true);
                plc.Write(PLCArea.QCode_LeftState, 1); // 成功完成
                OnPLCLeft(false);
            }
            catch (Exception ex)
            {
                _logger1.LogInfo($"数据库操作或流程异常：{ex.Message}", false);
                this.Invoke(new Action(() => textBox_Actuator_SN.Text = ""));

            }

        }
        #endregion
        #region//左工位的读取
        private async Task OnPLCLeft(bool isFoolproof)
        {
            try
            {
               
                // 确保流程可以继续，并获取 PLC 数据
                await getcontinueAsync();
                
                PlcData allData = await GetDATA();

                allData.JobNo = textBox_MainSN_M3.Text;
                int res = SavaData1(allData);//插入正常的表格，三条数据

                // 如果是“防呆”流程，同时保存到样本表并检查结果
                if (isFoolproof)
                {
                    int re = SavaDataSample(allData);
                    if (res == 3 && re == 1)
                    {
                        _logger1.LogInfo("正常数据和防呆数据存入数据库成功！", true);
                        plc.Write(PLCArea.Read_OK_Left, 1);//报警比较还没有，如果不一样需要报警
                        //报警需要写
                        if (allData.FinalResult != MaintenanceResult)
                        {
                            string alertMessage = $"防呆产品测试结果不一致！\n" +
                                          $"实际结果: {allData.FinalResult}\n" +
                                          $"维护结果: {MaintenanceResult}";

                            _logger1.LogInfo($"【报警】{alertMessage}", false);

                            // 确保在UI线程上显示弹窗
                            this.Invoke(new Action(() =>
                            {
                                MessageBox.Show(alertMessage, "防呆产品报警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }));
                        }
                        //plc.Write(PLCArea.Read_OK_Left, 1);//报警比较还没有，如果不一样需要报警
                    }
                    else
                    {
                        _logger1.LogInfo("防呆数据存入数据库失败！", false);

                    }
                }
                else // 否则，这是正常流程
                {
                    if (res == 3)
                    {

                        _logger1.LogInfo("正常数据存入数据库成功！", true);
                        if (UpdateSql() == 1)
                        {
                            _logger1.LogInfo("执行器SN绑定成功", true);
                            await Statisticaltime();
                            plc.Write(PLCArea.Read_OK_Left, 1);
                            //良率的判断
                        }
                        else
                        {
                            _logger1.LogInfo("执行器SN绑定失败,未查询到线束绑定信息", false);
                        }


                    }
                    else
                    {
                        _logger1.LogInfo("正常数据存入数据库失败！", false);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger1.LogInfo($"左工位数据处理异常：{ex.Message}", false);
            }
        }
        #endregion
        #region//执行器更新
        // 示例的 UpdateSql 方法，请根据您的实际实现进行调整
        private int UpdateSql()//防呆码数据的更新
        {
            int res = 0;

            Invoke(new Action(() =>
            {
                SNBINDModel mode = new SNBINDModel()
                {
                    JobNo = textBox_MainSN_M3.Text,
                    ACode = textBox_Actuator_SN.Text,


                };
                SqlLast SQL1 = new SqlLast();
                res = SQL1.LockZXQ(mode);
            }));

            return res;

        }
        #endregion
        #region//防呆产品防呆表更新
        private int SavaDataSample(PlcData data)
        {
            // ⚠️ 移除 Invoke 块，因为这个方法不应该接触UI
            Sample_InspectionModel model = new Sample_InspectionModel
            {
                OperationName = "FGOP08",
                // 确保 MaintenanceResult 也有一个数据源，否则它可能是null
                MaintenanceResult = MaintenanceResult,
                ActualResult = data.FinalResult, // 从参数中获取结果
                JobNo = data.JobNo,

            };

            SqlLast s = new SqlLast();
            return s.AddTestSamplc(model);
        }
        #endregion
        #region//M3正常表的更新
        private int SavaData1(PlcData data)
        {
            AttachmentModel model = new AttachmentModel
            {
                WorkOrder = WorkOrder,
                JobNo = data.JobNo,
                Line = LineTSC_result_label.Text,
                MachineNO = MachineName_result_label.Text,
                WorkShift = Class_comboBox.Text,

                AngleValue1 = data.A1.ToString(),
                AngleValue2 = data.A2.ToString(),
                AngleValue3 = data.A3.ToString(),
                TorqueValue1 = data.B1.ToString(),
                TorqueValue2 = data.B2.ToString(),
                TorqueValue3 = data.B3.ToString(),

                CreateUser = WorkNumber_textBox.Text,
                SampleFlag = SampleFLAG,
                Result = data.FinalResult,          // <-- 直接使用 data.FinalResult
                Result_AngleValue = data.FinalResult, // <-- 直接使用 data.FinalResult
                Result_TorqueValue = data.FinalResult, // <-- 直接使用 data.FinalResult
                KeyValue = "0"
            };

            SqlLast s = new SqlLast();
            return s.AddTest1(model);//插入3条
        }
        #endregion

        #region//读取数据防呆左plc通知读取

        public async Task getcontinueAsync()
        {
            if (isResetting) return;
            while (true)
            {
                await Task.Delay(1500); // ✅ 非阻塞等待
                if (plc.ReadInt32(PLCArea.Notify_the_host_to_read_data_Left) == 1)
                {
                    plc.Write(PLCArea.Notify_the_host_to_read_data_Left, 0);
                    _logger1.LogInfo("数据读取中", true);
                    break;
                }
            }
        }
        #endregion
        #region//左工位的数据get
        private async Task<PlcData> GetDATA()
        {
            try
            {
                float AH1 = float.Parse(ConfigurationManager.AppSettings["A1_High"]);
                float AL1 = float.Parse(ConfigurationManager.AppSettings["A1_Low"]);
                //int TH1 = Convert.ToInt16(reader.GetValue("T1_High", typeof(string)).ToString());
                //int TL1 = Convert.ToInt16(reader.GetValue("T1_Low", typeof(string)));
                float TH1 = float.Parse(reader.GetValue("T1_High", typeof(string)).ToString());
                float TL1 = float.Parse(reader.GetValue("T1_Low", typeof(string)).ToString());





                PlcData data = new PlcData
                {
                    A1 = plc.ReadFloat(PLCArea.Angle1),
                    A2 = plc.ReadFloat(PLCArea.Angle2),
                    A3 = plc.ReadFloat(PLCArea.Angle3),
                    B1 = plc.ReadFloat(PLCArea.Torque1)/1000f,
                    B2 = plc.ReadFloat(PLCArea.Torque2)/1000f,
                    B3 = plc.ReadFloat(PLCArea.Torque3)/1000f,
                    //Value = plc.ReadShort16(PLCArea.Left_Result)
                };

                // 3. 将所有UI更新和逻辑判断都集中在Invoke块中
                Invoke(new Action(() =>
                {
                    // 默认所有值都合格
                    bool allValuesPass = true;

                    // 检查每个角度值并更新UI颜色
                    bool a1Pass = data.A1 > AL1 && data.A1 < AH1;
                    label_A1_Value.Text = data.A1.ToString();
                    label_A1_Value.ForeColor = a1Pass ? Color.Black : Color.Red;
                    allValuesPass &= a1Pass; // 使用按位与操作，只要有一个为假，结果就为假

                    bool a2Pass = data.A2 > AL1 && data.A2 < AH1;
                    label_A2_Value.Text = data.A2.ToString();
                    label_A2_Value.ForeColor = a2Pass ? Color.Black : Color.Red;
                    allValuesPass &= a2Pass;

                    bool a3Pass = data.A3 > AL1 && data.A3 < AH1;
                    label_A3_Value.Text = data.A3.ToString();
                    label_A3_Value.ForeColor = a3Pass ? Color.Black : Color.Red;
                    allValuesPass &= a3Pass;

                    // 检查每个扭矩值并更新UI颜色
                    bool t1Pass = data.B1 > TL1 && data.B1 < TH1;
                    label_T1_Value.Text = data.B1.ToString();
                    label_T1_Value.ForeColor = t1Pass ? Color.Black : Color.Red;
                    allValuesPass &= t1Pass;

                    bool t2Pass = data.B2 > TL1 && data.B2 < TH1;
                    label_T2_Value.Text = data.B2.ToString();
                    label_T2_Value.ForeColor = t2Pass ? Color.Black : Color.Red;
                    allValuesPass &= t2Pass;

                    bool t3Pass = data.B3 > TL1 && data.B3 < TH1;
                    label_T3_Value.Text = data.B3.ToString();
                    label_T3_Value.ForeColor = t3Pass ? Color.Black : Color.Red;
                    allValuesPass &= t3Pass;

                    // 根据所有值的检查结果，决定最终结果的显示
                    if (allValuesPass)
                    {
                        label_Test_FinalResults_M3.Text = "PASS";
                        label_Test_FinalResults_M3.ForeColor = Color.Green;
                        data.FinalResult = "PASS";
                    }
                    else
                    {
                        label_Test_FinalResults_M3.Text = "FAIL";
                        label_Test_FinalResults_M3.ForeColor = Color.Red;
                        data.FinalResult = "FAIL";
                    }


                }));

                return data;
            }
            catch (Exception ex)
            {
                _logger1.LogInfo($"读取PLC数据时出错: {ex.Message}", false);

                throw;
            }

        }
        #endregion
        #endregion

        #region//右主体码的receive


        private void ReceivespRight(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // 1. 一次性读取串口中所有可用的数据。
                string receivedData = spRightMain.ReadExisting();

                // 2. 将数据追加到缓冲区。
                barcodeSubRIGHTBuffer.Append(receivedData);

                // 3. 检查是否接收到完整的条码（通常以回车符 '\r' 结束）。
                string bufferContent = barcodeSubRIGHTBuffer.ToString();
                if (bufferContent.Contains("\r"))
                {
                    // 4. 提取完整的条码字符串并清理。
                    string completeBarcode = bufferContent.Substring(0, bufferContent.IndexOf('\r')).Trim();

                    // 5. 清空缓冲区，为下一次扫描做准备。
                    barcodeSubRIGHTBuffer.Clear();
                    // 5. 将完整的条码放入队列，等待 LeftWorkStation 处理
                    barcodeSubRIGHTQueue.Enqueue(completeBarcode);

                }

            }

            catch (Exception ex)
            {
                _logger2.LogInfo($"串口数据接收异常: {ex.Message}", false);
                //try
                //{
                //    if (!spLeftMain.IsOpen) spLeftMain.Open();
                //}
                //catch (Exception openEx)
                //{
                //    _logger2.LogInfo($"尝试重新打开串口失败: {openEx.Message}", false);
                //}

            }

        }
        #endregion
        #region
        #region//右边工站循环读取Woeksatation

        private async Task RightWorkStation(CancellationToken cancellationToken)
        {
            while (true)
            {
                try
                {

                    // 在每次循环开始时检查取消请求
                    cancellationToken.ThrowIfCancellationRequested();

                    await TriggerScanRight(cancellationToken);

                    // 在异步操作后检查取消请求
                    cancellationToken.ThrowIfCancellationRequested();

                    using (var cts = CancellationTokenSource.CreateLinkedTokenSource(new CancellationTokenSource(TimeSpan.FromSeconds(DelayAlertTime)).Token, cancellationToken))
                    {
                        try
                        {
                            if (!spRightMain.IsOpen) spRightMain.Open();
                            spRightMain.Write("TU");

                            // 等待扫码数据，如果3秒内未收到，会抛出 OperationCanceledException
                            string barcode = await ReadSerialRightDataAsync(cts.Token);
                            _logger2.LogInfo(barcode, true);
                            this.Invoke(new Action(() =>
                            {
                                textBox_MainSN_M4.Text = "";
                            }));
                           await ProcessBarcodeLogicRight(barcode);
                        }
                        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                        {
                            // 这是外部取消，直接退出
                            return;
                        }
                        catch (OperationCanceledException)
                        {
                            _logger2.LogInfo("3s内未扫上，操作超时。", false);
                            plc.Write(PLCArea.QCode_RightState, 3);
                        }
                        catch (Exception ex)
                        {
                            _logger2.LogInfo($"串口操作异常：{ex.Message}", false);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    // 捕获所有取消请求并退出
                    return;
                }
                catch (Exception ex)
                {
                    await Task.Delay(1000);
                    continue;
                }
            }
        }
        async Task<string> ReadSerialRightDataAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (barcodeSubRIGHTQueue.TryDequeue(out string barcode))
                {
                    return barcode; // 成功读取到数据，立即返回
                }

                // 短暂休眠，避免在队列为空时CPU过载
                await Task.Delay(50, cancellationToken);
            }

            // 如果循环因超时被取消，抛出异常
            cancellationToken.ThrowIfCancellationRequested();
            return null; // 不可达
        }
        #endregion
        #region//右边读码程序
        private async Task ProcessBarcodeLogicRight(string barcode)
        {
            if (isResettingRight) return;

          
            if (Sure_button.Visible)
            {
                this.Invoke(new Action(() =>
                {
                    MessageBox.Show("当前流程未确认，请先点击确认按钮。",
                       "流程未完成",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Warning);
                }));
                return;
            }
            CleanView2();
            int pIndex = barcode.IndexOf("P");
            if (pIndex < 0)
            {
                _logger2.LogInfo("请扫描正确的主体码", false);
                plc.Write(PLCArea.QCode_RightState, 2);
                this.Invoke(new Action(() => textBox_MainSN_M4.Text = ""));
                return;
            }

            string mainCode = barcode.Substring(pIndex);

            // 检查条码长度
            if (mainCode.Length != MainLength)
            {
                _logger2.LogInfo("主体码长度不对", false);
                plc.Write(PLCArea.QCode_RightState, 2);
                this.Invoke(new Action(() => textBox_MainSN_M4.Text = ""));
                return;
            }

            string fd = string.Empty;
            this.Invoke(new Action(() =>
            {
                textBox_MainSN_M4.Text = mainCode;//左边主体码显示出来
                fd = comboBox1_foolproof_SN.Text;//左边的防呆的combox
            }));
            string selectedRegion = fd.ToUpper();
            bool isRegionMatch = false;

            if (selectedRegion == "NA" && mainCode.Contains(NA))
                isRegionMatch = true;
            else if (selectedRegion == "EU" && mainCode.Contains(EU))
                isRegionMatch = true;
            else if (selectedRegion == "GB" && mainCode.Contains(GB))
                isRegionMatch = true;

            if (!isRegionMatch)
            {
                _logger2.LogInfo("右主体码区域错误或不符合所选区域要求", false);
                this.Invoke(new Action(() => textBox_MainSN_M4.Text = ""));
                plc.Write(PLCArea.QCode_RightState, 2);
                return;
            }
            //开始进行主体码防呆的判断
            string RightMainSN = mainCode.Substring(0, MainLength);
            SampleModel sample = new SampleModel { JobNo = RightMainSN };
            var sampleResult = samplesql.QuerySampleResult(sample);
            int b = samplesql.CheackM4rightsampleName(RightMainSN);
            if (sampleResult != null && sampleResult.Status=="OK")
            {
                if (b != 0)
                {
                    //防呆的产品开始做
                    _logger2.LogInfo("防呆产品 " + RightMainSN, true);
                    MaintenanceResultRight = sampleResult.MaintenanceResult; // 防呆产品的实际的结果
                    WorkOrderright = "12345";
                    SampleFLAGRIGHT = "Y";//防呆样品
                    plc.Write(PLCArea.QCode_RightState, 1);
                    await OnPLCRIGHT(true);//开始让锁螺丝锁
                    if (isResettingRight) return;
                }
                else
                {
                    _logger2.LogInfo("右主体防呆产品不是本工站的防呆样品", false);
                    this.Invoke(new Action(() => textBox_MainSN_M4.Text = ""));
                    plc.Write(PLCArea.QCode_RightState, 7);
                    return;
                }
            }
            else
            {

              
                await ValidateAndProcessNormalBarcodeRIGHT(RightMainSN);//开始主体码的工站前一站进行判断
                if (isResettingRight) return;
            }
        }

        private async Task ValidateAndProcessNormalBarcodeRIGHT(string mainSN)
        {
            if (isResettingRight) return;
            AttachmentModel riv = new AttachmentModel { JobNo = mainSN };
            Actuator_Model act = new Actuator_Model { JobNo = mainSN };
            SqlNow SQL = new SqlNow();
        
            // 注意：这里的数据库查询方法可能需要改为异步版本，以避免阻塞UI线程
            string workOrder1 = SQL.QueryATTachResult(riv);//前一站
        
            string workOrder2 = SQL.QueryRMGResultM4(act);//本站查询本站的结果是否通过或者锁定
          
            if (workOrder1.Equals("ng"))
            {
                _logger2.LogInfo($"{mainSN} 上一站不合格或不存在", false);
                this.Invoke(new Action(() => textBox_MainSN_M4.Text = ""));
                plc.Write(PLCArea.QCode_RightState, 4);
            }
            else if (!workOrder2.Equals("ok"))
            {
                //Console.WriteLine("准备写日志: " + workOrder2);
                _logger2.LogInfo(workOrder2, false);
                this.Invoke(new Action(() => textBox_MainSN_M4.Text = ""));
                plc.Write(PLCArea.QCode_RightState, workOrder2.Equals("FAIL") ? 5 : 6);
            }
            else
            {
                //正常的本工站
                WorkOrderright = workOrder1;
                _logger2.LogInfo("主体码验证成功", true);
                plc.Write(PLCArea.QCode_RightState, 1);
                SampleFLAGRIGHT = "N";
                await OnPLCRIGHT(false);
                if (isResettingRight) return;
            }
        }
        private async Task OnPLCRIGHT(bool isFoolproof)
        {
            try
            {
                // 确保流程可以继续，并获取 PLC 数据

                await getcontinueAsyncRight();
                PlcDataM4 allData = await GetDATAright();

                allData.JobNo = textBox_MainSN_M4.Text;
                int res = SavaDataright(allData);//插入正常的表格，两条数据

                // 如果是“防呆”流程，同时保存到样本表并检查结果
                if (isFoolproof)
                {
                    int re = SavaDataSampleRIGHT(allData);
                    if (res == 2 && re == 1)
                    {
                        _logger2.LogInfo("正常数据和防呆数据存入数据库成功！", true);
                        plc.Write(PLCArea.Read_OK_Right, 1);//报警比较还没有，如果不一样需要报警
                        //报警需要写
                        if (allData.FinalResult != MaintenanceResultRight)
                        {
                            string alertMessage = $"防呆产品测试结果不一致！\n" +
                                          $"实际结果: {allData.FinalResult}\n" +
                                          $"维护结果: {MaintenanceResultRight}";

                            _logger2.LogInfo($"【报警】{alertMessage}", false);

                            // 确保在UI线程上显示弹窗
                            this.Invoke(new Action(() =>
                            {
                                MessageBox.Show(alertMessage, "防呆产品报警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }));
                        }
                        //plc.Write(PLCArea.Read_OK_Right, 1);//报警比较还没有，如果不一样需要报警
                    }
                    else
                    {
                        _logger2.LogInfo("防呆数据存入数据库失败！", false);

                    }
                }
                else // 否则，这是正常流程
                {
                    if (res == 2)
                    {

                        _logger2.LogInfo("正常数据存入数据库成功！", true);
                        await Statisticaltime();
                        plc.Write(PLCArea.Read_OK_Right, 1);

                    }
                    else
                    {
                        _logger2.LogInfo("正常数据存入数据库失败！", false);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger2.LogInfo($"左工位数据处理异常：{ex.Message}", false);
            }
        }
        public async Task getcontinueAsyncRight()
        {
            if (isResettingRight) return;
            while (true)
            {
                await Task.Delay(1500); // ✅ 非阻塞等待
                if (plc.ReadInt32(PLCArea.Notify_the_host_to_read_data_right) == 1)
                {
                    plc.Write(PLCArea.Notify_the_host_to_read_data_right, 0);
                    _logger2.LogInfo("数据读取中", true);
                    break;
                }
            }
        }
        private async Task<PlcDataM4> GetDATAright()
        {
            try
            {
                float AH2 = float.Parse(ConfigurationManager.AppSettings["A2_High"]);
                float AL2 = float.Parse(ConfigurationManager.AppSettings["A2_Low"]);
                //int TH2 = Convert.ToInt16(reader.GetValue("T2_High", typeof(string)).ToString());
                //int TL2 = Convert.ToInt16(reader.GetValue("T2_Low", typeof(string)));
                float TH2 = float.Parse(reader.GetValue("T2_High", typeof(string)).ToString());
                float TL2 = float.Parse(reader.GetValue("T2_Low", typeof(string)).ToString());


                PlcDataM4 data = new PlcDataM4
                {
                    A4 = plc.ReadFloat(PLCArea.Angle4),
                    A5 = plc.ReadFloat(PLCArea.Angle5),
                    B4 = plc.ReadFloat(PLCArea.Torque4)/1000f,
                    B5 = plc.ReadFloat(PLCArea.Torque5)/1000f,

                    //Value = plc.ReadShort16(PLCArea.Left_Result)
                };

                // 3. 将所有UI更新和逻辑判断都集中在Invoke块中
                Invoke(new Action(() =>
                {
                    // 默认所有值都合格
                    bool allValuesPass = true;

                    // 检查每个角度值并更新UI颜色
                    bool a4Pass = data.A4 > AL2 && data.A4 < AH2;
                    label_A4_Value.Text = data.A4.ToString();
                    label_A4_Value.ForeColor = a4Pass ? Color.Black : Color.Red;
                    allValuesPass &= a4Pass; // 使用按位与操作，只要有一个为假，结果就为假
                    bool a5Pass = data.A5 > AL2 && data.A5 < AH2;
                    label_A5_Value.Text = data.A5.ToString();
                    label_A5_Value.ForeColor = a5Pass ? Color.Black : Color.Red;
                    allValuesPass &= a5Pass;
                    // 检查每个扭矩值并更新UI颜色
                    bool t4Pass = data.B4 > TL2 && data.B4 < TH2;
                    label_T4_Value.Text = data.B4.ToString();
                    label_T4_Value.ForeColor = t4Pass ? Color.Black : Color.Red;
                    allValuesPass &= t4Pass;
                    bool t5Pass = data.B5 > TL2 && data.B5 < TH2;
                    label_T5_Value.Text = data.B5.ToString();
                    label_T5_Value.ForeColor = t5Pass ? Color.Black : Color.Red;
                    allValuesPass &= t5Pass;


                    // 根据所有值的检查结果，决定最终结果的显示
                    if (allValuesPass)
                    {
                        label_Test_FinalResults_M4.Text = "PASS";
                        label_Test_FinalResults_M4.ForeColor = Color.Green;
                        data.FinalResult = "PASS";
                    }
                    else
                    {
                        label_Test_FinalResults_M4.Text = "FAIL";
                        label_Test_FinalResults_M4.ForeColor = Color.Red;
                        data.FinalResult = "FAIL";
                    }


                }));

                return data;
            }
            catch (Exception ex)
            {
                _logger2.LogInfo($"读取PLC数据时出错: {ex.Message}", false);

                throw;
            }

        }
        private int SavaDataright(PlcDataM4 data)
        {

            Actuator_Model mode = new Actuator_Model
            {
                WorkOrder = WorkOrderright,
                JobNo = data.JobNo,
                Line = LineTSC_result_label.Text,
                MachineNO = MachineName_result_label.Text,
                WorkShift = Class_comboBox.Text,
                AngleValue4 = data.A4.ToString(),
                AngleValue5 = data.A5.ToString(),
                TorqueValue4 = data.B4.ToString(),
                TorqueValue5 = data.B5.ToString(),
                CreateUser = WorkNumber_textBox.Text,
                SampleFlag = SampleFLAGRIGHT,
                Result = data.FinalResult,          // <-- 直接使用 data.FinalResult
                Result_AngleValue = data.FinalResult, // <-- 直接使用 data.FinalResult
                Result_TorqueValue = data.FinalResult, // <-- 直接使用 data.FinalResult
                KeyValue = "0"
            };
            SqlNow s = new SqlNow();
            return s.AddTestright(mode);//插入2条
        }

        private int SavaDataSampleRIGHT(PlcDataM4 data)
        {
            // ⚠️ 移除 Invoke 块，因为这个方法不应该接触UI
            Sample_InspectionModel model = new Sample_InspectionModel
            {
                OperationName = "FGOP23",
                // 确保 MaintenanceResult 也有一个数据源，否则它可能是null
                MaintenanceResult = MaintenanceResultRight,//防呆样品的结果
                ActualResult = data.FinalResult, // 从参数中获取结果
                JobNo = data.JobNo,

            };

            SqlLast s = new SqlLast();
            return s.AddTestSamplc(model);
        }
        #endregion

        private async Task TriggerScanRight(CancellationToken cancellationToken)
        {
            while (!bb) // 无限循环
            {

                try
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (plc.ReadInt32(PLCArea.Notification_scan_code_Right) == 1)
                    {
                        plc.Write(PLCArea.Notification_scan_code_Right, 0);
                        while (barcodeSubRIGHTQueue.TryDequeue(out _)) { }
                        barcodeSubRIGHTBuffer.Clear();
                        this.Invoke(new Action(() => _logger2.LogInfo("请扫描主体码", true)));
                        return; // 找到信号，正常退出方法
                    }
                }
                catch (Exception ex)
                {
                    ////if (isResetting) return;// 每次循环开始时检查
                    //await Task.Delay(500);
                    // 等待一段时间后重试，避免循环过快
                    await Task.Delay(500, cancellationToken); // 将令牌传递给 Delay
                    continue; // 继续下一次循环
                }
                // 异步等待，避免 CPU 资源浪费
                await Task.Delay(50, cancellationToken); // 将令牌传递给 Delay
            }
            bb = false;
        }
        #region//清空页面
        private void CleanView1()
        {
            Invoke(new Action(() =>
            {
                textBox_MainSN_M3.Text = "";
                textBox_Actuator_SN.Text = "";
                label_A1_Value.Text = "";
                label_A2_Value.Text = "";
                label_A3_Value.Text = "";
                label_T1_Value.Text = "";
                label_T2_Value.Text = "";
                label_T3_Value.Text = "";
                label_Test_FinalResults_M3.BackColor = Color.Silver;
                label_Test_FinalResults_M3.ForeColor = Color.Black;
                label_Test_FinalResults_M3.Text = "UTT";
                textBox_MainSN_M3.ReadOnly = true;
                textBox_Actuator_SN.ReadOnly = true;
            }));
        }
        private void CleanView2()
        {
            Invoke(new Action(() =>
            {

                textBox_MainSN_M4.Text = "";
                label_A4_Value.Text = "";
                label_A5_Value.Text = "";
                label_T4_Value.Text = "";
                label_T5_Value.Text = "";
                label_Test_FinalResults_M4.BackColor = Color.Silver;
                label_Test_FinalResults_M4.ForeColor = Color.Black;
                label_Test_FinalResults_M4.Text = "UTT";
                textBox_MainSN_M4.ReadOnly = true;

            }));
        }
        #endregion

        #region//日志信息
      
        #endregion
        #region//退出
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("确定是否退出", "温馨提升", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (result == DialogResult.OK)
            {
                e.Cancel = false;
                //plc.Write(PLCArea.Allow_To_PLCRun, false);
                // 使用一个帮助方法来安全地取消和释放，防止 ObjectDisposedException
                SafeCancelAndDispose(_plcResetCts);
                SafeCancelAndDispose(_plcResetrightCts);
                SafeCancelAndDispose(_leftCts);
                SafeCancelAndDispose(_rightCts);
                // 清空队列
                while (barcodeQueue.TryDequeue(out _)) { }
                while (barcodeSubQueue.TryDequeue(out _)) { }
                while (barcodeSubRIGHTQueue.TryDequeue(out _)) { }
                //try
                //{
                //    if (spLeftMain != null && spLeftMain.IsOpen)
                //    {
                //        spLeftMain.Close();
                //    }
                //    if (spLeftActuator != null && spLeftActuator.IsOpen)
                //    {
                //        spLeftActuator.Close();
                //    }
                //    if (spRightMain != null && spRightMain.IsOpen)
                //    {
                //        spRightMain.Close();
                //    }

                //}
                //catch (Exception)
                //{

                //    throw;
                //}
                //try
                //{
                //    if (spLeftMain != null)
                //    {
                //        if (spLeftMain.IsOpen)
                //            spLeftMain.Close();

                //        spLeftMain.Dispose();   // ✅ 必须加
                //    }

                //    if (spLeftActuator != null)
                //    {
                //        if (spLeftActuator.IsOpen)
                //            spLeftActuator.Close();

                //        spLeftActuator.Dispose();   // ✅ 必须加
                //    }

                //    if (spRightMain != null)
                //    {
                //        if (spRightMain.IsOpen)
                //            spRightMain.Close();

                //        spRightMain.Dispose();   // ✅ 必须加
                //    }
                //}
                //catch (Exception)
                //{
                //    throw;
                //}
            }
            else
            {
                e.Cancel = true;
            }
        }
        

        // 一个可复用的、安全的帮助方法来处理 CancellationTokenSource
        private void SafeCancelAndDispose(CancellationTokenSource cts)
        {
            if (cts != null)
            {
                try
                {
                    // 首先，尝试取消关联的任务
                    cts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                    // 如果对象已经被释放了，什么也不做
                    // 这个 catch 块的目的是防止应用程序崩溃
                }
                finally
                {
                    // 然后，也只在这里，释放对象
                    cts.Dispose();
                }
            }
        }
        #endregion
        #region//与plc通讯点位
        private Color lastColor = Color.Red; // 记录上次状态
        private bool isPlcConnected;
        private async void Mytime_Tick2(object sender, EventArgs e)
        {
            try
            {
                bool success = await Task.Run(() =>
                {
                    return plc.TryReadBool(PLCArea.Communication_PLC_IO, out isPlcConnected);
                });

                Color newColor = success && isPlcConnected ? Color.Green : Color.Red;

                // 仅在颜色变化时更新 UI
                if (lastColor != newColor)
                {
                    lastColor = newColor;
                    Invoke(new Action(() =>
                    {
                        PlcConnectTextbox.BackColor = newColor;
                        PlcConnectTextbox.Refresh(); // 强制刷新 UI
                    }));
                }

                // 连接异常时，保证 UI 显示红色并记录日志
                if (!success || !isPlcConnected)
                {
                    BeginInvoke(new Action(() =>
                    {
                        PlcConnectTextbox.BackColor = Color.Red; // 确保颜色为红色
                        PlcConnectTextbox.Refresh();
                    }));
                }
            }
            catch (Exception ex)
            {
                lastColor = Color.Red;
                isPlcConnected = false; // 确保变量被正确赋值

                BeginInvoke(new Action(() =>
                {
                    PlcConnectTextbox.BackColor = Color.Red; // 发生异常时颜色必须为红色
                    PlcConnectTextbox.Refresh(); // 强制刷新 UI
                }));
            }
        }


        #endregion
        #region//检查是否连上
        private void InitSqlChecker()
        {
            checkTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            checkTimer.Tick += async (s, e) =>
            {
                await Task.Run(() => CheckSqlStatus());
            };

            checkTimer.Start();
        }


        private void CheckSqlStatus()
        {
            string connStr = ConfigurationManager.ConnectionStrings["TSC-SFC"].ConnectionString + ";Connection Timeout=3";

            string version = GetSqlServerVersion(connStr);

            if (!string.IsNullOrEmpty(version))
            {

                Invoke(new Action(() =>
                {
                    textBox_Connect_Net.BackColor = Color.Green;

                }));


            }
            else
            {
                Invoke(new Action(() =>
                {
                    textBox_Connect_Net.BackColor = Color.Red;

                }));


            }
        }
        private string GetSqlServerVersion(string connStr)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT @@VERSION", conn))
                    {
                        return cmd.ExecuteScalar()?.ToString();
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        #endregion
        #region//信息录入
        private async void Sure_button_Click_1(object sender, EventArgs e)
        {
            int UserIDLength = (int)reader.GetValue("IDLength", typeof(int));
            int length = WorkNumber_textBox.Text.Length;
            if (UserIDLength != length)
            {
                _logger1.LogInfo("请输入正确的工号", false);
                return;

            }
            if (Class_comboBox.SelectedIndex==-1)
            {
                _logger1.LogInfo("请勾选班别", false);
                return;
            }
            if (comboBox1_foolproof_SN.SelectedIndex==-1)
            {
                _logger1.LogInfo("请勾选料号码", false);
                return;
            }
            try
            {
                // 尝试打开左工位的主体串口
                await spLeftMainOpen();

            }
            catch (Exception ex)
            {
                SafeCloseAllSerialPorts();
                //// 如果失败，立即报错并返回，不会尝试连接后面的串口
                //LogInfo1($"左工位主体串口连接失败: {ex.Message}");
                return; // 连接失败，立即退出，不进行后续操作
            }
            try
            {
                // 尝试打开左工位的执行器串口
                await spLeftSubOpen();
            }
            catch (Exception ex)
            {
                SafeCloseAllSerialPorts();
                //// 如果失败，立即报错并返回
                //LogInfo1($"左工位执行器串口连接失败: {ex.Message}");
                return;
            }
            try
            {
                // 尝试打开右工位的主体串口
                await spLRightOpen();
            }
            catch (Exception ex)
            {
                SafeCloseAllSerialPorts();
                //// 如果失败，立即报错并返回
                //LogInfo2($"右工位串口连接失败: {ex.Message}");
                return;
            }
            WorkNumber_textBox.ReadOnly = true;
            Sure_button.Visible = false;
            Class_comboBox.Enabled = false;
            comboBox1_foolproof_SN.Enabled = false;
            //plc.Write(PLCArea.Allow_To_PLCRun,true);
        }

        private void WorkNumber_textBox_DoubleClick(object sender, EventArgs e)
        {
            WorkNumber_textBox.ReadOnly = false;
            Sure_button.Visible = true;
            Class_comboBox.Enabled = true;
            comboBox1_foolproof_SN.Enabled = true;
            //plc.Write(PLCArea.Allow_To_PLCRun, false);
        }


        #endregion
        #region//统计时间
        private async Task Statisticaltime()
        {
            try
            {
                string classText = "";
                this.Invoke(new MethodInvoker(() =>
                {
                    classText = Class_comboBox.Text;
                }));
                string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                string nextDate = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
                string ageDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                int hour = DateTime.Now.Hour;
                string startTime, endTime;
                if (classText == "Day")
                {
                    label_Nowtime.Text = $"{currentDate} 8:00 - 20:00";
                    label_Nowtime.ForeColor = Color.Green;  // 早班用绿色
                    startTime = $"{currentDate} 08:00";
                    endTime = $"{currentDate} 20:00";

                }
                else if (hour >= 0 && hour < 8)
                {
                    label_Nowtime.Text = $"{ageDate} 20:00 - {currentDate} 08:00";
                    label_Nowtime.ForeColor = Color.Red;
                    startTime = $"{ageDate} 20:00";
                    endTime = $"{currentDate} 08:00";
                }
                else
                {
                    // 20:00 - 24:00 显示当天的夜班时间
                    label_Nowtime.Text = $"{currentDate} 20:00 - {nextDate} 08:00";
                    label_Nowtime.ForeColor = Color.Red;
                    startTime = $"{currentDate} 20:00";
                    endTime = $"{nextDate} 08:00";
                }

                SqlLast osyild = new SqlLast();
                var (totalCount, failCount) = await osyild.QueryYieldAsync(startTime, endTime);
                double yieldRate = totalCount > 0 ? ((double)(totalCount - failCount) / totalCount) * 100 : 0;
                SqlNow osyyildright = new SqlNow();
                var (totalCountRight, failCountRight) = await osyyildright.QueryYieldRIGHTAsync(startTime, endTime);
                double yieldRateRight = totalCountRight > 0 ? ((double)(totalCountRight - failCountRight) / totalCountRight) * 100 : 0;
                this.Invoke(new MethodInvoker(delegate
                {
                    NumberofinputsM3_Value_label.Text = totalCount.ToString();
                    Number_of_defects_Value_M3llabel.Text = failCount.ToString();
                    yield_Value_M3_label.Text = yieldRate.ToString("F2") + "%";
                    NumberofinputsM4_Value_label.Text = totalCountRight.ToString();
                    Number_of_defects_Value_M4llabel.Text = failCountRight.ToString();
                    yield_Value_M4_label.Text = yieldRateRight.ToString("F2") + "%";
                }));
            }
            catch (Exception e)
            {
                _logger1.LogInfo(e.Message, false);
            }
        }


        private async void Class_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if(Sure_button.)
            if (!isComboBoxReady||Class_comboBox.SelectedIndex<0) return;
            await Statisticaltime();
        }
        #endregion
        #region//复位按钮
        private async Task SafeResetLeftWorkstation()
        {
            // 1. 流程控制和数据清理 (在调用线程执行)
            if (isResetting) return;
            isResetting = true; // 锁定复位标志

            // 停止旧流程线程
            SafeCancelAndDispose(_leftCts);

            // 清理缓存数据 (非 UI 元素)
            this.leftMainBarcode = null;
            while (barcodeQueue.TryDequeue(out _)) { }
            while (barcodeSubQueue.TryDequeue(out _)) { }

            // 2. UI 清理和日志记录 (必须调度到 UI 线程)
            this.Invoke(new Action(() =>
            {
                // UI 清理操作
                textBox_MainSN_M3.Text = "";
                textBox_Actuator_SN.Text = "";
                label_A1_Value.Text = "";
                label_T1_Value.Text = "";
                label_A2_Value.Text = "";
                label_T2_Value.Text = "";
                label_A3_Value.Text = "";
                label_T3_Value.Text = "";

                _logger1.LogInfo("M3 流程状态已清理。", true);
            }));

            // 3. 重启流程
            _leftCts = new CancellationTokenSource(); // 创建新的 CTS
            _ = LeftWorkStation(_leftCts.Token); // 非阻塞启动新流程

            // 4. 最后重置标志
            isResetting = false;
            _logger1.LogInfo("M3 左工位复位完成，流程已重启。", true);
        }
        /// <summary>
        /// M4 右工位：异步执行安全复位、清理数据、停止/重启流程。
        /// </summary>
        private async Task SafeResetRightWorkstation()
        {
            // 1. 流程控制和数据清理 (在调用线程执行)
            if (isResettingRight) return;
            isResettingRight = true; // 锁定复位标志

            // 停止旧流程线程
            SafeCancelAndDispose(_rightCts);

            // 清理缓存数据 (非 UI 元素)
            while (barcodeSubRIGHTQueue.TryDequeue(out _)) { }

            // 2. UI 清理和日志记录 (必须调度到 UI 线程)
            this.Invoke(new Action(() =>
            {
                // UI 清理操作
                textBox_MainSN_M4.Text = "";
                label_A4_Value.Text = "";
                label_T4_Value.Text = "";
                label_A5_Value.Text = "";
                label_T5_Value.Text = "";

                _logger2.LogInfo("M4 流程状态已清理。", true);
            }));

            // 3. 重启流程
            _rightCts = new CancellationTokenSource(); // 创建新的 CTS
            _ = RightWorkStation(_rightCts.Token); // 非阻塞启动新流程

            // 4. 最后重置标志
            isResettingRight = false;
            _logger2.LogInfo("M4 右工位复位完成，流程已重启。", true);
        }
        #region//复位按钮

        // 将同步事件改为异步，并 await 异步复位方法
        private async void Button_Resert_M3_Click(object sender, EventArgs e)
        {
            // 移除原有的 isResetting = true; 和 ResetProcessState();
            // 统一交由 SafeResetLeftWorkstation 管理
            await SafeResetLeftWorkstation();
        }
        #region//复位读取

        private async Task CheckD22Loop(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                int d22Value = plc.ReadInt32(PLCArea.Left_Reset);

                if (d22Value == 1)
                {
                    // 核心优化：直接 await 异步复位。
                    // 整个复位逻辑在后台线程安全地进行，不会阻塞 UI 线程。
                    await SafeResetLeftWorkstation();

                    // 在后台线程写 PLC
                    plc.Write(PLCArea.Left_Reset, 0);
                }

                await Task.Delay(50, cancellationToken);
            }
        }
        // 将同步事件改为异步，并 await 异步复位方法
        private async void Button_Resert_M4_Click(object sender, EventArgs e)
        {
            // 移除原有的 isResettingRight = true; 和 ResetProcessStateright();
            // 统一交由 SafeResetRightWorkstation 管理
            await SafeResetRightWorkstation();
        }
        private async Task CheckD23Loop(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                int d23Value = plc.ReadInt32(PLCArea.right_Reset);

                if (d23Value == 1)
                {
                    // 核心优化：直接 await 异步复位。
                    await SafeResetRightWorkstation();

                    // 在后台线程写 PLC
                    plc.Write(PLCArea.right_Reset, 0);
                }

                await Task.Delay(50, cancellationToken);
            }
        }
        #endregion
        

        private async void Button1_Click(object sender, EventArgs e)
        {
            // 假设你要强制执行的条码是文本框中的值
            string mainSN = textBox_MainSN_M3.Text;

            // 传入 true 来强制执行
            await ValidateAndProcessNormalBarcode(mainSN, true);
        }
        // 【位置】：添加到 Form1 类内部，作为私有方法

        private void SafeCloseAndDisposeSerialPort(SerialPort sp)
        {
            if (sp == null) return;

            if (sp.IsOpen)
            {
                try { sp.Close(); }
                catch { }
            }

            try { sp.Dispose(); }
            catch { }
        }

        private void SafeCloseAllSerialPorts()
        {
            // 根据您的变量名：spLeftMain, spLeftActuator, spRightMain
            SafeCloseAndDisposeSerialPort(spLeftMain);
            SafeCloseAndDisposeSerialPort(spLeftActuator);
            SafeCloseAndDisposeSerialPort(spRightMain);
        }



        #endregion
    }
    #endregion




}
#endregion
