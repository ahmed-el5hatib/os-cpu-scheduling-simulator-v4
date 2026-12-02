using System.Drawing;

namespace SchedulerSim.App
{
    // All the colors and fonts of the "Lavender" theme in ONE place.
    // (v1 = default light look, v2 = dark navy Midnight, v3 = warm Sunrise, v4 = soft purple Lavender.)
    // Change a value here and the whole window changes.
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(240, 235, 252);  // window (pale lavender)
        public static readonly Color Panel      = Color.FromArgb(252, 250, 255);  // tables, gantt area (near white)
        public static readonly Color PanelAlt   = Color.FromArgb(234, 227, 249);  // alternate table rows
        public static readonly Color Text       = Color.FromArgb(46, 33, 78);     // deep purple text
        public static readonly Color MutedText  = Color.FromArgb(120, 108, 150);
        public static readonly Color Accent     = Color.FromArgb(109, 63, 220);   // violet: Run button, highlights
        public static readonly Color Button     = Color.FromArgb(214, 202, 244);
        public static readonly Color Grid       = Color.FromArgb(208, 196, 238);

        public static readonly Font Normal = new Font("Segoe UI", 9.5f);
        public static readonly Font Bold   = new Font("Segoe UI Semibold", 10.5f);
        public static readonly Font Title  = new Font("Segoe UI Semibold", 15f);
    }
}
