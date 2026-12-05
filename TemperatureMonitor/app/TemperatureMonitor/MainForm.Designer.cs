namespace TemperatureMonitor
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.cmbPort = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cmbBaud = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.grpAcquisition = new System.Windows.Forms.GroupBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.plotPanel = new TemperatureMonitor.PlotPanel();
            this.grpReadings = new System.Windows.Forms.GroupBox();
            this.lblTemperatureCaption = new System.Windows.Forms.Label();
            this.lblTemperature = new System.Windows.Forms.Label();
            this.lblAdc = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblMinMax = new System.Windows.Forms.Label();
            this.lblRate = new System.Windows.Forms.Label();
            this.lblSampleRate = new System.Windows.Forms.Label();
            this.lblSamples = new System.Windows.Forms.Label();
            this.lblLost = new System.Windows.Forms.Label();
            this.lblInvalid = new System.Windows.Forms.Label();
            this.lblAlarm = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tmrWatchdog = new System.Windows.Forms.Timer(this.components);
            this.grpConnection.SuspendLayout();
            this.grpAcquisition.SuspendLayout();
            this.grpReadings.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // grpConnection
            //
            this.grpConnection.Controls.Add(this.lblPort);
            this.grpConnection.Controls.Add(this.cmbPort);
            this.grpConnection.Controls.Add(this.btnRefresh);
            this.grpConnection.Controls.Add(this.lblBaud);
            this.grpConnection.Controls.Add(this.cmbBaud);
            this.grpConnection.Controls.Add(this.btnConnect);
            this.grpConnection.Location = new System.Drawing.Point(12, 8);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(500, 64);
            this.grpConnection.TabIndex = 0;
            this.grpConnection.TabStop = false;
            this.grpConnection.Text = "Serial connection";
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(12, 28);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(32, 15);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "Port:";
            //
            // cmbPort
            //
            this.cmbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPort.Location = new System.Drawing.Point(50, 24);
            this.cmbPort.Name = "cmbPort";
            this.cmbPort.Size = new System.Drawing.Size(90, 23);
            this.cmbPort.TabIndex = 1;
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(146, 23);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 25);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblBaud
            //
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(234, 28);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(60, 15);
            this.lblBaud.TabIndex = 3;
            this.lblBaud.Text = "Baud rate:";
            //
            // cmbBaud
            //
            this.cmbBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaud.Location = new System.Drawing.Point(300, 24);
            this.cmbBaud.Name = "cmbBaud";
            this.cmbBaud.Size = new System.Drawing.Size(86, 23);
            this.cmbBaud.TabIndex = 4;
            //
            // btnConnect
            //
            this.btnConnect.Location = new System.Drawing.Point(396, 23);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(92, 25);
            this.btnConnect.TabIndex = 5;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // grpAcquisition
            //
            this.grpAcquisition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAcquisition.Controls.Add(this.btnStart);
            this.grpAcquisition.Controls.Add(this.btnStop);
            this.grpAcquisition.Controls.Add(this.btnClear);
            this.grpAcquisition.Controls.Add(this.btnExport);
            this.grpAcquisition.Location = new System.Drawing.Point(524, 8);
            this.grpAcquisition.Name = "grpAcquisition";
            this.grpAcquisition.Size = new System.Drawing.Size(464, 64);
            this.grpAcquisition.TabIndex = 1;
            this.grpAcquisition.TabStop = false;
            this.grpAcquisition.Text = "Acquisition";
            //
            // btnStart
            //
            this.btnStart.Location = new System.Drawing.Point(12, 23);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(100, 25);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // btnStop
            //
            this.btnStop.Location = new System.Drawing.Point(118, 23);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(100, 25);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(224, 23);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 25);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Clear graph";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnExport
            //
            this.btnExport.Location = new System.Drawing.Point(330, 23);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 25);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // plotPanel
            //
            this.plotPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.plotPanel.BackColor = System.Drawing.Color.White;
            this.plotPanel.Location = new System.Drawing.Point(12, 82);
            this.plotPanel.Name = "plotPanel";
            this.plotPanel.Size = new System.Drawing.Size(700, 530);
            this.plotPanel.TabIndex = 2;
            //
            // grpReadings
            //
            this.grpReadings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpReadings.Controls.Add(this.lblTemperatureCaption);
            this.grpReadings.Controls.Add(this.lblTemperature);
            this.grpReadings.Controls.Add(this.lblAdc);
            this.grpReadings.Controls.Add(this.lblAverage);
            this.grpReadings.Controls.Add(this.lblMinMax);
            this.grpReadings.Controls.Add(this.lblRate);
            this.grpReadings.Controls.Add(this.lblSampleRate);
            this.grpReadings.Controls.Add(this.lblSamples);
            this.grpReadings.Controls.Add(this.lblLost);
            this.grpReadings.Controls.Add(this.lblInvalid);
            this.grpReadings.Controls.Add(this.lblAlarm);
            this.grpReadings.Location = new System.Drawing.Point(724, 82);
            this.grpReadings.Name = "grpReadings";
            this.grpReadings.Size = new System.Drawing.Size(264, 530);
            this.grpReadings.TabIndex = 3;
            this.grpReadings.TabStop = false;
            this.grpReadings.Text = "Readings";
            //
            // lblTemperatureCaption
            //
            this.lblTemperatureCaption.AutoSize = true;
            this.lblTemperatureCaption.Location = new System.Drawing.Point(14, 26);
            this.lblTemperatureCaption.Name = "lblTemperatureCaption";
            this.lblTemperatureCaption.Size = new System.Drawing.Size(117, 15);
            this.lblTemperatureCaption.TabIndex = 0;
            this.lblTemperatureCaption.Text = "Current temperature";
            //
            // lblTemperature
            //
            this.lblTemperature.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTemperature.Location = new System.Drawing.Point(10, 44);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(244, 56);
            this.lblTemperature.TabIndex = 1;
            this.lblTemperature.Text = "-- °C";
            this.lblTemperature.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAdc
            //
            this.lblAdc.AutoSize = true;
            this.lblAdc.Location = new System.Drawing.Point(14, 108);
            this.lblAdc.Name = "lblAdc";
            this.lblAdc.Size = new System.Drawing.Size(80, 15);
            this.lblAdc.TabIndex = 2;
            this.lblAdc.Text = "ADC value: --";
            //
            // lblAverage
            //
            this.lblAverage.AutoSize = true;
            this.lblAverage.Location = new System.Drawing.Point(14, 140);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(130, 15);
            this.lblAverage.TabIndex = 3;
            this.lblAverage.Text = "Average (10 s): -- °C";
            //
            // lblMinMax
            //
            this.lblMinMax.AutoSize = true;
            this.lblMinMax.Location = new System.Drawing.Point(14, 166);
            this.lblMinMax.Name = "lblMinMax";
            this.lblMinMax.Size = new System.Drawing.Size(140, 15);
            this.lblMinMax.TabIndex = 4;
            this.lblMinMax.Text = "Min / Max (60 s): -- °C";
            //
            // lblRate
            //
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(14, 192);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(150, 15);
            this.lblRate.TabIndex = 5;
            this.lblRate.Text = "Rate of change: -- °C/min";
            //
            // lblSampleRate
            //
            this.lblSampleRate.AutoSize = true;
            this.lblSampleRate.Location = new System.Drawing.Point(14, 226);
            this.lblSampleRate.Name = "lblSampleRate";
            this.lblSampleRate.Size = new System.Drawing.Size(125, 15);
            this.lblSampleRate.TabIndex = 6;
            this.lblSampleRate.Text = "Sampling rate: -- Hz";
            //
            // lblSamples
            //
            this.lblSamples.AutoSize = true;
            this.lblSamples.Location = new System.Drawing.Point(14, 252);
            this.lblSamples.Name = "lblSamples";
            this.lblSamples.Size = new System.Drawing.Size(65, 15);
            this.lblSamples.TabIndex = 7;
            this.lblSamples.Text = "Samples: 0";
            //
            // lblLost
            //
            this.lblLost.AutoSize = true;
            this.lblLost.Location = new System.Drawing.Point(14, 278);
            this.lblLost.Name = "lblLost";
            this.lblLost.Size = new System.Drawing.Size(85, 15);
            this.lblLost.TabIndex = 8;
            this.lblLost.Text = "Lost frames: 0";
            //
            // lblInvalid
            //
            this.lblInvalid.AutoSize = true;
            this.lblInvalid.Location = new System.Drawing.Point(14, 304);
            this.lblInvalid.Name = "lblInvalid";
            this.lblInvalid.Size = new System.Drawing.Size(98, 15);
            this.lblInvalid.TabIndex = 9;
            this.lblInvalid.Text = "Invalid frames: 0";
            //
            // lblAlarm
            //
            this.lblAlarm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAlarm.Location = new System.Drawing.Point(10, 340);
            this.lblAlarm.Name = "lblAlarm";
            this.lblAlarm.Size = new System.Drawing.Size(244, 56);
            this.lblAlarm.TabIndex = 10;
            this.lblAlarm.Text = "Normal range";
            this.lblAlarm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 620);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(79, 17);
            this.lblStatus.Text = "Disconnected";
            //
            // tmrWatchdog
            //
            this.tmrWatchdog.Interval = 1000;
            this.tmrWatchdog.Tick += new System.EventHandler(this.tmrWatchdog_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 642);
            this.Controls.Add(this.grpConnection);
            this.Controls.Add(this.grpAcquisition);
            this.Controls.Add(this.plotPanel);
            this.Controls.Add(this.grpReadings);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(920, 560);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Temperature Monitor - PIC16F877A";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            this.grpAcquisition.ResumeLayout(false);
            this.grpReadings.ResumeLayout(false);
            this.grpReadings.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.ComboBox cmbBaud;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.GroupBox grpAcquisition;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExport;
        private TemperatureMonitor.PlotPanel plotPanel;
        private System.Windows.Forms.GroupBox grpReadings;
        private System.Windows.Forms.Label lblTemperatureCaption;
        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.Label lblAdc;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblMinMax;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Label lblSampleRate;
        private System.Windows.Forms.Label lblSamples;
        private System.Windows.Forms.Label lblLost;
        private System.Windows.Forms.Label lblInvalid;
        private System.Windows.Forms.Label lblAlarm;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.Timer tmrWatchdog;
    }
}
