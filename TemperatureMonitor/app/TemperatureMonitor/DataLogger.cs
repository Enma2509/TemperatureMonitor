using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace TemperatureMonitor
{
    /// <summary>Guarda las muestras en un archivo CSV.</summary>
    public class DataLogger
    {
        public const string Header = "sample_number,pic_index,timestamp,elapsed_s,adc_value,temperature_C";

        public DataLogger()
        {
            LastFilePath = string.Empty;
        }

        public string LastFilePath { get; private set; }

        public static string SuggestFileName()
        {
            return "temperature_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".csv";
        }

        /// <summary>Escribe el CSV y devuelve cuantas filas se guardaron. Lanza IOException si el archivo esta en uso.</summary>
        public int ExportCsv(string filePath, IReadOnlyList<Sample> samples)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Choose a file name.");
            if (samples == null || samples.Count == 0)
                throw new InvalidOperationException("There is no data to export.");

            using (var writer = new StreamWriter(filePath, false, new UTF8Encoding(false)))
            {
                writer.WriteLine(Header);
                for (int i = 0; i < samples.Count; i++)
                {
                    Sample s = samples[i];
                    writer.WriteLine(string.Format(CultureInfo.InvariantCulture,
                        "{0},{1},{2:yyyy-MM-dd HH:mm:ss.fff},{3:0.000},{4},{5:0.00}",
                        i + 1, s.Index, s.Timestamp, s.ElapsedSeconds, s.AdcValue, s.TemperatureC));
                }
            }

            LastFilePath = filePath;
            return samples.Count;
        }
    }
}
