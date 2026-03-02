using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls.Styled
{
    public partial class RoundedCheckBox : CheckBox
    {
        private int cornerRadius = 12;
        private Color checkedColor = Color.MediumSlateBlue;
        private Color uncheckedColor = Color.LightGray;
        private Color checkmarkColor = Color.White;
        private int borderSize = 1;
        private Color borderColor = Color.Gray;

        [Category("Appearance")]
        [DefaultValue(12)]
        public int CornerRadius
        {
            get => cornerRadius;
            set { cornerRadius = value; Invalidate(); }
        }

        [Category("Appearance")]
        [DefaultValue(typeof(Color), "MediumSlateBlue")]
        public Color CheckedColor
        {
            get => checkedColor;
            set { checkedColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        [DefaultValue(typeof(Color), "LightGray")]
        public Color UncheckedColor
        {
            get => uncheckedColor;
            set { uncheckedColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        [DefaultValue(typeof(Color), "White")]
        public Color CheckmarkColor
        {
            get => checkmarkColor;
            set { checkmarkColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        [DefaultValue(1)]
        public int BorderSize
        {
            get => borderSize;
            set { borderSize = value; Invalidate(); }
        }

        [Category("Appearance")]
        [DefaultValue(typeof(Color), "Gray")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }


        public RoundedCheckBox()
        {
            AutoSize = false;
            Size = new Size(24, 24);
            MinimumSize = new Size(20, 20);
            FlatStyle = FlatStyle.Flat;
            Appearance = Appearance.Button;
            TextAlign = ContentAlignment.MiddleRight;
            TextImageRelation = TextImageRelation.ImageBeforeText;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle boxRect = new Rectangle(0, 0, Height - 1, Height - 1);
            GraphicsPath boxPath = GetRoundedRectPath(boxRect, cornerRadius);

            using (SolidBrush backgroundBrush = new SolidBrush(Checked ? CheckedColor : UncheckedColor))
            using (Pen borderPen = new Pen(BorderColor, BorderSize))
            {
                pevent.Graphics.FillPath(backgroundBrush, boxPath);
                if (BorderSize > 0)
                    pevent.Graphics.DrawPath(borderPen, boxPath);
            }

            if (Checked)
            {
                float padding = 6f;
                PointF p1 = new PointF(boxRect.X + padding, boxRect.Y + boxRect.Height / 2);
                PointF p2 = new PointF(boxRect.X + boxRect.Width / 2.5f, boxRect.Bottom - padding);
                PointF p3 = new PointF(boxRect.Right - padding, boxRect.Y + padding);

                using (Pen checkPen = new Pen(CheckmarkColor, 2f))
                {
                    checkPen.StartCap = LineCap.Round;
                    checkPen.EndCap = LineCap.Round;
                    pevent.Graphics.DrawLines(checkPen, new[] { p1, p2, p3 });
                }
            }

            // Draw text (if any)
            TextRenderer.DrawText(
                pevent.Graphics,
                Text,
                Font,
                new Rectangle(Height + 2, 0, Width - Height - 2, Height),
                ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            if (radius == 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }
    }
}
