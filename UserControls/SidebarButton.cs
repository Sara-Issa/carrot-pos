using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls
{
    // Custom Sidebar Button Control
    public partial class SidebarButton : UserControl
    {
        // Fields for storing icon, label text, hover state, and selection state
        private Image? _icon; // Stores the button's icon
        private string _label = ""; // Stores the button's label text
        private bool isHovered = false; // Tracks if the mouse is hovering over the button
        private bool isSelected = false; // Tracks if the button is selected

        // Colors for normal state, highlight (hover/selected), and background
        private static readonly Color NormalTextColor = Color.FromArgb(127, 127, 127);
        private static readonly Color HighlightTextColor = Color.FromArgb(236, 121, 5);
        private static readonly Color HighlightBackColor = Color.FromArgb(254, 240, 225);

        // Event triggered when the button is clicked
        public event EventHandler? Clicked;

        // Icon Property (Triggers repaint when updated)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image? Icon
        {
            get => _icon;
            set { _icon = value; Invalidate(); } // Invalidate() forces a redraw when the icon changes
        }

        // Label Property (Triggers repaint when updated)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Label
        {
            get => _label;
            set { _label = value; Invalidate(); } // Invalidate() forces a redraw when the text changes
        }

        // Selection State Property (Triggers repaint when updated)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsSelected
        {
            get => isSelected;
            set { isSelected = value; Invalidate(); } // Invalidate() forces a redraw when selection changes
        }

        // Constructor: Initializes default button properties
        public SidebarButton()
        {
            this.DoubleBuffered = true; // Prevents flickering when rendering the control
            this.Cursor = Cursors.Hand; // Sets cursor to hand when hovering over the button
            this.BackColor = Color.Transparent; // Transparent background
            this.Size = new Size(120, 80); // Button size for a well-balanced sidebar look
            this.Padding = new Padding(20, 30, 20, 30); // Extra space inside the button for better spacing

            // Handle mouse hover events to update hover state and trigger repaint
            this.MouseEnter += (_, _) => { isHovered = true; Invalidate(); };
            this.MouseLeave += (_, _) => { isHovered = false; Invalidate(); };

            // Handle button click event and notify subscribers
            this.Click += (_, e) => Clicked?.Invoke(this, e);
        }

        // Paints the button including icon, text, and rounded background
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; // Enables anti-aliasing for smooth edges

            bool active = isSelected || isHovered; // Button is active when hovered or selected

            // **Rounded Hover & Selection Background**
            if (active)
            {
                using GraphicsPath path = new GraphicsPath();
                GraphicsExtensions.AddRoundedRectangle(path, new Rectangle(5, 5, Width - 10, Height - 10), 12); // Corner radius = 12
                using SolidBrush backgroundBrush = new SolidBrush(HighlightBackColor);
                g.FillPath(backgroundBrush, path); // ✅ Draw rounded background
            }

            int iconSize = 18; // Defines icon size
            int spacing = 10;  // Defines space between icon & label

            // **Draw icon centered**
            if (_icon != null)
            {
                int iconX = (Width - iconSize) / 2; // Center horizontally
                int iconY = (Height - iconSize - Font.Height - spacing) / 2; // Center vertically above text
                var iconRect = new Rectangle(iconX, iconY, iconSize, iconSize);
                g.DrawImage(TintImage(_icon, active ? HighlightTextColor : NormalTextColor), iconRect);
            }

            // **Draw label centered under icon**
            using SolidBrush textBrush = new SolidBrush(active ? HighlightTextColor : NormalTextColor);
            var textSize = g.MeasureString(_label, this.Font); // Measure text size
            int textX = (Width - (int)textSize.Width) / 2; // Center horizontally
            int textY = iconSize + spacing + 10; // Position text below icon
            g.DrawString(_label, this.Font, textBrush, new PointF(textX, textY));
        }

        // Tints an image by applying a color filter
        private static Image TintImage(Image image, Color color)
        {
            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Create a color matrix to apply the tint effect
                var matrix = new ColorMatrix(new float[][]
                {
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 1, 0 },
                    new float[] { color.R / 255f, color.G / 255f, color.B / 255f, 0, 1 }
                });

                var attributes = new ImageAttributes();
                attributes.SetColorMatrix(matrix); // Apply the tint effect

                // Draw the tinted image
                g.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height),
                    0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }

            return bmp;
        }
    }

    // **Extension Method for Rounded Corners**
    public static class GraphicsExtensions
    {
        // Draws a rounded rectangle using a GraphicsPath
        public static void AddRoundedRectangle(this GraphicsPath path, Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            path.StartFigure();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90); // Top-left corner
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90); // Top-right corner
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90); // Bottom-right corner
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90); // Bottom-left corner
            path.CloseFigure(); // Completes the shape
        }
    }
}
