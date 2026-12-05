using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace TemperatureMonitor
{
    /// <summary>Grafica en tiempo real de los ultimos segundos de temperatura.</summary>
    public class PlotPanel : Control
    {
        private const int MarginLeft = 56;
        private const int MarginRight = 18;
        private const int MarginTop = 22;
        private const int MarginBottom = 44;

        private IReadOnlyList<Sample> samples;

        public PlotPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            WindowSeconds = 60.0;
            LowLimit = 20.0;
            HighLimit = 24.0;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyList<Sample> Samples
        {
            get { return samples; }
            set { samples = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double WindowSeconds { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double LowLimit { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double HighLimit { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            var plot = new Rectangle(MarginLeft, MarginTop,
                Math.Max(20, Width - MarginLeft - MarginRight),
                Math.Max(20, Height - MarginTop - MarginBottom));

            using (var font = new Font("Segoe UI", 9f))
            using (var textBrush = new SolidBrush(Color.FromArgb(70, 76, 78)))
            using (var gridPen = new Pen(Color.FromArgb(226, 230, 228)))
            using (var axisPen = new Pen(Color.FromArgb(150, 156, 158)))
            {
                if (samples == null || samples.Count == 0)
                {
                    g.DrawRectangle(axisPen, plot);
                    const string empty = "No data yet. Connect to the PIC and press Start.";
                    SizeF size = g.MeasureString(empty, font);
                    g.DrawString(empty, font, textBrush,
                        plot.Left + (plot.Width - size.Width) / 2, plot.Top + (plot.Height - size.Height) / 2);
                    return;
                }

                // Ventana de tiempo visible
                double tEnd = samples[samples.Count - 1].ElapsedSeconds;
                double tStart = tEnd - WindowSeconds;
                if (tStart < 0)
                {
                    tStart = 0;
                    tEnd = WindowSeconds;
                }

                int first = samples.Count - 1;
                while (first > 0 && samples[first - 1].ElapsedSeconds >= tStart) first--;

                // Escala vertical con al menos 2 grados de rango
                double vMin = double.MaxValue, vMax = double.MinValue;
                for (int i = first; i < samples.Count; i++)
                {
                    vMin = Math.Min(vMin, samples[i].TemperatureC);
                    vMax = Math.Max(vMax, samples[i].TemperatureC);
                }
                double mid = (vMin + vMax) / 2;
                double span = Math.Max(2.0, (vMax - vMin) * 1.2);
                double step = NiceStep(span / 5);
                double yMin = Math.Floor((mid - span / 2) / step) * step;
                double yMax = Math.Ceiling((mid + span / 2) / step) * step;

                Func<double, float> toX = t => plot.Left + (float)((t - tStart) / (tEnd - tStart) * plot.Width);
                Func<double, float> toY = v => plot.Bottom - (float)((v - yMin) / (yMax - yMin) * plot.Height);

                // Franja del rango normal
                float bandTop = Math.Max(plot.Top, toY(HighLimit));
                float bandBottom = Math.Min(plot.Bottom, toY(LowLimit));
                if (bandBottom > bandTop)
                {
                    using (var bandBrush = new SolidBrush(Color.FromArgb(232, 245, 236)))
                        g.FillRectangle(bandBrush, plot.Left, bandTop, plot.Width, bandBottom - bandTop);
                }

                // Rejilla horizontal y etiquetas de temperatura
                string yFormat = step < 1 ? "0.0" : "0";
                int ticks = (int)Math.Round((yMax - yMin) / step);
                for (int k = 0; k <= ticks; k++)
                {
                    double v = yMin + k * step;
                    float y = toY(v);
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    string label = v.ToString(yFormat, CultureInfo.InvariantCulture);
                    SizeF size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, plot.Left - size.Width - 4, y - size.Height / 2);
                }

                // Rejilla vertical cada 10 s
                double xStep = WindowSeconds >= 40 ? 10 : 5;
                for (double t = Math.Ceiling(tStart / xStep) * xStep; t <= tEnd + 1e-6; t += xStep)
                {
                    float x = toX(t);
                    g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
                    string label = t.ToString("0", CultureInfo.InvariantCulture);
                    SizeF size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, x - size.Width / 2, plot.Bottom + 4);
                }

                g.DrawRectangle(axisPen, plot);
                g.DrawString("°C", font, textBrush, 6, 2);
                const string xTitle = "Time (s)";
                SizeF xTitleSize = g.MeasureString(xTitle, font);
                g.DrawString(xTitle, font, textBrush, plot.Left + (plot.Width - xTitleSize.Width) / 2, plot.Bottom + 22);

                // Linea de la senal; se corta si hay una pausa mayor a 1 s
                g.SetClip(plot);
                using (var linePen = new Pen(Color.FromArgb(44, 103, 168), 2f))
                using (var dotBrush = new SolidBrush(Color.FromArgb(44, 103, 168)))
                {
                    var segment = new List<PointF>();
                    for (int i = first; i < samples.Count; i++)
                    {
                        if (segment.Count > 0 && samples[i].ElapsedSeconds - samples[i - 1].ElapsedSeconds > 1.0)
                        {
                            DrawSegment(g, linePen, dotBrush, segment);
                            segment.Clear();
                        }
                        segment.Add(new PointF(toX(samples[i].ElapsedSeconds), toY(samples[i].TemperatureC)));
                    }
                    DrawSegment(g, linePen, dotBrush, segment);

                    PointF lastPoint = segment[segment.Count - 1];
                    g.FillEllipse(dotBrush, lastPoint.X - 4, lastPoint.Y - 4, 8, 8);
                }
                g.ResetClip();
            }
        }

        private static void DrawSegment(Graphics g, Pen pen, Brush brush, List<PointF> points)
        {
            if (points.Count >= 2) g.DrawLines(pen, points.ToArray());
            else if (points.Count == 1) g.FillEllipse(brush, points[0].X - 2, points[0].Y - 2, 4, 4);
        }

        private static double NiceStep(double rawStep)
        {
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(rawStep)));
            double fraction = rawStep / magnitude;
            double nice = fraction <= 1 ? 1 : fraction <= 2 ? 2 : fraction <= 5 ? 5 : 10;
            return nice * magnitude;
        }
    }
}
