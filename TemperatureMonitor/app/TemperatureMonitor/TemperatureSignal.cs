using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace TemperatureMonitor
{
    /// <summary>
    /// Senal de temperatura: valida tramas "indice,adc", convierte a grados Celsius,
    /// guarda las muestras y calcula los parametros derivados.
    /// </summary>
    public class TemperatureSignal
    {
        public const int AdcMax = 1023;
        private const int AdcSteps = 1024;
        private const int IndexModulo = 65536;   // el indice del PIC es de 16 bits

        private readonly List<Sample> samples = new List<Sample>();
        private readonly double referenceVoltage;
        private readonly double sensorGainVoltsPerC;
        private int lastIndex = -1;
        private DateTime startTime;

        public TemperatureSignal(double referenceVoltage, double sensorGainVoltsPerC)
        {
            if (referenceVoltage <= 0) throw new ArgumentOutOfRangeException(nameof(referenceVoltage));
            if (sensorGainVoltsPerC <= 0) throw new ArgumentOutOfRangeException(nameof(sensorGainVoltsPerC));

            this.referenceVoltage = referenceVoltage;
            this.sensorGainVoltsPerC = sensorGainVoltsPerC;
            LowLimitC = 20.0;
            HighLimitC = 24.0;
            Samples = new ReadOnlyCollection<Sample>(samples);
        }

        public IReadOnlyList<Sample> Samples { get; private set; }
        public int Count { get { return samples.Count; } }
        public Sample Last { get { return samples.Count > 0 ? samples[samples.Count - 1] : null; } }

        public double LowLimitC { get; set; }
        public double HighLimitC { get; set; }

        public int InvalidFrames { get; private set; }
        public int LostFrames { get; private set; }

        public double AdcToCelsius(int adcValue)
        {
            double volts = adcValue * referenceVoltage / AdcSteps;
            return volts / sensorGainVoltsPerC;
        }

        public bool IsOutOfRange(double temperatureC)
        {
            return temperatureC < LowLimitC || temperatureC > HighLimitC;
        }

        /// <summary>Revisa que la trama tenga dos enteros validos.</summary>
        public static bool TryParseFrame(string line, out int index, out int adcValue)
        {
            index = 0;
            adcValue = 0;
            if (string.IsNullOrWhiteSpace(line)) return false;

            string[] parts = line.Trim().Split(',');
            if (parts.Length != 2) return false;

            if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out index)) return false;
            if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out adcValue)) return false;

            return index < IndexModulo && adcValue <= AdcMax;
        }

        /// <summary>Agrega una trama. Devuelve null si la trama es invalida.</summary>
        public Sample AddFrame(string line, DateTime receivedAt)
        {
            int index;
            int adcValue;
            if (!TryParseFrame(line, out index, out adcValue))
            {
                InvalidFrames++;
                return null;
            }

            // Tramas perdidas: saltos en el indice (un reinicio del PIC no se cuenta)
            if (lastIndex >= 0)
            {
                int expected = (lastIndex + 1) % IndexModulo;
                int gap = (index - expected + IndexModulo) % IndexModulo;
                if (gap > 0 && gap < 1000) LostFrames += gap;
            }
            lastIndex = index;

            if (samples.Count == 0) startTime = receivedAt;

            var sample = new Sample(index, adcValue, AdcToCelsius(adcValue), receivedAt,
                (receivedAt - startTime).TotalSeconds);
            samples.Add(sample);
            return sample;
        }

        /// <summary>Se llama al reanudar la adquisicion para no contar la pausa como perdida.</summary>
        public void ResetSequence()
        {
            lastIndex = -1;
        }

        public void Clear()
        {
            samples.Clear();
            lastIndex = -1;
            InvalidFrames = 0;
            LostFrames = 0;
        }

        public double GetAverage(double windowSeconds)
        {
            int first = FirstIndexInWindow(windowSeconds);
            if (first < 0) return double.NaN;
            double sum = 0;
            for (int i = first; i < samples.Count; i++) sum += samples[i].TemperatureC;
            return sum / (samples.Count - first);
        }

        public double GetMinimum(double windowSeconds)
        {
            int first = FirstIndexInWindow(windowSeconds);
            if (first < 0) return double.NaN;
            double min = double.MaxValue;
            for (int i = first; i < samples.Count; i++) min = Math.Min(min, samples[i].TemperatureC);
            return min;
        }

        public double GetMaximum(double windowSeconds)
        {
            int first = FirstIndexInWindow(windowSeconds);
            if (first < 0) return double.NaN;
            double max = double.MinValue;
            for (int i = first; i < samples.Count; i++) max = Math.Max(max, samples[i].TemperatureC);
            return max;
        }

        /// <summary>Pendiente por minimos cuadrados, en grados por minuto.</summary>
        public double GetRateCPerMinute(double windowSeconds)
        {
            int first = FirstIndexInWindow(windowSeconds);
            if (first < 0) return double.NaN;
            int n = samples.Count - first;
            if (n < 3) return double.NaN;

            double meanT = 0, meanV = 0;
            for (int i = first; i < samples.Count; i++)
            {
                meanT += samples[i].ElapsedSeconds;
                meanV += samples[i].TemperatureC;
            }
            meanT /= n;
            meanV /= n;

            double sxy = 0, sxx = 0;
            for (int i = first; i < samples.Count; i++)
            {
                double dt = samples[i].ElapsedSeconds - meanT;
                sxy += dt * (samples[i].TemperatureC - meanV);
                sxx += dt * dt;
            }
            if (sxx <= 0) return double.NaN;
            return sxy / sxx * 60.0;
        }

        /// <summary>Frecuencia de muestreo medida en la PC.</summary>
        public double GetSamplingRateHz(double windowSeconds)
        {
            int first = FirstIndexInWindow(windowSeconds);
            if (first < 0) return double.NaN;
            int n = samples.Count - first;
            double span = samples[samples.Count - 1].ElapsedSeconds - samples[first].ElapsedSeconds;
            if (n < 2 || span <= 0) return double.NaN;
            return (n - 1) / span;
        }

        private int FirstIndexInWindow(double windowSeconds)
        {
            if (samples.Count == 0) return -1;
            double limit = samples[samples.Count - 1].ElapsedSeconds - windowSeconds;
            int i = samples.Count - 1;
            while (i > 0 && samples[i - 1].ElapsedSeconds >= limit) i--;
            return i;
        }
    }
}
