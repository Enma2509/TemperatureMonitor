using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace TemperatureMonitor
{
    public partial class MainForm : Form
    {
        // LM35: 10 mV/°C, ADC de 10 bits con Vref = 5 V
        private const double ReferenceVoltage = 5.0;
        private const double SensorGainVoltsPerC = 0.01;
        private const double AverageWindowS = 10.0;
        private const double MinMaxWindowS = 60.0;
        private const double SamplingWindowS = 5.0;
        private const double NoDataTimeoutS = 2.0;

        private static readonly Color OkColor = Color.FromArgb(43, 129, 80);
        private static readonly Color WarningColor = Color.FromArgb(161, 92, 7);
        private static readonly Color ErrorColor = Color.FromArgb(180, 47, 40);

        private readonly SerialCommunication serial;
        private readonly TemperatureSignal signal;
        private readonly DataLogger logger;

        private bool acquiring;
        private DateTime lastFrameTime = DateTime.MinValue;
        private bool noDataWarningShown;

        public MainForm()
        {
            InitializeComponent();

            serial = new SerialCommunication();
            signal = new TemperatureSignal(ReferenceVoltage, SensorGainVoltsPerC);
            logger = new DataLogger();

            serial.LineReceived += Serial_LineReceived;
            serial.ErrorOccurred += Serial_ErrorOccurred;
        }

        // ---------- Inicio y cierre ----------

        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            cmbBaud.SelectedItem = "9600";

            plotPanel.Samples = signal.Samples;
            plotPanel.LowLimit = signal.LowLimitC;
            plotPanel.HighLimit = signal.HighLimitC;

            RefreshPorts();
            ResetReadings();
            UpdateControls();
            tmrWatchdog.Start();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrWatchdog.Stop();
            acquiring = false;
            serial.LineReceived -= Serial_LineReceived;
            serial.ErrorOccurred -= Serial_ErrorOccurred;
            serial.Dispose();
        }

        // ---------- Conexion (RF01, RF02, RF03) ----------

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshPorts();
        }

        private void RefreshPorts()
        {
            string previous = cmbPort.SelectedItem as string;
            string[] ports = SerialCommunication.GetAvailablePorts();

            cmbPort.Items.Clear();
            cmbPort.Items.AddRange(ports);

            if (ports.Length == 0)
            {
                SetStatus("No COM ports found. Plug in the USB-UART adapter and press Refresh.", WarningColor);
            }
            else
            {
                int index = previous != null ? Array.IndexOf(ports, previous) : -1;
                cmbPort.SelectedIndex = index >= 0 ? index : 0;
                if (!serial.IsOpen) SetStatus("Disconnected. " + ports.Length + " port(s) available.", SystemColors.ControlText);
            }
            UpdateControls();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (serial.IsOpen)
            {
                acquiring = false;
                serial.Disconnect();
                SetStatus("Disconnected.", SystemColors.ControlText);
                UpdateControls();
                return;
            }

            try
            {
                int baud = int.Parse(cmbBaud.Text, CultureInfo.InvariantCulture);
                serial.Connect(cmbPort.Text, baud);
                lastFrameTime = DateTime.Now;
                noDataWarningShown = false;
                SetStatus("Connected to " + serial.PortName + " at " + baud + " baud (8N1). Press Start.", OkColor);
            }
            catch (UnauthorizedAccessException)
            {
                ShowError("The port " + cmbPort.Text + " is being used by another program (for example PuTTY). Close it and try again.");
            }
            catch (IOException ex)
            {
                ShowError("Could not open " + cmbPort.Text + ": " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
            catch (FormatException)
            {
                ShowError("Select a valid baud rate.");
            }
            UpdateControls();
        }

        // ---------- Recepcion de datos (RF04, RF05, RF06) ----------

        private void Serial_LineReceived(object sender, string line)
        {
            DateTime receivedAt = DateTime.Now;
            RunOnUiThread(() => ProcessLine(line, receivedAt));
        }

        private void ProcessLine(string line, DateTime receivedAt)
        {
            lastFrameTime = receivedAt;
            if (noDataWarningShown)
            {
                noDataWarningShown = false;
                SetStatus(acquiring ? "Acquiring from " + serial.PortName + "." : "Connected to " + serial.PortName + ".", OkColor);
            }

            if (!acquiring) return;

            Sample sample = signal.AddFrame(line, receivedAt);
            if (sample == null)
            {
                lblInvalid.Text = "Invalid frames: " + signal.InvalidFrames;
                return;
            }

            UpdateReadings(sample);
            plotPanel.Invalidate();
        }

        private void UpdateReadings(Sample sample)
        {
            lblTemperature.Text = Format(sample.TemperatureC, "0.0") + " °C";
            lblAdc.Text = "ADC value: " + sample.AdcValue + " / 1023";
            lblAverage.Text = "Average (10 s): " + Format(signal.GetAverage(AverageWindowS), "0.0") + " °C";
            lblMinMax.Text = "Min / Max (60 s): " + Format(signal.GetMinimum(MinMaxWindowS), "0.0") +
                             " / " + Format(signal.GetMaximum(MinMaxWindowS), "0.0") + " °C";
            lblRate.Text = "Rate of change: " + Format(signal.GetRateCPerMinute(AverageWindowS), "+0.00;-0.00;0.00") + " °C/min";
            lblSampleRate.Text = "Sampling rate: " + Format(signal.GetSamplingRateHz(SamplingWindowS), "0.0") + " Hz";
            lblSamples.Text = "Samples: " + signal.Count;
            lblLost.Text = "Lost frames: " + signal.LostFrames;
            lblInvalid.Text = "Invalid frames: " + signal.InvalidFrames;

            string range = Format(signal.LowLimitC, "0.0") + " to " + Format(signal.HighLimitC, "0.0") + " °C";
            if (signal.IsOutOfRange(sample.TemperatureC))
            {
                lblAlarm.Text = "Out of range\n(" + range + ")";
                lblAlarm.BackColor = Color.FromArgb(252, 232, 230);
                lblAlarm.ForeColor = ErrorColor;
            }
            else
            {
                lblAlarm.Text = "Within range\n(" + range + ")";
                lblAlarm.BackColor = Color.FromArgb(226, 241, 231);
                lblAlarm.ForeColor = OkColor;
            }
            UpdateControls();
        }

        private void ResetReadings()
        {
            lblTemperature.Text = "-- °C";
            lblAdc.Text = "ADC value: --";
            lblAverage.Text = "Average (10 s): -- °C";
            lblMinMax.Text = "Min / Max (60 s): -- °C";
            lblRate.Text = "Rate of change: -- °C/min";
            lblSampleRate.Text = "Sampling rate: -- Hz";
            lblSamples.Text = "Samples: 0";
            lblLost.Text = "Lost frames: 0";
            lblInvalid.Text = "Invalid frames: 0";
            lblAlarm.Text = "Normal range\n(" + Format(signal.LowLimitC, "0.0") + " to " + Format(signal.HighLimitC, "0.0") + " °C)";
            lblAlarm.BackColor = SystemColors.Control;
            lblAlarm.ForeColor = SystemColors.ControlText;
        }

        // ---------- Adquisicion (RF07, RF08) ----------

        private void btnStart_Click(object sender, EventArgs e)
        {
            acquiring = true;
            signal.ResetSequence();
            lastFrameTime = DateTime.Now;
            SetStatus("Acquiring from " + serial.PortName + ".", OkColor);
            UpdateControls();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            acquiring = false;
            SetStatus("Acquisition stopped. " + signal.Count + " samples kept.", SystemColors.ControlText);
            UpdateControls();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            signal.Clear();
            ResetReadings();
            plotPanel.Invalidate();
            UpdateControls();
        }

        // ---------- Exportar CSV (RF09) ----------

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = DataLogger.SuggestFileName();
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    int rows = logger.ExportCsv(dialog.FileName, signal.Samples);
                    SetStatus("Exported " + rows + " samples to " + Path.GetFileName(dialog.FileName) + ".", OkColor);
                }
                catch (IOException ex)
                {
                    ShowError("Could not write the file. Close it if it is open in Excel. Details: " + ex.Message);
                }
                catch (UnauthorizedAccessException)
                {
                    ShowError("You do not have permission to write in that folder. Choose another location.");
                }
                catch (InvalidOperationException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        // ---------- Errores de comunicacion (RF10) ----------

        private void Serial_ErrorOccurred(object sender, string message)
        {
            RunOnUiThread(() => SetStatus(message, WarningColor));
        }

        private void tmrWatchdog_Tick(object sender, EventArgs e)
        {
            if (!serial.IsOpen) return;

            // El adaptador fue desconectado
            if (Array.IndexOf(SerialCommunication.GetAvailablePorts(), serial.PortName) < 0)
            {
                HandleConnectionLost(serial.PortName + " is no longer available. The device was disconnected.");
                return;
            }

            // El puerto sigue abierto pero no llegan datos
            double silence = (DateTime.Now - lastFrameTime).TotalSeconds;
            if (acquiring && silence > NoDataTimeoutS)
            {
                noDataWarningShown = true;
                SetStatus("No data received for " + Format(silence, "0") + " s. Check the PIC power and the TX wire.", WarningColor);
            }
        }

        private void HandleConnectionLost(string message)
        {
            acquiring = false;
            serial.Disconnect();
            SetStatus(message, ErrorColor);
            RefreshPorts();
            SetStatus(message, ErrorColor);
            MessageBox.Show(this, message + "\n\nReconnect the device, press Refresh and then Connect.",
                "Connection lost", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ---------- Utilidades ----------

        private void UpdateControls()
        {
            bool open = serial.IsOpen;
            btnConnect.Text = open ? "Disconnect" : "Connect";
            btnConnect.Enabled = open || cmbPort.Items.Count > 0;
            cmbPort.Enabled = !open;
            cmbBaud.Enabled = !open;
            btnRefresh.Enabled = !open;
            btnStart.Enabled = open && !acquiring;
            btnStop.Enabled = acquiring;
            btnClear.Enabled = signal.Count > 0;
            btnExport.Enabled = signal.Count > 0;
        }

        private void SetStatus(string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }

        private void ShowError(string message)
        {
            SetStatus(message, ErrorColor);
            MessageBox.Show(this, message, "Temperature Monitor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void RunOnUiThread(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
                // El formulario se esta cerrando
            }
        }

        private static string Format(double value, string format)
        {
            return double.IsNaN(value) ? "--" : value.ToString(format, CultureInfo.InvariantCulture);
        }
    }
}
