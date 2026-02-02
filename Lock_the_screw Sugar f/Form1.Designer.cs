namespace Lock_the_screw
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing && (components != null))
        //    {
        //        components.Dispose();
        //    }
        //    base.Dispose(disposing);
        //}
        // 【位置】：修改您 Form1 类中已存在的 protected override void Dispose(bool disposing) 方法

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                // 🚀 核心修复：确保程序退出时释放 COM 端口
                SafeCloseAllSerialPorts();

                // ... (您已添加的 CancellationTokenSource 和 Timer 清理代码) ...
                if (checkTimer != null)
                {
                    checkTimer.Stop();
                    checkTimer.Dispose();
                }
                SafeCancelAndDispose(_leftCts);
                SafeCancelAndDispose(_rightCts);
                SafeCancelAndDispose(_plcResetCts);
                SafeCancelAndDispose(_plcResetrightCts);

                // 保持原有的组件释放代码不变
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupBox_Operator_information = new System.Windows.Forms.GroupBox();
            this.Sure_button = new System.Windows.Forms.Button();
            this.comboBox1_foolproof_SN = new System.Windows.Forms.ComboBox();
            this.label_foolproof_SN = new System.Windows.Forms.Label();
            this.MachineName_result_label = new System.Windows.Forms.Label();
            this.LineTSC_result_label = new System.Windows.Forms.Label();
            this.MachineName_label = new System.Windows.Forms.Label();
            this.LineTSC_label = new System.Windows.Forms.Label();
            this.Class_comboBox = new System.Windows.Forms.ComboBox();
            this.Class_label = new System.Windows.Forms.Label();
            this.WorkNumber_textBox = new System.Windows.Forms.TextBox();
            this.WorkNumber_Label = new System.Windows.Forms.Label();
            this.groupBox1_M3 = new System.Windows.Forms.GroupBox();
            this.yield_Value_M3_label = new System.Windows.Forms.Label();
            this.Number_of_defects_Value_M3llabel = new System.Windows.Forms.Label();
            this.NumberofinputsM3_Value_label = new System.Windows.Forms.Label();
            this.yield_M3_label = new System.Windows.Forms.Label();
            this.Number_of_defects_M3llabel = new System.Windows.Forms.Label();
            this.NumberofinputsM3_label = new System.Windows.Forms.Label();
            this.label_T3_Value = new System.Windows.Forms.Label();
            this.label_T2_Value = new System.Windows.Forms.Label();
            this.label_T1_Value = new System.Windows.Forms.Label();
            this.label_T3_Three = new System.Windows.Forms.Label();
            this.label_T2 = new System.Windows.Forms.Label();
            this.label_T1 = new System.Windows.Forms.Label();
            this.label_A3_Value = new System.Windows.Forms.Label();
            this.label_A2_Value = new System.Windows.Forms.Label();
            this.label_A1_Value = new System.Windows.Forms.Label();
            this.label_A3 = new System.Windows.Forms.Label();
            this.label_A2 = new System.Windows.Forms.Label();
            this.label_A1 = new System.Windows.Forms.Label();
            this.button_Resert_M3 = new System.Windows.Forms.Button();
            this.textBox_Actuator_SN = new System.Windows.Forms.TextBox();
            this.textBox_MainSN_M3 = new System.Windows.Forms.TextBox();
            this.label_Actuator_SN = new System.Windows.Forms.Label();
            this.label_MainSN_M3 = new System.Windows.Forms.Label();
            this.groupBox1_M4 = new System.Windows.Forms.GroupBox();
            this.yield_Value_M4_label = new System.Windows.Forms.Label();
            this.label_T5_Value = new System.Windows.Forms.Label();
            this.Number_of_defects_Value_M4llabel = new System.Windows.Forms.Label();
            this.label_T4_Value = new System.Windows.Forms.Label();
            this.NumberofinputsM4_Value_label = new System.Windows.Forms.Label();
            this.label_T5 = new System.Windows.Forms.Label();
            this.yield_M4_label = new System.Windows.Forms.Label();
            this.label_T4 = new System.Windows.Forms.Label();
            this.Number_of_defects_M4llabel = new System.Windows.Forms.Label();
            this.label_A5_Value = new System.Windows.Forms.Label();
            this.NumberofinputsM4_label = new System.Windows.Forms.Label();
            this.label_A4_Value = new System.Windows.Forms.Label();
            this.label_A5 = new System.Windows.Forms.Label();
            this.label_A4 = new System.Windows.Forms.Label();
            this.button_Resert_M4 = new System.Windows.Forms.Button();
            this.textBox_MainSN_M4 = new System.Windows.Forms.TextBox();
            this.label_MainSN_M4 = new System.Windows.Forms.Label();
            this.groupBox_Test_Results_M3 = new System.Windows.Forms.GroupBox();
            this.label_Test_FinalResults_M3 = new System.Windows.Forms.Label();
            this.groupBox_Test_Results_M4 = new System.Windows.Forms.GroupBox();
            this.label_Test_FinalResults_M4 = new System.Windows.Forms.Label();
            this.groupBox_Process_Instructions = new System.Windows.Forms.GroupBox();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.label_PlcConnect = new System.Windows.Forms.Label();
            this.PlcConnectTextbox = new System.Windows.Forms.TextBox();
            this.textBox_Connect_Net = new System.Windows.Forms.TextBox();
            this.label_Connect_Net = new System.Windows.Forms.Label();
            this.label_TIME = new System.Windows.Forms.Label();
            this.label_Nowtime = new System.Windows.Forms.Label();
            this.groupBox_Operator_information.SuspendLayout();
            this.groupBox1_M3.SuspendLayout();
            this.groupBox1_M4.SuspendLayout();
            this.groupBox_Test_Results_M3.SuspendLayout();
            this.groupBox_Test_Results_M4.SuspendLayout();
            this.groupBox_Process_Instructions.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox_Operator_information
            // 
            this.groupBox_Operator_information.Controls.Add(this.Sure_button);
            this.groupBox_Operator_information.Controls.Add(this.comboBox1_foolproof_SN);
            this.groupBox_Operator_information.Controls.Add(this.label_foolproof_SN);
            this.groupBox_Operator_information.Controls.Add(this.MachineName_result_label);
            this.groupBox_Operator_information.Controls.Add(this.LineTSC_result_label);
            this.groupBox_Operator_information.Controls.Add(this.MachineName_label);
            this.groupBox_Operator_information.Controls.Add(this.LineTSC_label);
            this.groupBox_Operator_information.Controls.Add(this.Class_comboBox);
            this.groupBox_Operator_information.Controls.Add(this.Class_label);
            this.groupBox_Operator_information.Controls.Add(this.WorkNumber_textBox);
            this.groupBox_Operator_information.Controls.Add(this.WorkNumber_Label);
            this.groupBox_Operator_information.Location = new System.Drawing.Point(12, 2);
            this.groupBox_Operator_information.Name = "groupBox_Operator_information";
            this.groupBox_Operator_information.Size = new System.Drawing.Size(731, 49);
            this.groupBox_Operator_information.TabIndex = 0;
            this.groupBox_Operator_information.TabStop = false;
            this.groupBox_Operator_information.Text = "操作员及生产录入信息";
            // 
            // Sure_button
            // 
            this.Sure_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.Sure_button.Cursor = System.Windows.Forms.Cursors.Default;
            this.Sure_button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Sure_button.Location = new System.Drawing.Point(622, 15);
            this.Sure_button.Name = "Sure_button";
            this.Sure_button.Size = new System.Drawing.Size(49, 27);
            this.Sure_button.TabIndex = 15;
            this.Sure_button.Text = "确定";
            this.Sure_button.UseVisualStyleBackColor = false;
            this.Sure_button.Click += new System.EventHandler(this.Sure_button_Click_1);
            // 
            // comboBox1_foolproof_SN
            // 
            this.comboBox1_foolproof_SN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1_foolproof_SN.FormattingEnabled = true;
            this.comboBox1_foolproof_SN.Items.AddRange(new object[] {
            "GB",
            "NA",
            "EU"});
            this.comboBox1_foolproof_SN.Location = new System.Drawing.Point(536, 22);
            this.comboBox1_foolproof_SN.Name = "comboBox1_foolproof_SN";
            this.comboBox1_foolproof_SN.Size = new System.Drawing.Size(64, 20);
            this.comboBox1_foolproof_SN.TabIndex = 15;
            // 
            // label_foolproof_SN
            // 
            this.label_foolproof_SN.AutoSize = true;
            this.label_foolproof_SN.Location = new System.Drawing.Point(492, 25);
            this.label_foolproof_SN.Name = "label_foolproof_SN";
            this.label_foolproof_SN.Size = new System.Drawing.Size(47, 12);
            this.label_foolproof_SN.TabIndex = 14;
            this.label_foolproof_SN.Text = "料号码:";
            // 
            // MachineName_result_label
            // 
            this.MachineName_result_label.AutoSize = true;
            this.MachineName_result_label.Location = new System.Drawing.Point(422, 25);
            this.MachineName_result_label.Name = "MachineName_result_label";
            this.MachineName_result_label.Size = new System.Drawing.Size(11, 12);
            this.MachineName_result_label.TabIndex = 13;
            this.MachineName_result_label.Text = "0";
            // 
            // LineTSC_result_label
            // 
            this.LineTSC_result_label.AutoSize = true;
            this.LineTSC_result_label.Location = new System.Drawing.Point(341, 25);
            this.LineTSC_result_label.Name = "LineTSC_result_label";
            this.LineTSC_result_label.Size = new System.Drawing.Size(11, 12);
            this.LineTSC_result_label.TabIndex = 11;
            this.LineTSC_result_label.Text = "0";
            // 
            // MachineName_label
            // 
            this.MachineName_label.AutoSize = true;
            this.MachineName_label.Location = new System.Drawing.Point(380, 25);
            this.MachineName_label.Name = "MachineName_label";
            this.MachineName_label.Size = new System.Drawing.Size(53, 12);
            this.MachineName_label.TabIndex = 12;
            this.MachineName_label.Text = "设备名：";
            // 
            // LineTSC_label
            // 
            this.LineTSC_label.AutoSize = true;
            this.LineTSC_label.Location = new System.Drawing.Point(311, 25);
            this.LineTSC_label.Name = "LineTSC_label";
            this.LineTSC_label.Size = new System.Drawing.Size(41, 12);
            this.LineTSC_label.TabIndex = 6;
            this.LineTSC_label.Text = "线别：";
            // 
            // Class_comboBox
            // 
            this.Class_comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Class_comboBox.FormattingEnabled = true;
            this.Class_comboBox.Items.AddRange(new object[] {
            "Day",
            "Night"});
            this.Class_comboBox.Location = new System.Drawing.Point(211, 22);
            this.Class_comboBox.Name = "Class_comboBox";
            this.Class_comboBox.Size = new System.Drawing.Size(95, 20);
            this.Class_comboBox.TabIndex = 5;
            this.Class_comboBox.SelectedIndexChanged += new System.EventHandler(this.Class_comboBox_SelectedIndexChanged);
            // 
            // Class_label
            // 
            this.Class_label.AutoSize = true;
            this.Class_label.Location = new System.Drawing.Point(177, 25);
            this.Class_label.Name = "Class_label";
            this.Class_label.Size = new System.Drawing.Size(41, 12);
            this.Class_label.TabIndex = 4;
            this.Class_label.Text = "班别：";
            // 
            // WorkNumber_textBox
            // 
            this.WorkNumber_textBox.Location = new System.Drawing.Point(52, 22);
            this.WorkNumber_textBox.Name = "WorkNumber_textBox";
            this.WorkNumber_textBox.Size = new System.Drawing.Size(124, 21);
            this.WorkNumber_textBox.TabIndex = 2;
            this.WorkNumber_textBox.DoubleClick += new System.EventHandler(this.WorkNumber_textBox_DoubleClick);
            // 
            // WorkNumber_Label
            // 
            this.WorkNumber_Label.AutoSize = true;
            this.WorkNumber_Label.Location = new System.Drawing.Point(18, 25);
            this.WorkNumber_Label.Name = "WorkNumber_Label";
            this.WorkNumber_Label.Size = new System.Drawing.Size(41, 12);
            this.WorkNumber_Label.TabIndex = 1;
            this.WorkNumber_Label.Text = "工号：";
            // 
            // groupBox1_M3
            // 
            this.groupBox1_M3.Controls.Add(this.yield_Value_M3_label);
            this.groupBox1_M3.Controls.Add(this.Number_of_defects_Value_M3llabel);
            this.groupBox1_M3.Controls.Add(this.NumberofinputsM3_Value_label);
            this.groupBox1_M3.Controls.Add(this.yield_M3_label);
            this.groupBox1_M3.Controls.Add(this.Number_of_defects_M3llabel);
            this.groupBox1_M3.Controls.Add(this.NumberofinputsM3_label);
            this.groupBox1_M3.Controls.Add(this.label_T3_Value);
            this.groupBox1_M3.Controls.Add(this.label_T2_Value);
            this.groupBox1_M3.Controls.Add(this.label_T1_Value);
            this.groupBox1_M3.Controls.Add(this.label_T3_Three);
            this.groupBox1_M3.Controls.Add(this.label_T2);
            this.groupBox1_M3.Controls.Add(this.label_T1);
            this.groupBox1_M3.Controls.Add(this.label_A3_Value);
            this.groupBox1_M3.Controls.Add(this.label_A2_Value);
            this.groupBox1_M3.Controls.Add(this.label_A1_Value);
            this.groupBox1_M3.Controls.Add(this.label_A3);
            this.groupBox1_M3.Controls.Add(this.label_A2);
            this.groupBox1_M3.Controls.Add(this.label_A1);
            this.groupBox1_M3.Controls.Add(this.button_Resert_M3);
            this.groupBox1_M3.Controls.Add(this.textBox_Actuator_SN);
            this.groupBox1_M3.Controls.Add(this.textBox_MainSN_M3);
            this.groupBox1_M3.Controls.Add(this.label_Actuator_SN);
            this.groupBox1_M3.Controls.Add(this.label_MainSN_M3);
            this.groupBox1_M3.Location = new System.Drawing.Point(12, 57);
            this.groupBox1_M3.Name = "groupBox1_M3";
            this.groupBox1_M3.Size = new System.Drawing.Size(354, 160);
            this.groupBox1_M3.TabIndex = 1;
            this.groupBox1_M3.TabStop = false;
            this.groupBox1_M3.Text = "M3:";
            // 
            // yield_Value_M3_label
            // 
            this.yield_Value_M3_label.AutoSize = true;
            this.yield_Value_M3_label.Location = new System.Drawing.Point(294, 137);
            this.yield_Value_M3_label.Name = "yield_Value_M3_label";
            this.yield_Value_M3_label.Size = new System.Drawing.Size(11, 12);
            this.yield_Value_M3_label.TabIndex = 35;
            this.yield_Value_M3_label.Text = "0";
            // 
            // Number_of_defects_Value_M3llabel
            // 
            this.Number_of_defects_Value_M3llabel.AutoSize = true;
            this.Number_of_defects_Value_M3llabel.Location = new System.Drawing.Point(295, 114);
            this.Number_of_defects_Value_M3llabel.Name = "Number_of_defects_Value_M3llabel";
            this.Number_of_defects_Value_M3llabel.Size = new System.Drawing.Size(11, 12);
            this.Number_of_defects_Value_M3llabel.TabIndex = 34;
            this.Number_of_defects_Value_M3llabel.Text = "0";
            // 
            // NumberofinputsM3_Value_label
            // 
            this.NumberofinputsM3_Value_label.AutoSize = true;
            this.NumberofinputsM3_Value_label.Location = new System.Drawing.Point(294, 92);
            this.NumberofinputsM3_Value_label.Name = "NumberofinputsM3_Value_label";
            this.NumberofinputsM3_Value_label.Size = new System.Drawing.Size(11, 12);
            this.NumberofinputsM3_Value_label.TabIndex = 33;
            this.NumberofinputsM3_Value_label.Text = "0";
            // 
            // yield_M3_label
            // 
            this.yield_M3_label.AutoSize = true;
            this.yield_M3_label.Location = new System.Drawing.Point(235, 137);
            this.yield_M3_label.Name = "yield_M3_label";
            this.yield_M3_label.Size = new System.Drawing.Size(41, 12);
            this.yield_M3_label.TabIndex = 32;
            this.yield_M3_label.Text = "良率：";
            // 
            // Number_of_defects_M3llabel
            // 
            this.Number_of_defects_M3llabel.AutoSize = true;
            this.Number_of_defects_M3llabel.Location = new System.Drawing.Point(235, 114);
            this.Number_of_defects_M3llabel.Name = "Number_of_defects_M3llabel";
            this.Number_of_defects_M3llabel.Size = new System.Drawing.Size(53, 12);
            this.Number_of_defects_M3llabel.TabIndex = 31;
            this.Number_of_defects_M3llabel.Text = "不良数：";
            // 
            // NumberofinputsM3_label
            // 
            this.NumberofinputsM3_label.AutoSize = true;
            this.NumberofinputsM3_label.Location = new System.Drawing.Point(235, 92);
            this.NumberofinputsM3_label.Name = "NumberofinputsM3_label";
            this.NumberofinputsM3_label.Size = new System.Drawing.Size(53, 12);
            this.NumberofinputsM3_label.TabIndex = 30;
            this.NumberofinputsM3_label.Text = "投入数：";
            // 
            // label_T3_Value
            // 
            this.label_T3_Value.AutoSize = true;
            this.label_T3_Value.Location = new System.Drawing.Point(157, 137);
            this.label_T3_Value.Name = "label_T3_Value";
            this.label_T3_Value.Size = new System.Drawing.Size(11, 12);
            this.label_T3_Value.TabIndex = 29;
            this.label_T3_Value.Text = "0";
            // 
            // label_T2_Value
            // 
            this.label_T2_Value.AutoSize = true;
            this.label_T2_Value.Location = new System.Drawing.Point(157, 114);
            this.label_T2_Value.Name = "label_T2_Value";
            this.label_T2_Value.Size = new System.Drawing.Size(11, 12);
            this.label_T2_Value.TabIndex = 28;
            this.label_T2_Value.Text = "0";
            // 
            // label_T1_Value
            // 
            this.label_T1_Value.AutoSize = true;
            this.label_T1_Value.Location = new System.Drawing.Point(157, 92);
            this.label_T1_Value.Name = "label_T1_Value";
            this.label_T1_Value.Size = new System.Drawing.Size(11, 12);
            this.label_T1_Value.TabIndex = 27;
            this.label_T1_Value.Text = "0";
            // 
            // label_T3_Three
            // 
            this.label_T3_Three.AutoSize = true;
            this.label_T3_Three.Location = new System.Drawing.Point(119, 137);
            this.label_T3_Three.Name = "label_T3_Three";
            this.label_T3_Three.Size = new System.Drawing.Size(47, 12);
            this.label_T3_Three.TabIndex = 26;
            this.label_T3_Three.Text = "扭力3：";
            // 
            // label_T2
            // 
            this.label_T2.AutoSize = true;
            this.label_T2.Location = new System.Drawing.Point(119, 114);
            this.label_T2.Name = "label_T2";
            this.label_T2.Size = new System.Drawing.Size(47, 12);
            this.label_T2.TabIndex = 25;
            this.label_T2.Text = "扭力2：";
            // 
            // label_T1
            // 
            this.label_T1.AutoSize = true;
            this.label_T1.Location = new System.Drawing.Point(119, 92);
            this.label_T1.Name = "label_T1";
            this.label_T1.Size = new System.Drawing.Size(47, 12);
            this.label_T1.TabIndex = 24;
            this.label_T1.Text = "扭力1：";
            // 
            // label_A3_Value
            // 
            this.label_A3_Value.AutoSize = true;
            this.label_A3_Value.Location = new System.Drawing.Point(44, 137);
            this.label_A3_Value.Name = "label_A3_Value";
            this.label_A3_Value.Size = new System.Drawing.Size(11, 12);
            this.label_A3_Value.TabIndex = 23;
            this.label_A3_Value.Text = "0";
            // 
            // label_A2_Value
            // 
            this.label_A2_Value.AutoSize = true;
            this.label_A2_Value.Location = new System.Drawing.Point(44, 114);
            this.label_A2_Value.Name = "label_A2_Value";
            this.label_A2_Value.Size = new System.Drawing.Size(11, 12);
            this.label_A2_Value.TabIndex = 22;
            this.label_A2_Value.Text = "0";
            // 
            // label_A1_Value
            // 
            this.label_A1_Value.AutoSize = true;
            this.label_A1_Value.Location = new System.Drawing.Point(43, 92);
            this.label_A1_Value.Name = "label_A1_Value";
            this.label_A1_Value.Size = new System.Drawing.Size(11, 12);
            this.label_A1_Value.TabIndex = 16;
            this.label_A1_Value.Text = "0";
            // 
            // label_A3
            // 
            this.label_A3.AutoSize = true;
            this.label_A3.Location = new System.Drawing.Point(5, 137);
            this.label_A3.Name = "label_A3";
            this.label_A3.Size = new System.Drawing.Size(47, 12);
            this.label_A3.TabIndex = 21;
            this.label_A3.Text = "角度3：";
            // 
            // label_A2
            // 
            this.label_A2.AutoSize = true;
            this.label_A2.Location = new System.Drawing.Point(5, 114);
            this.label_A2.Name = "label_A2";
            this.label_A2.Size = new System.Drawing.Size(47, 12);
            this.label_A2.TabIndex = 20;
            this.label_A2.Text = "角度2：";
            // 
            // label_A1
            // 
            this.label_A1.AutoSize = true;
            this.label_A1.Location = new System.Drawing.Point(5, 92);
            this.label_A1.Name = "label_A1";
            this.label_A1.Size = new System.Drawing.Size(47, 12);
            this.label_A1.TabIndex = 19;
            this.label_A1.Text = "角度1：";
            // 
            // button_Resert_M3
            // 
            this.button_Resert_M3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button_Resert_M3.Location = new System.Drawing.Point(137, 65);
            this.button_Resert_M3.Name = "button_Resert_M3";
            this.button_Resert_M3.Size = new System.Drawing.Size(68, 20);
            this.button_Resert_M3.TabIndex = 18;
            this.button_Resert_M3.Text = "M3复位";
            this.button_Resert_M3.UseVisualStyleBackColor = false;
            this.button_Resert_M3.Click += new System.EventHandler(this.Button_Resert_M3_Click);
            // 
            // textBox_Actuator_SN
            // 
            this.textBox_Actuator_SN.Location = new System.Drawing.Point(63, 38);
            this.textBox_Actuator_SN.Name = "textBox_Actuator_SN";
            this.textBox_Actuator_SN.Size = new System.Drawing.Size(285, 21);
            this.textBox_Actuator_SN.TabIndex = 17;
            // 
            // textBox_MainSN_M3
            // 
            this.textBox_MainSN_M3.Location = new System.Drawing.Point(63, 11);
            this.textBox_MainSN_M3.Name = "textBox_MainSN_M3";
            this.textBox_MainSN_M3.Size = new System.Drawing.Size(285, 21);
            this.textBox_MainSN_M3.TabIndex = 16;
            // 
            // label_Actuator_SN
            // 
            this.label_Actuator_SN.AutoSize = true;
            this.label_Actuator_SN.Location = new System.Drawing.Point(0, 41);
            this.label_Actuator_SN.Name = "label_Actuator_SN";
            this.label_Actuator_SN.Size = new System.Drawing.Size(59, 12);
            this.label_Actuator_SN.TabIndex = 1;
            this.label_Actuator_SN.Text = "执行器SN:";
            // 
            // label_MainSN_M3
            // 
            this.label_MainSN_M3.AutoSize = true;
            this.label_MainSN_M3.Location = new System.Drawing.Point(12, 14);
            this.label_MainSN_M3.Name = "label_MainSN_M3";
            this.label_MainSN_M3.Size = new System.Drawing.Size(47, 12);
            this.label_MainSN_M3.TabIndex = 0;
            this.label_MainSN_M3.Text = "主体SN:";
            // 
            // groupBox1_M4
            // 
            this.groupBox1_M4.Controls.Add(this.yield_Value_M4_label);
            this.groupBox1_M4.Controls.Add(this.label_T5_Value);
            this.groupBox1_M4.Controls.Add(this.Number_of_defects_Value_M4llabel);
            this.groupBox1_M4.Controls.Add(this.label_T4_Value);
            this.groupBox1_M4.Controls.Add(this.NumberofinputsM4_Value_label);
            this.groupBox1_M4.Controls.Add(this.label_T5);
            this.groupBox1_M4.Controls.Add(this.yield_M4_label);
            this.groupBox1_M4.Controls.Add(this.label_T4);
            this.groupBox1_M4.Controls.Add(this.Number_of_defects_M4llabel);
            this.groupBox1_M4.Controls.Add(this.label_A5_Value);
            this.groupBox1_M4.Controls.Add(this.NumberofinputsM4_label);
            this.groupBox1_M4.Controls.Add(this.label_A4_Value);
            this.groupBox1_M4.Controls.Add(this.label_A5);
            this.groupBox1_M4.Controls.Add(this.label_A4);
            this.groupBox1_M4.Controls.Add(this.button_Resert_M4);
            this.groupBox1_M4.Controls.Add(this.textBox_MainSN_M4);
            this.groupBox1_M4.Controls.Add(this.label_MainSN_M4);
            this.groupBox1_M4.Location = new System.Drawing.Point(387, 57);
            this.groupBox1_M4.Name = "groupBox1_M4";
            this.groupBox1_M4.Size = new System.Drawing.Size(356, 160);
            this.groupBox1_M4.TabIndex = 2;
            this.groupBox1_M4.TabStop = false;
            this.groupBox1_M4.Text = "M4:";
            // 
            // yield_Value_M4_label
            // 
            this.yield_Value_M4_label.AutoSize = true;
            this.yield_Value_M4_label.Location = new System.Drawing.Point(311, 137);
            this.yield_Value_M4_label.Name = "yield_Value_M4_label";
            this.yield_Value_M4_label.Size = new System.Drawing.Size(11, 12);
            this.yield_Value_M4_label.TabIndex = 41;
            this.yield_Value_M4_label.Text = "0";
            // 
            // label_T5_Value
            // 
            this.label_T5_Value.AutoSize = true;
            this.label_T5_Value.Location = new System.Drawing.Point(188, 125);
            this.label_T5_Value.Name = "label_T5_Value";
            this.label_T5_Value.Size = new System.Drawing.Size(11, 12);
            this.label_T5_Value.TabIndex = 34;
            this.label_T5_Value.Text = "0";
            // 
            // Number_of_defects_Value_M4llabel
            // 
            this.Number_of_defects_Value_M4llabel.AutoSize = true;
            this.Number_of_defects_Value_M4llabel.Location = new System.Drawing.Point(312, 114);
            this.Number_of_defects_Value_M4llabel.Name = "Number_of_defects_Value_M4llabel";
            this.Number_of_defects_Value_M4llabel.Size = new System.Drawing.Size(11, 12);
            this.Number_of_defects_Value_M4llabel.TabIndex = 40;
            this.Number_of_defects_Value_M4llabel.Text = "0";
            // 
            // label_T4_Value
            // 
            this.label_T4_Value.AutoSize = true;
            this.label_T4_Value.Location = new System.Drawing.Point(188, 92);
            this.label_T4_Value.Name = "label_T4_Value";
            this.label_T4_Value.Size = new System.Drawing.Size(11, 12);
            this.label_T4_Value.TabIndex = 30;
            this.label_T4_Value.Text = "0";
            // 
            // NumberofinputsM4_Value_label
            // 
            this.NumberofinputsM4_Value_label.AutoSize = true;
            this.NumberofinputsM4_Value_label.Location = new System.Drawing.Point(311, 92);
            this.NumberofinputsM4_Value_label.Name = "NumberofinputsM4_Value_label";
            this.NumberofinputsM4_Value_label.Size = new System.Drawing.Size(11, 12);
            this.NumberofinputsM4_Value_label.TabIndex = 39;
            this.NumberofinputsM4_Value_label.Text = "0";
            // 
            // label_T5
            // 
            this.label_T5.AutoSize = true;
            this.label_T5.Location = new System.Drawing.Point(148, 125);
            this.label_T5.Name = "label_T5";
            this.label_T5.Size = new System.Drawing.Size(47, 12);
            this.label_T5.TabIndex = 33;
            this.label_T5.Text = "扭力5：";
            // 
            // yield_M4_label
            // 
            this.yield_M4_label.AutoSize = true;
            this.yield_M4_label.Location = new System.Drawing.Point(253, 137);
            this.yield_M4_label.Name = "yield_M4_label";
            this.yield_M4_label.Size = new System.Drawing.Size(41, 12);
            this.yield_M4_label.TabIndex = 38;
            this.yield_M4_label.Text = "良率：";
            // 
            // label_T4
            // 
            this.label_T4.AutoSize = true;
            this.label_T4.Location = new System.Drawing.Point(148, 92);
            this.label_T4.Name = "label_T4";
            this.label_T4.Size = new System.Drawing.Size(47, 12);
            this.label_T4.TabIndex = 30;
            this.label_T4.Text = "扭力4：";
            // 
            // Number_of_defects_M4llabel
            // 
            this.Number_of_defects_M4llabel.AutoSize = true;
            this.Number_of_defects_M4llabel.Location = new System.Drawing.Point(252, 114);
            this.Number_of_defects_M4llabel.Name = "Number_of_defects_M4llabel";
            this.Number_of_defects_M4llabel.Size = new System.Drawing.Size(53, 12);
            this.Number_of_defects_M4llabel.TabIndex = 37;
            this.Number_of_defects_M4llabel.Text = "不良数：";
            // 
            // label_A5_Value
            // 
            this.label_A5_Value.AutoSize = true;
            this.label_A5_Value.Location = new System.Drawing.Point(53, 125);
            this.label_A5_Value.Name = "label_A5_Value";
            this.label_A5_Value.Size = new System.Drawing.Size(11, 12);
            this.label_A5_Value.TabIndex = 32;
            this.label_A5_Value.Text = "0";
            // 
            // NumberofinputsM4_label
            // 
            this.NumberofinputsM4_label.AutoSize = true;
            this.NumberofinputsM4_label.Location = new System.Drawing.Point(252, 92);
            this.NumberofinputsM4_label.Name = "NumberofinputsM4_label";
            this.NumberofinputsM4_label.Size = new System.Drawing.Size(53, 12);
            this.NumberofinputsM4_label.TabIndex = 36;
            this.NumberofinputsM4_label.Text = "投入数：";
            // 
            // label_A4_Value
            // 
            this.label_A4_Value.AutoSize = true;
            this.label_A4_Value.Location = new System.Drawing.Point(54, 92);
            this.label_A4_Value.Name = "label_A4_Value";
            this.label_A4_Value.Size = new System.Drawing.Size(11, 12);
            this.label_A4_Value.TabIndex = 30;
            this.label_A4_Value.Text = "0";
            // 
            // label_A5
            // 
            this.label_A5.AutoSize = true;
            this.label_A5.Location = new System.Drawing.Point(16, 125);
            this.label_A5.Name = "label_A5";
            this.label_A5.Size = new System.Drawing.Size(47, 12);
            this.label_A5.TabIndex = 31;
            this.label_A5.Text = "角度5：";
            // 
            // label_A4
            // 
            this.label_A4.AutoSize = true;
            this.label_A4.Location = new System.Drawing.Point(16, 92);
            this.label_A4.Name = "label_A4";
            this.label_A4.Size = new System.Drawing.Size(47, 12);
            this.label_A4.TabIndex = 30;
            this.label_A4.Text = "角度4：";
            // 
            // button_Resert_M4
            // 
            this.button_Resert_M4.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button_Resert_M4.Location = new System.Drawing.Point(136, 41);
            this.button_Resert_M4.Name = "button_Resert_M4";
            this.button_Resert_M4.Size = new System.Drawing.Size(68, 20);
            this.button_Resert_M4.TabIndex = 30;
            this.button_Resert_M4.Text = "M4复位";
            this.button_Resert_M4.UseVisualStyleBackColor = false;
            this.button_Resert_M4.Click += new System.EventHandler(this.Button_Resert_M4_Click);
            // 
            // textBox_MainSN_M4
            // 
            this.textBox_MainSN_M4.Location = new System.Drawing.Point(65, 11);
            this.textBox_MainSN_M4.Name = "textBox_MainSN_M4";
            this.textBox_MainSN_M4.Size = new System.Drawing.Size(285, 21);
            this.textBox_MainSN_M4.TabIndex = 30;
            // 
            // label_MainSN_M4
            // 
            this.label_MainSN_M4.AutoSize = true;
            this.label_MainSN_M4.Location = new System.Drawing.Point(18, 14);
            this.label_MainSN_M4.Name = "label_MainSN_M4";
            this.label_MainSN_M4.Size = new System.Drawing.Size(47, 12);
            this.label_MainSN_M4.TabIndex = 30;
            this.label_MainSN_M4.Text = "主体SN:";
            // 
            // groupBox_Test_Results_M3
            // 
            this.groupBox_Test_Results_M3.Controls.Add(this.label_Test_FinalResults_M3);
            this.groupBox_Test_Results_M3.Location = new System.Drawing.Point(12, 223);
            this.groupBox_Test_Results_M3.Name = "groupBox_Test_Results_M3";
            this.groupBox_Test_Results_M3.Size = new System.Drawing.Size(354, 67);
            this.groupBox_Test_Results_M3.TabIndex = 3;
            this.groupBox_Test_Results_M3.TabStop = false;
            this.groupBox_Test_Results_M3.Text = "M3测试结果";
            // 
            // label_Test_FinalResults_M3
            // 
            this.label_Test_FinalResults_M3.BackColor = System.Drawing.Color.LightGray;
            this.label_Test_FinalResults_M3.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_Test_FinalResults_M3.Location = new System.Drawing.Point(6, 17);
            this.label_Test_FinalResults_M3.Name = "label_Test_FinalResults_M3";
            this.label_Test_FinalResults_M3.Size = new System.Drawing.Size(342, 44);
            this.label_Test_FinalResults_M3.TabIndex = 11;
            this.label_Test_FinalResults_M3.Text = "UTT";
            this.label_Test_FinalResults_M3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox_Test_Results_M4
            // 
            this.groupBox_Test_Results_M4.Controls.Add(this.label_Test_FinalResults_M4);
            this.groupBox_Test_Results_M4.Location = new System.Drawing.Point(387, 223);
            this.groupBox_Test_Results_M4.Name = "groupBox_Test_Results_M4";
            this.groupBox_Test_Results_M4.Size = new System.Drawing.Size(354, 67);
            this.groupBox_Test_Results_M4.TabIndex = 4;
            this.groupBox_Test_Results_M4.TabStop = false;
            this.groupBox_Test_Results_M4.Text = "M4测试结果";
            // 
            // label_Test_FinalResults_M4
            // 
            this.label_Test_FinalResults_M4.BackColor = System.Drawing.Color.LightGray;
            this.label_Test_FinalResults_M4.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_Test_FinalResults_M4.Location = new System.Drawing.Point(6, 17);
            this.label_Test_FinalResults_M4.Name = "label_Test_FinalResults_M4";
            this.label_Test_FinalResults_M4.Size = new System.Drawing.Size(342, 44);
            this.label_Test_FinalResults_M4.TabIndex = 12;
            this.label_Test_FinalResults_M4.Text = "UTT";
            this.label_Test_FinalResults_M4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox_Process_Instructions
            // 
            this.groupBox_Process_Instructions.Controls.Add(this.listBox2);
            this.groupBox_Process_Instructions.Controls.Add(this.listBox1);
            this.groupBox_Process_Instructions.Location = new System.Drawing.Point(12, 287);
            this.groupBox_Process_Instructions.Name = "groupBox_Process_Instructions";
            this.groupBox_Process_Instructions.Size = new System.Drawing.Size(734, 182);
            this.groupBox_Process_Instructions.TabIndex = 12;
            this.groupBox_Process_Instructions.TabStop = false;
            this.groupBox_Process_Instructions.Text = "流程指示";
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.ItemHeight = 12;
            this.listBox2.Location = new System.Drawing.Point(379, 19);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(344, 160);
            this.listBox2.TabIndex = 1;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 12;
            this.listBox1.Location = new System.Drawing.Point(8, 20);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(344, 160);
            this.listBox1.TabIndex = 0;
            // 
            // label_PlcConnect
            // 
            this.label_PlcConnect.AutoSize = true;
            this.label_PlcConnect.Location = new System.Drawing.Point(18, 475);
            this.label_PlcConnect.Name = "label_PlcConnect";
            this.label_PlcConnect.Size = new System.Drawing.Size(53, 12);
            this.label_PlcConnect.TabIndex = 13;
            this.label_PlcConnect.Text = "PLC网络:";
            // 
            // PlcConnectTextbox
            // 
            this.PlcConnectTextbox.Location = new System.Drawing.Point(75, 472);
            this.PlcConnectTextbox.Name = "PlcConnectTextbox";
            this.PlcConnectTextbox.Size = new System.Drawing.Size(32, 21);
            this.PlcConnectTextbox.TabIndex = 14;
            // 
            // textBox_Connect_Net
            // 
            this.textBox_Connect_Net.Location = new System.Drawing.Point(194, 470);
            this.textBox_Connect_Net.Name = "textBox_Connect_Net";
            this.textBox_Connect_Net.Size = new System.Drawing.Size(32, 21);
            this.textBox_Connect_Net.TabIndex = 18;
            // 
            // label_Connect_Net
            // 
            this.label_Connect_Net.AutoSize = true;
            this.label_Connect_Net.Location = new System.Drawing.Point(129, 475);
            this.label_Connect_Net.Name = "label_Connect_Net";
            this.label_Connect_Net.Size = new System.Drawing.Size(59, 12);
            this.label_Connect_Net.TabIndex = 17;
            this.label_Connect_Net.Text = "上传网络:";
            // 
            // label_TIME
            // 
            this.label_TIME.AutoSize = true;
            this.label_TIME.Location = new System.Drawing.Point(386, 479);
            this.label_TIME.Name = "label_TIME";
            this.label_TIME.Size = new System.Drawing.Size(35, 12);
            this.label_TIME.TabIndex = 19;
            this.label_TIME.Text = "时间:";
            // 
            // label_Nowtime
            // 
            this.label_Nowtime.AutoSize = true;
            this.label_Nowtime.Location = new System.Drawing.Point(427, 479);
            this.label_Nowtime.Name = "label_Nowtime";
            this.label_Nowtime.Size = new System.Drawing.Size(11, 12);
            this.label_Nowtime.TabIndex = 42;
            this.label_Nowtime.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 496);
            this.Controls.Add(this.label_Nowtime);
            this.Controls.Add(this.label_TIME);
            this.Controls.Add(this.textBox_Connect_Net);
            this.Controls.Add(this.PlcConnectTextbox);
            this.Controls.Add(this.label_Connect_Net);
            this.Controls.Add(this.label_PlcConnect);
            this.Controls.Add(this.groupBox_Process_Instructions);
            this.Controls.Add(this.groupBox_Test_Results_M4);
            this.Controls.Add(this.groupBox_Test_Results_M3);
            this.Controls.Add(this.groupBox1_M4);
            this.Controls.Add(this.groupBox1_M3);
            this.Controls.Add(this.groupBox_Operator_information);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.groupBox_Operator_information.ResumeLayout(false);
            this.groupBox_Operator_information.PerformLayout();
            this.groupBox1_M3.ResumeLayout(false);
            this.groupBox1_M3.PerformLayout();
            this.groupBox1_M4.ResumeLayout(false);
            this.groupBox1_M4.PerformLayout();
            this.groupBox_Test_Results_M3.ResumeLayout(false);
            this.groupBox_Test_Results_M4.ResumeLayout(false);
            this.groupBox_Process_Instructions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox_Operator_information;
        private System.Windows.Forms.ComboBox comboBox1_foolproof_SN;
        private System.Windows.Forms.Label label_foolproof_SN;
        private System.Windows.Forms.Label MachineName_result_label;
        private System.Windows.Forms.Label LineTSC_result_label;
        private System.Windows.Forms.Label MachineName_label;
        private System.Windows.Forms.Label LineTSC_label;
        private System.Windows.Forms.ComboBox Class_comboBox;
        private System.Windows.Forms.Label Class_label;
        private System.Windows.Forms.TextBox WorkNumber_textBox;
        private System.Windows.Forms.Label WorkNumber_Label;
        private System.Windows.Forms.GroupBox groupBox1_M3;
        private System.Windows.Forms.GroupBox groupBox1_M4;
        private System.Windows.Forms.Label label_T3_Value;
        private System.Windows.Forms.Label label_T2_Value;
        private System.Windows.Forms.Label label_T1_Value;
        private System.Windows.Forms.Label label_T3_Three;
        private System.Windows.Forms.Label label_T2;
        private System.Windows.Forms.Label label_T1;
        private System.Windows.Forms.Label label_A3_Value;
        private System.Windows.Forms.Label label_A2_Value;
        private System.Windows.Forms.Label label_A1_Value;
        private System.Windows.Forms.Label label_A3;
        private System.Windows.Forms.Label label_A2;
        private System.Windows.Forms.Label label_A1;
        private System.Windows.Forms.Button button_Resert_M3;
        private System.Windows.Forms.TextBox textBox_Actuator_SN;
        private System.Windows.Forms.TextBox textBox_MainSN_M3;
        private System.Windows.Forms.Label label_Actuator_SN;
        private System.Windows.Forms.Label label_MainSN_M3;
        private System.Windows.Forms.Label label_T5;
        private System.Windows.Forms.Label label_T4;
        private System.Windows.Forms.Label label_A5_Value;
        private System.Windows.Forms.Label label_A4_Value;
        private System.Windows.Forms.Label label_A5;
        private System.Windows.Forms.Label label_A4;
        private System.Windows.Forms.Button button_Resert_M4;
        private System.Windows.Forms.TextBox textBox_MainSN_M4;
        private System.Windows.Forms.Label label_MainSN_M4;
        private System.Windows.Forms.Label label_T5_Value;
        private System.Windows.Forms.Label label_T4_Value;
        private System.Windows.Forms.GroupBox groupBox_Test_Results_M3;
        private System.Windows.Forms.GroupBox groupBox_Test_Results_M4;
        private System.Windows.Forms.Label label_Test_FinalResults_M4;
        private System.Windows.Forms.Label label_Test_FinalResults_M3;
        private System.Windows.Forms.GroupBox groupBox_Process_Instructions;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.Label label_PlcConnect;
        private System.Windows.Forms.TextBox PlcConnectTextbox;
        private System.Windows.Forms.Button Sure_button;
        private System.Windows.Forms.TextBox textBox_Connect_Net;
        private System.Windows.Forms.Label label_Connect_Net;
        private System.Windows.Forms.Label yield_M3_label;
        private System.Windows.Forms.Label Number_of_defects_M3llabel;
        private System.Windows.Forms.Label NumberofinputsM3_label;
        private System.Windows.Forms.Label yield_Value_M3_label;
        private System.Windows.Forms.Label Number_of_defects_Value_M3llabel;
        private System.Windows.Forms.Label NumberofinputsM3_Value_label;
        private System.Windows.Forms.Label yield_Value_M4_label;
        private System.Windows.Forms.Label Number_of_defects_Value_M4llabel;
        private System.Windows.Forms.Label NumberofinputsM4_Value_label;
        private System.Windows.Forms.Label yield_M4_label;
        private System.Windows.Forms.Label Number_of_defects_M4llabel;
        private System.Windows.Forms.Label NumberofinputsM4_label;
        private System.Windows.Forms.Label label_TIME;
        private System.Windows.Forms.Label label_Nowtime;
    }
}

