using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls.Styled
{
    public class RoundedProgressBar : Control
    {
        public RoundedProgressBar()
        {
            // Enable custom painting
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            // Defaults (must match DefaultValue attributes)
            CornerRadius = 10;
            Value = 0;
            Maximum = 100;
            ProgressColor = Color.FromArgb(236, 121, 5);
            BackgroundColor = Color.LightGray;
            Height = 10;
        }

        [Category("Layout"), DefaultValue(10)]
        public int CornerRadius { get; set; }

        [Category("Behavior"), DefaultValue(0)]
        public int Value { get; set; }

        [Category("Behavior"), DefaultValue(100)]
        public int Maximum { get; set; }

        [Category("Appearance")]
        [Description("Color of the filled portion.")]
        [DefaultValue(typeof(Color), "Orange")]
        [TypeConverter(typeof(ColorConverter))]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ProgressColor { get; set; }

        [Category("Appearance")]
        [Description("Color of the background portion.")]
        [DefaultValue(typeof(Color), "LightGray")]
        [TypeConverter(typeof(ColorConverter))]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BackgroundColor { get; set; }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            // Clip the control to a rounded region
            using (var path = new GraphicsPath())
            {
                int r = Math.Min(CornerRadius, Height / 2);
                int d = r * 2;
                var bounds = new Rectangle(0, 0, Width, Height);

                path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
                path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
                path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                Region = new Region(path);
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw the full rounded background (no inflate)
            var bgRect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var bgBrush = new SolidBrush(BackgroundColor))
                g.FillRoundedRectangle(bgBrush, bgRect, CornerRadius);

            // Compute fill width safely
            int fillWidth = Maximum > 0
                ? (int)(bgRect.Width * (Value / (double)Maximum))
                : 0;
            fillWidth = Math.Max(0, Math.Min(bgRect.Width, fillWidth));

            // Draw the filled portion
            var fgRect = new Rectangle(bgRect.X, bgRect.Y, fillWidth, bgRect.Height);
            if (fgRect.Width > 0)
            {
                using (var fgBrush = new SolidBrush(ProgressColor))
                    g.FillRoundedRectangle(fgBrush, fgRect, CornerRadius);
            }
        }

        /// <summary>Increase the progress by the specified amount (default +1).</summary>
        public void Increment(int amount = 1)
        {
            Value = Math.Min(Maximum, Value + amount);
            Invalidate();
        }

        /// <summary>Reset progress back to zero.</summary>
        public void Reset()
        {
            Value = 0;
            Invalidate();
        }
    }

    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle bounds, int cornerRadius)
        {
            if (cornerRadius <= 0)
            {
                g.FillRectangle(brush, bounds);
                return;
            }

            int r = Math.Min(cornerRadius, Math.Min(bounds.Width, bounds.Height) / 2);
            int d = r * 2;

            using (var path = new GraphicsPath())
            {
                path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
                path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
                path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                g.FillPath(brush, path);
            }
        }
    }
}
