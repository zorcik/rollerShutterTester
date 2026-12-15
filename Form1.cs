using System.IO.Ports;
using RollerShutter_tester.Modbus;

namespace RollerShutter_tester
{
    public partial class Form1 : Form
    {
        private IModbusClient? _client;
        private CancellationTokenSource? _sessionCts;
        private bool _isPolling;
        private bool _acsRegistersSupported = true;
        private int _consecutivePollErrors;
        private ushort? _lastObservedTargetReg;

        public Form1()
        {
            InitializeComponent();

            ConfigureForm();
            ConfigureAccessibility();
            ConfigureControlDefaults();
            ConfigureSerialSettings();
            ConfigurePolling();

            RefreshComPorts();
            UpdateConnectionModeUi();
            UpdateConnectedUi(false);
        }

        private void ConfigureForm()
        {
            FormClosing += Form1_FormClosing;

            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            Padding = new Padding(8);
            MinimumSize = new Size(860, 680);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            DoubleBuffered = true;

            ConfigureResponsiveLayout();
        }

        private void ConfigureResponsiveLayout()
        {
            var rootLayout = new TableLayoutPanel
            {
                Name = "rootLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(4),
                Margin = new Padding(0)
            };

            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 146F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 266F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var middleLayout = new TableLayoutPanel
            {
                Name = "middleLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };

            middleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            middleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            middleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            grpConnection.Dock = DockStyle.Fill;
            grpControl.Dock = DockStyle.Fill;
            grpSensors.Dock = DockStyle.Fill;
            grpLog.Dock = DockStyle.Fill;

            middleLayout.Controls.Add(grpControl, 0, 0);
            middleLayout.Controls.Add(grpSensors, 1, 0);

            rootLayout.Controls.Add(grpConnection, 0, 0);
            rootLayout.Controls.Add(middleLayout, 0, 1);
            rootLayout.Controls.Add(grpLog, 0, 2);

            Controls.Clear();
            Controls.Add(rootLayout);
        }

        private void ConfigureAccessibility()
        {
            SetAccessibleName(rbSerial, "Połączenie przez port szeregowy");
            SetAccessibleName(rbTcp, "Połączenie przez sieć TCP");
            SetAccessibleName(numSlaveAddress, "Adres urządzenia Modbus");
            SetAccessibleName(numPollInterval, "Interwał odczytu w milisekundach");
            SetAccessibleName(cmbComPort, "Port COM");
            SetAccessibleName(cmbBaudRate, "Prędkość transmisji");
            SetAccessibleName(txtHost, "Adres hosta Modbus TCP");
            SetAccessibleName(numTcpPort, "Port TCP");
            SetAccessibleName(chkRtuOverTcp, "Tryb RTU over TCP");

            SetAccessibleName(btnConnect, "Połącz lub rozłącz urządzenie");
            SetAccessibleName(btnUp, "Otwórz roletę");
            SetAccessibleName(btnDown, "Zamknij roletę");
            SetAccessibleName(btnStop, "Zatrzymaj roletę");
            SetAccessibleName(btnCalibrate, "Kalibruj urządzenie");
            SetAccessibleName(btnSetPosition, "Ustaw pozycję rolety");
            SetAccessibleName(btnChangeAddress, "Zmień adres urządzenia");
            SetAccessibleName(btnClearLog, "Wyczyść dziennik komunikacji");

            txtLog.AccessibleRole = AccessibleRole.Text;
            lblConnStatus.AccessibleRole = AccessibleRole.StatusBar;
            lblStateValue.AccessibleRole = AccessibleRole.StaticText;
            lblPosValue.AccessibleRole = AccessibleRole.StaticText;
            lblAcsStatusValue.AccessibleRole = AccessibleRole.StaticText;
        }

        private static void SetAccessibleName(Control control, string name)
        {
            control.AccessibleName = name;
        }

        private void ConfigureControlDefaults()
        {
            ConfigureButton(btnUp, Color.Honeydew);
            ConfigureButton(btnDown, Color.LemonChiffon);
            ConfigureButton(btnStop, Color.MistyRose);
            ConfigureButton(btnCalibrate, Color.Lavender);
            ConfigureButton(btnSetPosition, SystemColors.Control);
            ConfigureButton(btnChangeAddress, SystemColors.Control);
            ConfigureButton(btnClearLog, SystemColors.Control);

            btnConnect.FlatStyle = FlatStyle.System;
            btnConnect.UseVisualStyleBackColor = true;

            btnStop.ForeColor = Color.DarkRed;
            btnStop.AccessibleDescription = "Natychmiast zatrzymuje ruch rolety.";
            btnUp.AccessibleDescription = "Wysyła komendę otwierania rolety.";
            btnDown.AccessibleDescription = "Wysyła komendę zamykania rolety.";
            btnCalibrate.AccessibleDescription = "Rozpoczyna procedurę kalibracji.";

            ConfigureNumericInput(numSlaveAddress, 1, 247, 50);
            ConfigureNumericInput(numPollInterval, 200, 5000, 500);
            ConfigureNumericInput(numTcpPort, 1, 65535, 8887);
            ConfigureNumericInput(numTargetPos, 0, 100, 0);
            ConfigureNumericInput(numNewAddress, 50, 80, 50);

            txtHost.PlaceholderText = "np. 192.168.8.25";
            txtHost.MaxLength = 255;

            txtLog.WordWrap = false;
            txtLog.HideSelection = false;
        }

        private static void ConfigureButton(Button button, Color backColor)
        {
            button.UseVisualStyleBackColor = false;
            button.BackColor = backColor;
            button.AutoSize = false;
            button.MinimumSize = new Size(90, 27);
        }

        private static void ConfigureNumericInput(
            NumericUpDown control,
            decimal minimum,
            decimal maximum,
            decimal value)
        {
            control.Minimum = minimum;
            control.Maximum = maximum;
            control.Value = value;
            control.ThousandsSeparator = false;
            control.TextAlign = HorizontalAlignment.Right;
        }

        private void ConfigureSerialSettings()
        {
            cmbBaudRate.Items.Clear();
            cmbBaudRate.Items.AddRange(new object[]
            {
                "9600",
                "19200",
                "38400",
                "57600",
                "115200"
            });
            cmbBaudRate.SelectedItem = "9600";
        }

        private void ConfigurePolling()
        {
            pollTimer.Interval = (int)numPollInterval.Value;
            pollTimer.Tick -= PollTimer_Tick;
            pollTimer.Tick += PollTimer_Tick;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            pollTimer.Stop();
            DisconnectClient();
        }

        private byte SlaveAddress => (byte)numSlaveAddress.Value;

        private void RefreshComPorts()
        {
            string? selected = cmbComPort.SelectedItem as string;
            string[] ports = SerialPort.GetPortNames();
            Array.Sort(ports, StringComparer.OrdinalIgnoreCase);

            cmbComPort.Items.Clear();
            cmbComPort.Items.AddRange(ports);

            if (selected is not null && cmbComPort.Items.Contains(selected))
            {
                cmbComPort.SelectedItem = selected;
            }
            else if (cmbComPort.Items.Count > 0)
            {
                cmbComPort.SelectedIndex = 0;
            }
        }

        private void ConnectionMode_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateConnectionModeUi();
        }

        private void UpdateConnectionModeUi()
        {
            bool isSerial = rbSerial.Checked;
            bool isDisconnected = _client is null;

            pnlSerial.Visible = isSerial;
            pnlTcp.Visible = !isSerial;

            SetControlsEnabled(pnlSerial, isSerial && isDisconnected);
            SetControlsEnabled(pnlTcp, !isSerial && isDisconnected);

            if (isDisconnected)
            {
                lblConnStatus.Text = isSerial
                    ? "Status: Rozłączony — tryb Modbus RTU"
                    : "Status: Rozłączony — tryb Modbus TCP";
            }

            if (Visible && isDisconnected)
            {
                if (isSerial)
                    cmbComPort.Focus();
                else
                    txtHost.Focus();
            }
        }

        private static void SetControlsEnabled(Control parent, bool enabled)
        {
            foreach (Control control in parent.Controls)
            {
                control.Enabled = enabled;
            }
        }

        private void NumPollInterval_ValueChanged(object? sender, EventArgs e)
        {
            pollTimer.Interval = (int)numPollInterval.Value;
        }

        private void BtnRefreshPorts_Click(object? sender, EventArgs e)
        {
            RefreshComPorts();
            AppendLog($"Odświeżono listę portów COM ({cmbComPort.Items.Count}).");
        }

        private async void BtnConnect_Click(object? sender, EventArgs e)
        {
            if (_client is not null)
            {
                DisconnectClient();
                AppendLog("Rozłączono.");
                return;
            }

            IModbusClient newClient;
            try
            {
                if (rbSerial.Checked)
                {
                    if (cmbComPort.SelectedItem is not string portName || string.IsNullOrWhiteSpace(portName))
                    {
                        MessageBox.Show(this, "Wybierz port COM.", "Brak portu COM",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int baudRate = int.Parse(cmbBaudRate.SelectedItem?.ToString() ?? "9600");
                    newClient = new ModbusRtuClient(portName, baudRate, timeoutMs: 2500);
                }
                else
                {
                    string host = txtHost.Text.Trim();
                    if (string.IsNullOrWhiteSpace(host))
                    {
                        MessageBox.Show(this, "Podaj adres IP lub nazwę hosta.", "Brak adresu",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int tcpPort = (int)numTcpPort.Value;
                    newClient = new ModbusTcpClient(host, tcpPort, chkRtuOverTcp.Checked, timeoutMs: 2500);
                }
            }
            catch (Exception ex)
            {
                AppendLog($"Błąd konfiguracji: {ex.Message}");
                return;
            }

            btnConnect.Enabled = false;
            lblConnStatus.Text = "Status: Łączenie...";
            lblConnStatus.ForeColor = Color.DarkOrange;

            try
            {
                await newClient.ConnectAsync();
                _client = newClient;
                _sessionCts = new CancellationTokenSource();
                _acsRegistersSupported = true;
                _consecutivePollErrors = 0;
                _lastObservedTargetReg = null;

                UpdateConnectedUi(true);
                AppendLog($"Połączono: {_client.ConnectionDescription}, Slave={SlaveAddress}");

                pollTimer.Interval = (int)numPollInterval.Value;
                pollTimer.Start();
                await PollOnceAsync();
            }
            catch (Exception ex)
            {
                newClient.Dispose();
                UpdateConnectedUi(false);
                AppendLog($"Błąd połączenia: {ex.Message}");
                MessageBox.Show(this, $"Nie udało się połączyć:\n{ex.Message}", "Błąd połączenia",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConnect.Enabled = true;
            }
        }

        private void DisconnectClient()
        {
            pollTimer.Stop();
            _isPolling = false;

            if (_sessionCts is not null)
            {
                try { _sessionCts.Cancel(); } catch { }
                _sessionCts.Dispose();
                _sessionCts = null;
            }

            if (_client is not null)
            {
                try
                {
                    _client.Dispose();
                }
                catch
                {
                    // Ignore dispose errors
                }
                _client = null;
            }

            if (!IsDisposed)
            {
                UpdateConnectedUi(false);
                ResetTelemetryUi();
            }
        }

        private void UpdateConnectedUi(bool connected)
        {
            btnConnect.Text = connected ? "Rozłącz" : "Połącz";
            rbSerial.Enabled = !connected;
            rbTcp.Enabled = !connected;
            SetControlsEnabled(pnlSerial, !connected && rbSerial.Checked);
            SetControlsEnabled(pnlTcp, !connected && !rbSerial.Checked);

            btnUp.Enabled = connected;
            btnDown.Enabled = connected;
            btnStop.Enabled = connected;
            btnCalibrate.Enabled = connected;
            numTargetPos.Enabled = connected;
            btnSetPosition.Enabled = connected;
            numNewAddress.Enabled = connected;
            btnChangeAddress.Enabled = connected;

            if (connected && _client is not null)
            {
                lblConnStatus.Text = $"Status: Połączony — {_client.ConnectionDescription}";
                lblConnStatus.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblConnStatus.Text = rbSerial.Checked
                    ? "Status: Rozłączony — tryb Modbus RTU"
                    : "Status: Rozłączony — tryb Modbus TCP";
                lblConnStatus.ForeColor = Color.DimGray;
            }
        }

        private void ResetTelemetryUi()
        {
            lblStateValue.Text = "—";
            lblStateValue.ForeColor = SystemColors.ControlText;
            pbPosition.Value = 0;
            lblPosValue.Text = "— %";
            lblTimesValue.Text = "UP: — s  |  DOWN: — s";
            pbAcsUp.Value = 0;
            lblAcsUpValue.Text = "—";
            pbAcsDown.Value = 0;
            lblAcsDownValue.Text = "—";
            lblAcsStatusValue.Text = "—";
            lblLastUpdate.Text = "Ostatni odczyt: —";
        }

        private async void PollTimer_Tick(object? sender, EventArgs e)
        {
            await PollOnceAsync();
        }

        private async Task PollOnceAsync()
        {
            var client = _client;
            var cts = _sessionCts;
            if (client is null || cts is null || cts.IsCancellationRequested || !client.IsConnected || _isPolling)
                return;

            var ct = cts.Token;
            _isPolling = true;
            try
            {
                byte addr = SlaveAddress;

                ushort[] regs;
                bool hasAcs = false;

                if (_acsRegistersSupported)
                {
                    try
                    {
                        // Read HR 1..9 in a single Modbus transaction to halve RS-485 bus traffic
                        regs = await client.ReadHoldingRegistersAsync(addr, RollerShutterRegisters.HrState, 9, ct);
                        hasAcs = true;
                    }
                    catch (ModbusProtocolException ex) when (ex.ExceptionCode == 0x02)
                    {
                        // Older firmware exposing only HR 0..6
                        _acsRegistersSupported = false;
                        AppendLog("Urządzenie nie udostępnia rejestrów HR 7–9 (ACS712) — przełączam na odczyt HR 1–6.");
                        regs = await client.ReadHoldingRegistersAsync(addr, RollerShutterRegisters.HrState, 6, ct);
                    }
                }
                else
                {
                    regs = await client.ReadHoldingRegistersAsync(addr, RollerShutterRegisters.HrState, 6, ct);
                }

                if (ct.IsCancellationRequested || IsDisposed) return;

                var telemetry = new RollerShutterTelemetry(
                    State: regs[0],
                    CurrentPosition: regs[2],
                    ModbusAddress: regs[3],
                    UpTimeUnits100Ms: regs[4],
                    DownTimeUnits100Ms: regs[5],
                    HasAcsRegisters: hasAcs,
                    AcsUpPp: hasAcs ? regs[6] : (ushort)0,
                    AcsDownPp: hasAcs ? regs[7] : (ushort)0,
                    AcsStatus: hasAcs ? regs[8] : (ushort)0);

                _consecutivePollErrors = 0;
                _lastObservedTargetReg = regs[1];
                UpdateTelemetryUi(telemetry);
            }
            catch (OperationCanceledException)
            {
                // Normal cancellation during disconnect or form closing
            }
            catch (Exception ex)
            {
                if (ct.IsCancellationRequested || IsDisposed) return;

                _consecutivePollErrors++;
                if (_consecutivePollErrors <= 3 || _consecutivePollErrors % 10 == 0)
                {
                    AppendLog($"Błąd odczytu (Slave={SlaveAddress}): {ex.Message}");
                }

                if (_client is not null && !_client.IsConnected)
                {
                    AppendLog("Utracono połączenie.");
                    DisconnectClient();
                }
            }
            finally
            {
                _isPolling = false;
            }
        }

        private void UpdateTelemetryUi(RollerShutterTelemetry t)
        {
            lblStateValue.Text = t.StateName;
            lblStateValue.ForeColor = t.State switch
            {
                1 or 3 => Color.RoyalBlue,
                2 => Color.DarkGreen,
                4 => Color.DarkSlateBlue,
                5 => Color.DarkOrange,
                _ => SystemColors.ControlText
            };

            int pos = Math.Clamp((int)t.CurrentPosition, 0, 100);
            pbPosition.Value = pos;
            lblPosValue.Text = $"{pos} %";

            double upSec = t.UpTimeUnits100Ms / 10.0;
            double downSec = t.DownTimeUnits100Ms / 10.0;
            lblTimesValue.Text = $"UP: {upSec:F1} s ({t.UpTimeUnits100Ms})  |  DOWN: {downSec:F1} s ({t.DownTimeUnits100Ms})";

            if (t.HasAcsRegisters)
            {
                pbAcsUp.Value = Math.Clamp((int)t.AcsUpPp, 0, pbAcsUp.Maximum);
                lblAcsUpValue.Text = $"pp = {t.AcsUpPp}";

                pbAcsDown.Value = Math.Clamp((int)t.AcsDownPp, 0, pbAcsDown.Maximum);
                lblAcsDownValue.Text = $"pp = {t.AcsDownPp}";

                string installed = t.AcsInstalled ? "TAK" : "NIE";
                string flowing = t.AcsCurrentFlowing ? "TAK" : "NIE";
                string grace = t.AcsStartupGrace ? "TAK" : "NIE";
                string endStop = t.AcsEndStopReached ? "TAK" : "NIE";
                lblAcsStatusValue.Text = $"ACS: {installed} | Prąd: {flowing}\r\nGrace: {grace} | Krańcówka: {endStop}";
            }
            else
            {
                pbAcsUp.Value = 0;
                lblAcsUpValue.Text = "n/d";
                pbAcsDown.Value = 0;
                lblAcsDownValue.Text = "n/d";
                lblAcsStatusValue.Text = "Brak HR 7–9 w firmware ESP32";
            }

            lblLastUpdate.Text = $"Ostatni odczyt: {DateTime.Now:HH:mm:ss.fff} (Slave={t.ModbusAddress})";
        }

        private async Task SendCommandAsync(ushort commandValue, string label)
        {
            var client = _client;
            var ct = _sessionCts?.Token ?? CancellationToken.None;
            if (client is null || !client.IsConnected) return;

            try
            {
                await client.WriteSingleRegisterAsync(SlaveAddress, RollerShutterRegisters.HrCommand, commandValue, ct);
                AppendLog($"Wysłano komendę: {label} (HR 0 = {commandValue}, Slave={SlaveAddress})");
                await PollOnceAsync();
            }
            catch (OperationCanceledException)
            {
                // Ignore cancellation during disconnect
            }
            catch (Exception ex)
            {
                AppendLog($"Błąd wysyłania komendy {label}: {ex.Message}");
            }
        }

        private async void BtnUp_Click(object? sender, EventArgs e)
            => await SendCommandAsync(RollerShutterRegisters.CmdOpen, "GÓRA / OPEN");

        private async void BtnDown_Click(object? sender, EventArgs e)
            => await SendCommandAsync(RollerShutterRegisters.CmdClose, "DÓŁ / CLOSE");

        private async void BtnStop_Click(object? sender, EventArgs e)
            => await SendCommandAsync(RollerShutterRegisters.CmdStop, "STOP");

        private async void BtnCalibrate_Click(object? sender, EventArgs e)
            => await SendCommandAsync(RollerShutterRegisters.CmdCalibrate, "KALIBRACJA");

        private async void BtnSetPosition_Click(object? sender, EventArgs e)
        {
            var client = _client;
            var ct = _sessionCts?.Token ?? CancellationToken.None;
            if (client is null || !client.IsConnected) return;

            ushort target = (ushort)numTargetPos.Value;
            try
            {
                // Compatibility with older firmware that does not auto-clear HR 2 to 0xFFFF
                if (_lastObservedTargetReg == target)
                {
                    await client.WriteSingleRegisterAsync(SlaveAddress, RollerShutterRegisters.HrTargetPos, 255, ct);
                }

                await client.WriteSingleRegisterAsync(SlaveAddress, RollerShutterRegisters.HrTargetPos, target, ct);
                _lastObservedTargetReg = target;
                AppendLog($"Wysłano pozycję docelową: {target}% (HR 2 = {target}, Slave={SlaveAddress})");
                await PollOnceAsync();
            }
            catch (OperationCanceledException)
            {
                // Ignore cancellation during disconnect
            }
            catch (Exception ex)
            {
                AppendLog($"Błąd ustawiania pozycji: {ex.Message}");
            }
        }

        private async void BtnChangeAddress_Click(object? sender, EventArgs e)
        {
            var client = _client;
            var ct = _sessionCts?.Token ?? CancellationToken.None;
            if (client is null || !client.IsConnected) return;

            ushort newAddr = (ushort)numNewAddress.Value;
            if (newAddr == SlaveAddress)
            {
                AppendLog($"Adres {newAddr} jest już ustawiony.");
                return;
            }

            var result = MessageBox.Show(
                this,
                $"Zmienić adres Modbus urządzenia ze {SlaveAddress} na {newAddr}?\nUrządzenie zapisze adres w EEPROM i zrestartuje się.",
                "Zmiana adresu Modbus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                await client.WriteSingleRegisterAsync(SlaveAddress, RollerShutterRegisters.HrAddress, newAddr, ct);
                AppendLog($"Zapisano nowy adres: {newAddr} (HR 4). Przełączam adres Slave na {newAddr} po restarcie urządzenia.");
                numSlaveAddress.Value = newAddr;
            }
            catch (OperationCanceledException)
            {
                // Ignore cancellation during disconnect
            }
            catch (Exception ex)
            {
                AppendLog($"Błąd zmiany adresu: {ex.Message}");
            }
        }

        private void BtnClearLog_Click(object? sender, EventArgs e)
        {
            txtLog.Clear();
        }

        private void AppendLog(string message)
        {
            if (IsDisposed) return;

            string line = $"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}";
            if (txtLog.TextLength > 30000)
            {
                txtLog.Text = txtLog.Text[^15000..];
            }
            txtLog.AppendText(line);
        }
    }
}
