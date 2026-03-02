using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls.Styled
{
    public class RoundedPanel : Panel
    {
        [Category("Layout"), DefaultValue(20)]
        public int CornerRadius { get; set; } = 20;

        [Category("Appearance"), DefaultValue(30)]
        public int ShadowSize { get; set; } = 30;

        [Category("Appearance"), DefaultValue(0.5f)]
        public float ShadowOpacity { get; set; } = 0.5f;

        [Category("Appearance"), DefaultValue(0.8f)]
        public float ShadowBlur { get; set; } = 0.8f;

        private bool shadowEnabled = true;
        [Category("Appearance"), DefaultValue(true)]
        public bool ShadowEnabled
        {
            get => shadowEnabled;
            set { shadowEnabled = value; Invalidate(); }
        }

        private ShadowSides shadowSides = ShadowSides.All;
        [Category("Appearance"), DefaultValue(ShadowSides.All)]
        public ShadowSides ShadowSides
        {
            get => shadowSides;
            set { shadowSides = value; Invalidate(); }
        }

        // Border Properties
        [Category("Appearance"), DefaultValue(false)]
        public bool BorderEnabled { get; set; } = false;

        [Category("Appearance"), DefaultValue(typeof(Color), "Black")]
        public Color BorderColor { get; set; } = Color.Black;

        [Category("Appearance"), DefaultValue(1)]
        public int BorderSize { get; set; } = 1;

        [Category("Appearance"), DefaultValue(typeof(Color), "Red")]
        public Color BorderHoverColor { get; set; } = Color.Red;

        private bool isHovered = false;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.None;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Parent != null)
            {
                e.Graphics.TranslateTransform(-Left, -Top);
                var args = new PaintEventArgs(e.Graphics, Parent.ClientRectangle);
                InvokePaintBackground(Parent, args);
                InvokePaint(Parent, args);
                e.Graphics.TranslateTransform(Left, Top);
            }
            else
            {
                base.OnPaintBackground(e);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Compute rectangle considering Padding
            Rectangle contentRect = new Rectangle(
                Padding.Left,
                Padding.Top,
                Width - Padding.Left - Padding.Right,
                Height - Padding.Top - Padding.Bottom);

            // Create rounded path based on adjusted rectangle
            GraphicsPath panelPath = CreateRoundedPath(contentRect, CornerRadius);

            // Draw shadow if enabled
            if (ShadowEnabled)
            {
                using (GraphicsPath shadowPath = (GraphicsPath)panelPath.Clone())
                {
                    using (Matrix m = new Matrix())
                    {
                        m.Translate(ShadowSize, ShadowSize); // Offset shadow
                        shadowPath.Transform(m);
                    }

                    using (PathGradientBrush pgb = new PathGradientBrush(shadowPath))
                    {
                        pgb.CenterColor = Color.FromArgb((int)(ShadowOpacity * 255), Color.Black);
                        pgb.SurroundColors = new Color[] { Color.FromArgb(0, Color.Black) };
                        pgb.FocusScales = new PointF(1 - ShadowBlur, 1 - ShadowBlur);
                        g.FillPath(pgb, shadowPath);
                    }
                }
            }

            // Draw panel background
            using (SolidBrush panelBrush = new SolidBrush(BackColor))
            {
                g.FillPath(panelBrush, panelPath);
            }

            // Draw border if enabled
            if (BorderEnabled)
            {
                Color effectiveBorderColor = isHovered ? BorderHoverColor : BorderColor;
                using (Pen borderPen = new Pen(effectiveBorderColor, BorderSize))
                {
                    g.DrawPath(borderPen, panelPath);
                }
            }
        }

        private GraphicsPath CreateRoundedPath(Rectangle r, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(r.X, r.Y, diameter, diameter, 180, 90);
            path.AddArc(r.Right - diameter, r.Y, diameter, diameter, 270, 90);
            path.AddArc(r.Right - diameter, r.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(r.X, r.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
