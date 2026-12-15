namespace RollerShutter_tester
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpConnection = new GroupBox();
            rbSerial = new RadioButton();
            rbTcp = new RadioButton();
            lblSlaveAddr = new Label();
            numSlaveAddress = new NumericUpDown();
            lblPollMs = new Label();
            numPollInterval = new NumericUpDown();
            pnlSerial = new Panel();
            lblComPort = new Label();
            cmbComPort = new ComboBox();
            btnRefreshPorts = new Button();
            lblBaudRate = new Label();
            cmbBaudRate = new ComboBox();
            pnlTcp = new Panel();
            lblHost = new Label();
            txtHost = new TextBox();
            lblTcpPort = new Label();
            numTcpPort = new NumericUpDown();
            chkRtuOverTcp = new CheckBox();
            btnConnect = new Button();
            lblConnStatus = new Label();
            grpControl = new GroupBox();
            btnUp = new Button();
            btnDown = new Button();
            btnStop = new Button();
            btnCalibrate = new Button();
            lblTargetPos = new Label();
            numTargetPos = new NumericUpDown();
            btnSetPosition = new Button();
            lblNewAddress = new Label();
            numNewAddress = new NumericUpDown();
            btnChangeAddress = new Button();
            grpSensors = new GroupBox();
            lblStateTitle = new Label();
            lblStateValue = new Label();
            lblPosTitle = new Label();
            pbPosition = new ProgressBar();
            lblPosValue = new Label();
            lblTimesTitle = new Label();
            lblTimesValue = new Label();
            lblAcsHeader = new Label();
            lblAcsUpTitle = new Label();
            pbAcsUp = new ProgressBar();
            lblAcsUpValue = new Label();
            lblAcsDownTitle = new Label();
            pbAcsDown = new ProgressBar();
            lblAcsDownValue = new Label();
            lblAcsStatusTitle = new Label();
            lblAcsStatusValue = new Label();
            grpLog = new GroupBox();
            txtLog = new TextBox();
            btnClearLog = new Button();
            lblLastUpdate = new Label();
            pollTimer = new System.Windows.Forms.Timer(components);
            grpConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSlaveAddress).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPollInterval).BeginInit();
            pnlSerial.SuspendLayout();
            pnlTcp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTcpPort).BeginInit();
            grpControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTargetPos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNewAddress).BeginInit();
            grpSensors.SuspendLayout();
            grpLog.SuspendLayout();
            SuspendLayout();
            // 
            // grpConnection
            // 
            grpConnection.Controls.Add(rbSerial);
            grpConnection.Controls.Add(rbTcp);
            grpConnection.Controls.Add(lblSlaveAddr);
            grpConnection.Controls.Add(numSlaveAddress);
            grpConnection.Controls.Add(lblPollMs);
            grpConnection.Controls.Add(numPollInterval);
            grpConnection.Controls.Add(pnlSerial);
            grpConnection.Controls.Add(pnlTcp);
            grpConnection.Controls.Add(btnConnect);
            grpConnection.Controls.Add(lblConnStatus);
            grpConnection.Location = new Point(12, 12);
            grpConnection.Name = "grpConnection";
            grpConnection.Size = new Size(796, 142);
            grpConnection.TabIndex = 0;
            grpConnection.TabStop = false;
            grpConnection.Text = "Połączenie RS-485 / Modbus";
            // 
            // rbSerial
            // 
            rbSerial.AutoSize = true;
            rbSerial.Checked = true;
            rbSerial.Location = new Point(14, 24);
            rbSerial.Name = "rbSerial";
            rbSerial.Size = new Size(161, 19);
            rbSerial.TabIndex = 0;
            rbSerial.TabStop = true;
            rbSerial.Text = "Port COM (Modbus RTU)";
            rbSerial.CheckedChanged += ConnectionMode_CheckedChanged;
            // 
            // rbTcp
            // 
            rbTcp.AutoSize = true;
            rbTcp.Location = new Point(195, 24);
            rbTcp.Name = "rbTcp";
            rbTcp.Size = new Size(148, 19);
            rbTcp.TabIndex = 1;
            rbTcp.Text = "Sieć (Modbus TCP/IP)";
            rbTcp.CheckedChanged += ConnectionMode_CheckedChanged;
            // 
            // lblSlaveAddr
            // 
            lblSlaveAddr.AutoSize = true;
            lblSlaveAddr.Location = new Point(405, 26);
            lblSlaveAddr.Name = "lblSlaveAddr";
            lblSlaveAddr.Size = new Size(71, 15);
            lblSlaveAddr.TabIndex = 7;
            lblSlaveAddr.Text = "Adres Slave:";
            // 
            // numSlaveAddress
            // 
            numSlaveAddress.Location = new Point(488, 23);
            numSlaveAddress.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
            numSlaveAddress.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSlaveAddress.Name = "numSlaveAddress";
            numSlaveAddress.Size = new Size(64, 23);
            numSlaveAddress.TabIndex = 2;
            numSlaveAddress.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblPollMs
            // 
            lblPollMs.AutoSize = true;
            lblPollMs.Location = new Point(574, 26);
            lblPollMs.Name = "lblPollMs";
            lblPollMs.Size = new Size(73, 15);
            lblPollMs.TabIndex = 8;
            lblPollMs.Text = "Odczyt [ms]:";
            // 
            // numPollInterval
            // 
            numPollInterval.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numPollInterval.Location = new Point(658, 23);
            numPollInterval.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            numPollInterval.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            numPollInterval.Name = "numPollInterval";
            numPollInterval.Size = new Size(74, 23);
            numPollInterval.TabIndex = 3;
            numPollInterval.Value = new decimal(new int[] { 500, 0, 0, 0 });
            numPollInterval.ValueChanged += NumPollInterval_ValueChanged;
            // 
            // pnlSerial
            // 
            pnlSerial.Controls.Add(lblComPort);
            pnlSerial.Controls.Add(cmbComPort);
            pnlSerial.Controls.Add(btnRefreshPorts);
            pnlSerial.Controls.Add(lblBaudRate);
            pnlSerial.Controls.Add(cmbBaudRate);
            pnlSerial.Location = new Point(12, 54);
            pnlSerial.Name = "pnlSerial";
            pnlSerial.Size = new Size(545, 36);
            pnlSerial.TabIndex = 4;
            // 
            // lblComPort
            // 
            lblComPort.AutoSize = true;
            lblComPort.Location = new Point(2, 9);
            lblComPort.Name = "lblComPort";
            lblComPort.Size = new Size(32, 15);
            lblComPort.TabIndex = 3;
            lblComPort.Text = "Port:";
            // 
            // cmbComPort
            // 
            cmbComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComPort.Location = new Point(44, 6);
            cmbComPort.Name = "cmbComPort";
            cmbComPort.Size = new Size(125, 23);
            cmbComPort.TabIndex = 0;
            // 
            // btnRefreshPorts
            // 
            btnRefreshPorts.Location = new Point(176, 5);
            btnRefreshPorts.Name = "btnRefreshPorts";
            btnRefreshPorts.Size = new Size(80, 25);
            btnRefreshPorts.TabIndex = 1;
            btnRefreshPorts.Text = "Odśwież";
            btnRefreshPorts.Click += BtnRefreshPorts_Click;
            // 
            // lblBaudRate
            // 
            lblBaudRate.AutoSize = true;
            lblBaudRate.Location = new Point(272, 9);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(57, 15);
            lblBaudRate.TabIndex = 4;
            lblBaudRate.Text = "Prędkość:";
            // 
            // cmbBaudRate
            // 
            cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaudRate.Location = new Point(340, 6);
            cmbBaudRate.Name = "cmbBaudRate";
            cmbBaudRate.Size = new Size(100, 23);
            cmbBaudRate.TabIndex = 2;
            // 
            // pnlTcp
            // 
            pnlTcp.Controls.Add(lblHost);
            pnlTcp.Controls.Add(txtHost);
            pnlTcp.Controls.Add(lblTcpPort);
            pnlTcp.Controls.Add(numTcpPort);
            pnlTcp.Controls.Add(chkRtuOverTcp);
            pnlTcp.Location = new Point(12, 54);
            pnlTcp.Name = "pnlTcp";
            pnlTcp.Size = new Size(545, 36);
            pnlTcp.TabIndex = 5;
            pnlTcp.Visible = false;
            // 
            // lblHost
            // 
            lblHost.AutoSize = true;
            lblHost.Location = new Point(2, 9);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(55, 15);
            lblHost.TabIndex = 3;
            lblHost.Text = "Host / IP:";
            // 
            // txtHost
            // 
            txtHost.Location = new Point(66, 6);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(165, 23);
            txtHost.TabIndex = 0;
            txtHost.Text = "192.168.8.25";
            // 
            // lblTcpPort
            // 
            lblTcpPort.AutoSize = true;
            lblTcpPort.Location = new Point(242, 9);
            lblTcpPort.Name = "lblTcpPort";
            lblTcpPort.Size = new Size(32, 15);
            lblTcpPort.TabIndex = 4;
            lblTcpPort.Text = "Port:";
            // 
            // numTcpPort
            // 
            numTcpPort.Location = new Point(280, 6);
            numTcpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numTcpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTcpPort.Name = "numTcpPort";
            numTcpPort.Size = new Size(76, 23);
            numTcpPort.TabIndex = 1;
            numTcpPort.Value = new decimal(new int[] { 8887, 0, 0, 0 });
            // 
            // chkRtuOverTcp
            // 
            chkRtuOverTcp.AutoSize = true;
            chkRtuOverTcp.Location = new Point(372, 8);
            chkRtuOverTcp.Name = "chkRtuOverTcp";
            chkRtuOverTcp.Size = new Size(99, 19);
            chkRtuOverTcp.TabIndex = 2;
            chkRtuOverTcp.Text = "RTU over TCP";
            // 
            // btnConnect
            // 
            btnConnect.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConnect.Location = new Point(574, 56);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(206, 34);
            btnConnect.TabIndex = 6;
            btnConnect.Text = "Połącz";
            btnConnect.Click += BtnConnect_Click;
            // 
            // lblConnStatus
            // 
            lblConnStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConnStatus.ForeColor = Color.DimGray;
            lblConnStatus.Location = new Point(14, 104);
            lblConnStatus.Name = "lblConnStatus";
            lblConnStatus.Size = new Size(766, 24);
            lblConnStatus.TabIndex = 9;
            lblConnStatus.Text = "Status: Rozłączony";
            // 
            // grpControl
            // 
            grpControl.Controls.Add(btnUp);
            grpControl.Controls.Add(btnDown);
            grpControl.Controls.Add(btnStop);
            grpControl.Controls.Add(btnCalibrate);
            grpControl.Controls.Add(lblTargetPos);
            grpControl.Controls.Add(numTargetPos);
            grpControl.Controls.Add(btnSetPosition);
            grpControl.Controls.Add(lblNewAddress);
            grpControl.Controls.Add(numNewAddress);
            grpControl.Controls.Add(btnChangeAddress);
            grpControl.Location = new Point(12, 162);
            grpControl.Name = "grpControl";
            grpControl.Size = new Size(388, 260);
            grpControl.TabIndex = 1;
            grpControl.TabStop = false;
            grpControl.Text = "Sterowanie (Komendy Modbus)";
            // 
            // btnUp
            // 
            btnUp.Enabled = false;
            btnUp.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUp.Location = new Point(16, 28);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(170, 52);
            btnUp.TabIndex = 0;
            btnUp.Text = "▲ GÓRA (OPEN)";
            btnUp.Click += BtnUp_Click;
            // 
            // btnDown
            // 
            btnDown.Enabled = false;
            btnDown.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDown.Location = new Point(200, 28);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(170, 52);
            btnDown.TabIndex = 1;
            btnDown.Text = "▼ DÓŁ (CLOSE)";
            btnDown.Click += BtnDown_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.MistyRose;
            btnStop.Enabled = false;
            btnStop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStop.Location = new Point(16, 92);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(170, 52);
            btnStop.TabIndex = 2;
            btnStop.Text = "■ STOP";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += BtnStop_Click;
            // 
            // btnCalibrate
            // 
            btnCalibrate.Enabled = false;
            btnCalibrate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCalibrate.Location = new Point(200, 92);
            btnCalibrate.Name = "btnCalibrate";
            btnCalibrate.Size = new Size(170, 52);
            btnCalibrate.TabIndex = 3;
            btnCalibrate.Text = "⚙ KALIBRACJA";
            btnCalibrate.Click += BtnCalibrate_Click;
            // 
            // lblTargetPos
            // 
            lblTargetPos.AutoSize = true;
            lblTargetPos.Location = new Point(16, 168);
            lblTargetPos.Name = "lblTargetPos";
            lblTargetPos.Size = new Size(141, 15);
            lblTargetPos.TabIndex = 8;
            lblTargetPos.Text = "Pozycja docelowa (HR 2):";
            // 
            // numTargetPos
            // 
            numTargetPos.Enabled = false;
            numTargetPos.Location = new Point(176, 165);
            numTargetPos.Name = "numTargetPos";
            numTargetPos.Size = new Size(64, 23);
            numTargetPos.TabIndex = 4;
            // 
            // btnSetPosition
            // 
            btnSetPosition.Enabled = false;
            btnSetPosition.Location = new Point(250, 163);
            btnSetPosition.Name = "btnSetPosition";
            btnSetPosition.Size = new Size(120, 27);
            btnSetPosition.TabIndex = 5;
            btnSetPosition.Text = "Ustaw pozycję";
            btnSetPosition.Click += BtnSetPosition_Click;
            // 
            // lblNewAddress
            // 
            lblNewAddress.AutoSize = true;
            lblNewAddress.Location = new Point(16, 212);
            lblNewAddress.Name = "lblNewAddress";
            lblNewAddress.Size = new Size(148, 15);
            lblNewAddress.TabIndex = 9;
            lblNewAddress.Text = "Nowy adres (HR 4, 50-80):";
            // 
            // numNewAddress
            // 
            numNewAddress.Enabled = false;
            numNewAddress.Location = new Point(176, 209);
            numNewAddress.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            numNewAddress.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numNewAddress.Name = "numNewAddress";
            numNewAddress.Size = new Size(64, 23);
            numNewAddress.TabIndex = 6;
            numNewAddress.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // btnChangeAddress
            // 
            btnChangeAddress.Enabled = false;
            btnChangeAddress.Location = new Point(250, 207);
            btnChangeAddress.Name = "btnChangeAddress";
            btnChangeAddress.Size = new Size(120, 27);
            btnChangeAddress.TabIndex = 7;
            btnChangeAddress.Text = "Zmień adres";
            btnChangeAddress.Click += BtnChangeAddress_Click;
            // 
            // grpSensors
            // 
            grpSensors.Controls.Add(lblStateTitle);
            grpSensors.Controls.Add(lblStateValue);
            grpSensors.Controls.Add(lblPosTitle);
            grpSensors.Controls.Add(pbPosition);
            grpSensors.Controls.Add(lblPosValue);
            grpSensors.Controls.Add(lblTimesTitle);
            grpSensors.Controls.Add(lblTimesValue);
            grpSensors.Controls.Add(lblAcsHeader);
            grpSensors.Controls.Add(lblAcsUpTitle);
            grpSensors.Controls.Add(pbAcsUp);
            grpSensors.Controls.Add(lblAcsUpValue);
            grpSensors.Controls.Add(lblAcsDownTitle);
            grpSensors.Controls.Add(pbAcsDown);
            grpSensors.Controls.Add(lblAcsDownValue);
            grpSensors.Controls.Add(lblAcsStatusTitle);
            grpSensors.Controls.Add(lblAcsStatusValue);
            grpSensors.Location = new Point(412, 162);
            grpSensors.Name = "grpSensors";
            grpSensors.Size = new Size(396, 260);
            grpSensors.TabIndex = 2;
            grpSensors.TabStop = false;
            grpSensors.Text = "Stan urządzenia i wyniki sensorów";
            // 
            // lblStateTitle
            // 
            lblStateTitle.AutoSize = true;
            lblStateTitle.Location = new Point(14, 28);
            lblStateTitle.Name = "lblStateTitle";
            lblStateTitle.Size = new Size(68, 15);
            lblStateTitle.TabIndex = 0;
            lblStateTitle.Text = "Stan (HR 1):";
            // 
            // lblStateValue
            // 
            lblStateValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStateValue.Location = new Point(136, 26);
            lblStateValue.Name = "lblStateValue";
            lblStateValue.Size = new Size(246, 22);
            lblStateValue.TabIndex = 1;
            lblStateValue.Text = "—";
            // 
            // lblPosTitle
            // 
            lblPosTitle.AutoSize = true;
            lblPosTitle.Location = new Point(14, 60);
            lblPosTitle.Name = "lblPosTitle";
            lblPosTitle.Size = new Size(85, 15);
            lblPosTitle.TabIndex = 2;
            lblPosTitle.Text = "Pozycja (HR 3):";
            // 
            // pbPosition
            // 
            pbPosition.Location = new Point(136, 58);
            pbPosition.Name = "pbPosition";
            pbPosition.Size = new Size(175, 22);
            pbPosition.TabIndex = 3;
            // 
            // lblPosValue
            // 
            lblPosValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPosValue.Location = new Point(318, 60);
            lblPosValue.Name = "lblPosValue";
            lblPosValue.Size = new Size(64, 20);
            lblPosValue.TabIndex = 4;
            lblPosValue.Text = "— %";
            // 
            // lblTimesTitle
            // 
            lblTimesTitle.AutoSize = true;
            lblTimesTitle.Location = new Point(14, 92);
            lblTimesTitle.Name = "lblTimesTitle";
            lblTimesTitle.Size = new Size(89, 15);
            lblTimesTitle.TabIndex = 5;
            lblTimesTitle.Text = "Czasy (HR 5/6):";
            // 
            // lblTimesValue
            // 
            lblTimesValue.Location = new Point(136, 92);
            lblTimesValue.Name = "lblTimesValue";
            lblTimesValue.Size = new Size(246, 20);
            lblTimesValue.TabIndex = 6;
            lblTimesValue.Text = "UP: — s  |  DOWN: — s";
            // 
            // lblAcsHeader
            // 
            lblAcsHeader.AutoSize = true;
            lblAcsHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAcsHeader.Location = new Point(14, 124);
            lblAcsHeader.Name = "lblAcsHeader";
            lblAcsHeader.Size = new Size(185, 15);
            lblAcsHeader.TabIndex = 7;
            lblAcsHeader.Text = "Czujniki prądu ACS712 (HR 7–9):";
            // 
            // lblAcsUpTitle
            // 
            lblAcsUpTitle.AutoSize = true;
            lblAcsUpTitle.Location = new Point(14, 152);
            lblAcsUpTitle.Name = "lblAcsUpTitle";
            lblAcsUpTitle.Size = new Size(97, 15);
            lblAcsUpTitle.TabIndex = 8;
            lblAcsUpTitle.Text = "ACS UP (GPIO 4):";
            // 
            // pbAcsUp
            // 
            pbAcsUp.Location = new Point(136, 150);
            pbAcsUp.Maximum = 1000;
            pbAcsUp.Name = "pbAcsUp";
            pbAcsUp.Size = new Size(165, 20);
            pbAcsUp.TabIndex = 9;
            // 
            // lblAcsUpValue
            // 
            lblAcsUpValue.Location = new Point(308, 152);
            lblAcsUpValue.Name = "lblAcsUpValue";
            lblAcsUpValue.Size = new Size(76, 20);
            lblAcsUpValue.TabIndex = 10;
            lblAcsUpValue.Text = "—";
            // 
            // lblAcsDownTitle
            // 
            lblAcsDownTitle.AutoSize = true;
            lblAcsDownTitle.Location = new Point(14, 182);
            lblAcsDownTitle.Name = "lblAcsDownTitle";
            lblAcsDownTitle.Size = new Size(117, 15);
            lblAcsDownTitle.TabIndex = 11;
            lblAcsDownTitle.Text = "ACS DOWN (GPIO 0):";
            // 
            // pbAcsDown
            // 
            pbAcsDown.Location = new Point(136, 180);
            pbAcsDown.Maximum = 1000;
            pbAcsDown.Name = "pbAcsDown";
            pbAcsDown.Size = new Size(165, 20);
            pbAcsDown.TabIndex = 12;
            // 
            // lblAcsDownValue
            // 
            lblAcsDownValue.Location = new Point(308, 182);
            lblAcsDownValue.Name = "lblAcsDownValue";
            lblAcsDownValue.Size = new Size(76, 20);
            lblAcsDownValue.TabIndex = 13;
            lblAcsDownValue.Text = "—";
            // 
            // lblAcsStatusTitle
            // 
            lblAcsStatusTitle.AutoSize = true;
            lblAcsStatusTitle.Location = new Point(14, 212);
            lblAcsStatusTitle.Name = "lblAcsStatusTitle";
            lblAcsStatusTitle.Size = new Size(102, 15);
            lblAcsStatusTitle.TabIndex = 14;
            lblAcsStatusTitle.Text = "Status ACS (HR 9):";
            // 
            // lblAcsStatusValue
            // 
            lblAcsStatusValue.Location = new Point(136, 212);
            lblAcsStatusValue.Name = "lblAcsStatusValue";
            lblAcsStatusValue.Size = new Size(246, 38);
            lblAcsStatusValue.TabIndex = 15;
            lblAcsStatusValue.Text = "—";
            // 
            // grpLog
            // 
            grpLog.Controls.Add(txtLog);
            grpLog.Controls.Add(btnClearLog);
            grpLog.Controls.Add(lblLastUpdate);
            grpLog.Location = new Point(12, 430);
            grpLog.Name = "grpLog";
            grpLog.Size = new Size(796, 208);
            grpLog.TabIndex = 3;
            grpLog.TabStop = false;
            grpLog.Text = "Log komunikacji";
            // 
            // txtLog
            // 
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.Location = new Point(12, 22);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(772, 146);
            txtLog.TabIndex = 0;
            // 
            // btnClearLog
            // 
            btnClearLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClearLog.Location = new Point(684, 174);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(100, 25);
            btnClearLog.TabIndex = 1;
            btnClearLog.Text = "Wyczyść log";
            btnClearLog.Click += BtnClearLog_Click;
            // 
            // lblLastUpdate
            // 
            lblLastUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLastUpdate.Location = new Point(14, 178);
            lblLastUpdate.Name = "lblLastUpdate";
            lblLastUpdate.Size = new Size(450, 20);
            lblLastUpdate.TabIndex = 2;
            lblLastUpdate.Text = "Ostatni odczyt: —";
            // 
            // pollTimer
            // 
            pollTimer.Interval = 500;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(820, 650);
            Controls.Add(grpConnection);
            Controls.Add(grpControl);
            Controls.Add(grpSensors);
            Controls.Add(grpLog);
            MinimumSize = new Size(836, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Roller Shutter Tester — Modbus RTU (COM) / TCP/IP";
            grpConnection.ResumeLayout(false);
            grpConnection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSlaveAddress).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPollInterval).EndInit();
            pnlSerial.ResumeLayout(false);
            pnlSerial.PerformLayout();
            pnlTcp.ResumeLayout(false);
            pnlTcp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTcpPort).EndInit();
            grpControl.ResumeLayout(false);
            grpControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTargetPos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNewAddress).EndInit();
            grpSensors.ResumeLayout(false);
            grpSensors.PerformLayout();
            grpLog.ResumeLayout(false);
            grpLog.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpConnection;
        private RadioButton rbSerial;
        private RadioButton rbTcp;
        private Label lblSlaveAddr;
        private NumericUpDown numSlaveAddress;
        private Label lblPollMs;
        private NumericUpDown numPollInterval;
        private Panel pnlSerial;
        private Label lblComPort;
        private ComboBox cmbComPort;
        private Button btnRefreshPorts;
        private Label lblBaudRate;
        private ComboBox cmbBaudRate;
        private Panel pnlTcp;
        private Label lblHost;
        private TextBox txtHost;
        private Label lblTcpPort;
        private NumericUpDown numTcpPort;
        private CheckBox chkRtuOverTcp;
        private Button btnConnect;
        private Label lblConnStatus;
        private GroupBox grpControl;
        private Button btnUp;
        private Button btnDown;
        private Button btnStop;
        private Button btnCalibrate;
        private Label lblTargetPos;
        private NumericUpDown numTargetPos;
        private Button btnSetPosition;
        private Label lblNewAddress;
        private NumericUpDown numNewAddress;
        private Button btnChangeAddress;
        private GroupBox grpSensors;
        private Label lblStateTitle;
        private Label lblStateValue;
        private Label lblPosTitle;
        private ProgressBar pbPosition;
        private Label lblPosValue;
        private Label lblTimesTitle;
        private Label lblTimesValue;
        private Label lblAcsHeader;
        private Label lblAcsUpTitle;
        private ProgressBar pbAcsUp;
        private Label lblAcsUpValue;
        private Label lblAcsDownTitle;
        private ProgressBar pbAcsDown;
        private Label lblAcsDownValue;
        private Label lblAcsStatusTitle;
        private Label lblAcsStatusValue;
        private GroupBox grpLog;
        private TextBox txtLog;
        private Button btnClearLog;
        private Label lblLastUpdate;
        private System.Windows.Forms.Timer pollTimer;
    }
}
