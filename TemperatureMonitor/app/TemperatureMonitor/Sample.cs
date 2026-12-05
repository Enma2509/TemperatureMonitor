using System;

namespace TemperatureMonitor
{
    /// <summary>Una muestra de temperatura ya validada y convertida.</summary>
    public class Sample
    {
        public Sample(int index, int adcValue, double temperatureC, DateTime timestamp, double elapsedSeconds)
        {
            Index = index;
            AdcValue = adcValue;
            TemperatureC = temperatureC;
            Timestamp = timestamp;
            ElapsedSeconds = elapsedSeconds;
        }

        public int Index { get; private set; }            // indice enviado por el PIC
        public int AdcValue { get; private set; }         // 0 a 1023
        public double TemperatureC { get; private set; }  // grados Celsius
        public DateTime Timestamp { get; private set; }   // hora de recepcion en la PC
        public double ElapsedSeconds { get; private set; } // segundos desde la primera muestra
    }
}
