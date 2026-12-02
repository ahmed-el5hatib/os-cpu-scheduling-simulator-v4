using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SchedulerSim.Core;

namespace SchedulerSim.App
{
    // A panel that draws the Gantt chart: one colored box per slice, with the time under each boundary.
    public class GanttPanel : Panel
    {
        private List<GanttSlice> slices = new List<GanttSlice>();

        private const int PixelsPerTimeUnit = 30;   // width of one time unit
        private const int BoxTop = 20;
        private const int BoxHeight = 50;
        private const int LeftMargin = 15;

        public GanttPanel()
        {
            AutoScroll = true;          // scroll bar appears if the chart is wider than the window
            DoubleBuffered = true;      // no flicker
            BackColor = Theme.Panel;
        }

        // Called by the form after a simulation to show a new chart.
        public void ShowChart(List<GanttSlice> newSlices)
        {
            slices = newSlices;
            int lastTime = slices.Count > 0 ? slices[slices.Count - 1].End : 0;
            AutoScrollMinSize = new Size(LeftMargin * 2 + lastTime * PixelsPerTimeUnit, 0);
            Invalidate();
        }

        private static readonly Brush darkText = new SolidBrush(Theme.Text);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TranslateTransform(AutoScrollPosition.X, 0);   // follow the horizontal scroll bar

            foreach (GanttSlice s in slices)
            {
                int x = LeftMargin + s.Start * PixelsPerTimeUnit;
                int width = (s.End - s.Start) * PixelsPerTimeUnit;
                Rectangle box = new Rectangle(x, BoxTop, width, BoxHeight);

                // Idle time is gray, every process gets its own color.
                Color color = s.Pid == "Idle" ? Color.FromArgb(200, 194, 220) : ColorFor(s.Pid);
                using (Brush brush = new SolidBrush(color))
                    g.FillRectangle(brush, box);
                using (Pen border = new Pen(Theme.Background, 2))
                    g.DrawRectangle(border, box);

                // Process name in the middle of the box.
                StringFormat center = new StringFormat();
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;
                using (Brush textBrush = new SolidBrush(s.Pid == "Idle" ? Theme.MutedText : Color.Black))
                    g.DrawString(s.Pid, Font, textBrush, box, center);

                // Start time under the left edge of the box.
                g.DrawString(s.Start.ToString(), Font, darkText, x - 4, BoxTop + BoxHeight + 4);
            }

            // End time of the last slice.
            if (slices.Count > 0)
            {
                GanttSlice last = slices[slices.Count - 1];
                g.DrawString(last.End.ToString(), Font, darkText,
                             LeftMargin + last.End * PixelsPerTimeUnit - 4, BoxTop + BoxHeight + 4);
            }
        }

        // Gives each PID a fixed color, so the same process has the same color everywhere.
        private static Color ColorFor(string pid)
        {
            Color[] palette = {
                Color.FromArgb(167, 139, 250), Color.FromArgb(244, 143, 177), Color.FromArgb(129, 212, 250),
                Color.FromArgb(165, 214, 167), Color.FromArgb(255, 204, 128), Color.FromArgb(206, 147, 216),
                Color.FromArgb(128, 203, 196), Color.FromArgb(240, 230, 140)
            };
            int hash = 0;
            foreach (char c in pid) hash += c;
            return palette[hash % palette.Length];
        }
    }
}
