using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Text;

namespace TemperatureMonitor
{
    /// <summary>
    /// Maneja el puerto serial: conectar, desconectar y separar los datos en lineas.
    /// Los eventos se disparan en un hilo secundario; el formulario debe pasar al hilo de la UI.
    /// </summary>
    public class SerialCommunication : IDisposable
    {
        private const int MaxBufferLength = 1024;

        private readonly StringBuilder buffer = new StringBuilder();
        private readonly object bufferLock = new object();
        private SerialPort port;

        public event EventHandler<string> LineReceived;
        public event EventHandler<string> ErrorOccurred;

        public SerialCommunication()
        {
            PortName = string.Empty;
        }

        public string PortName { get; private set; }
        public int BaudRate { get; private set; }
        public bool IsOpen { get { return port != null && port.IsOpen; } }

        public static string[] GetAvailablePorts()
        {
            string[] names = SerialPort.GetPortNames();
            Array.Sort(names, StringComparer.OrdinalIgnoreCase);
            return names;
        }

        /// <summary>Abre el puerto en 8N1. Lanza la excepcion original si falla.</summary>
        public void Connect(string portName, int baudRate)
        {
            if (string.IsNullOrWhiteSpace(portName))
                throw new ArgumentException("Select a COM port first.");
            if (baudRate <= 0)
                throw new ArgumentException("Select a valid baud rate.");

            Disconnect();

            var newPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
            newPort.Encoding = Encoding.ASCII;
            newPort.ReadTimeout = 500;
            newPort.DataReceived += Port_DataReceived;
            newPort.ErrorReceived += Port_ErrorReceived;

            try
            {
                newPort.Open();
                newPort.DiscardInBuffer();
            }
            catch
            {
                newPort.DataReceived -= Port_DataReceived;
                newPort.ErrorReceived -= Port_ErrorReceived;
                newPort.Dispose();
                throw;
            }

            lock (bufferLock) buffer.Clear();
            port = newPort;
            PortName = portName;
            BaudRate = baudRate;
        }

        public void Disconnect()
        {
            SerialPort oldPort = port;
            port = null;
            if (oldPort == null) return;

            oldPort.DataReceived -= Port_DataReceived;
            oldPort.ErrorReceived -= Port_ErrorReceived;
            try
            {
                if (oldPort.IsOpen) oldPort.Close();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException)
            {
                // El dispositivo ya no existe; no hay nada que cerrar
            }
            finally
            {
                oldPort.Dispose();
            }
            lock (bufferLock) buffer.Clear();
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            var current = sender as SerialPort;
            if (current == null || !current.IsOpen) return;

            string chunk;
            try
            {
                chunk = current.ReadExisting();
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidOperationException ||
                                       ex is TimeoutException || ex is UnauthorizedAccessException)
            {
                OnError("Serial read failed: " + ex.Message);
                return;
            }

            var lines = new List<string>();
            lock (bufferLock)
            {
                buffer.Append(chunk);
                string pending = buffer.ToString();
                int newline;
                while ((newline = pending.IndexOf('\n')) >= 0)
                {
                    lines.Add(pending.Substring(0, newline).TrimEnd('\r'));
                    pending = pending.Substring(newline + 1);
                }
                buffer.Clear();
                // Si llega basura sin saltos de linea, se descarta
                if (pending.Length < MaxBufferLength) buffer.Append(pending);
            }

            EventHandler<string> handler = LineReceived;
            if (handler == null) return;
            foreach (string line in lines) handler(this, line);
        }

        private void Port_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            // Errores de trama o desborde: la linea afectada se rechaza al validarla
            if (e.EventType == SerialError.Overrun || e.EventType == SerialError.RXOver)
                OnError("Serial buffer overrun. Some data was lost.");
        }

        private void OnError(string message)
        {
            EventHandler<string> handler = ErrorOccurred;
            if (handler != null) handler(this, message);
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
