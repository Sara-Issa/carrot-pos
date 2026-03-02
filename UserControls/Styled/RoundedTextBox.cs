#nullable disable

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls.Styled
{
    [DefaultEvent("_TextChanged")]
    public partial class RoundedTextBox : UserControl
    {
        // Fields
        private Color borderColor = Color.MediumSlateBlue;
        private Color borderFocusColor = Color.HotPink;
        private int borderSize = 2;
        private bool underlinedStyle = false;
        private bool isFocused = false;
        private int borderRadius = 15;

        private Color placeholderColor = Color.DarkGray;
        private string placeholderText = "";
        private bool isPlaceholder = false;
        private bool isPasswordChar = false;

        // Control
        private TextBox textBox1;

        // Events
        public event EventHandler _TextChanged;

        // Constructor
        public RoundedTextBox()
        {
            textBox1 = new TextBox();
            this.SuspendLayout();

            // TextBox settings
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(10, 7);
            textBox1.Width = this.Width - 20;
            textBox1.TextChanged += new EventHandler(textBox1_TextChanged);
            textBox1.Enter += RemovePlaceholder;
            textBox1.Leave += SetPlaceholder;
            textBox1.Click += textBox1_Click;
            textBox1.MouseEnter += textBox1_MouseEnter;
            textBox1.MouseLeave += textBox1_MouseLeave;
            textBox1.KeyPress += textBox1_KeyPress;

            // Control settings
            this.Controls.Add(textBox1);
            this.BackColor = Color.White;
            this.Padding = new Padding(10, 7, 10, 7);
            this.Size = new Size(200, 30);
            this.Resize += new EventHandler(RoundedTextBox_Resize);
            this.ResumeLayout();
        }

        // Properties
        [Category("RJ Code Advance")]

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor { get => borderColor; set { borderColor = value; this.Invalidate(); } }

        [Category("RJ Code Advance")]

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderFocusColor { get => borderFocusColor; set { borderFocusColor = value; } }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BorderSize { get => borderSize; set { borderSize = value; this.Invalidate(); } }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool UnderlinedStyle { get => underlinedStyle; set { underlinedStyle = value; this.Invalidate(); } }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool PasswordChar
        {
            get => isPasswordChar;
            set
            {
                isPasswordChar = value;
                if (!isPlaceholder)
                    textBox1.UseSystemPasswordChar = value;
            }
        }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Multiline
        {
            get => textBox1.Multiline;
            set { textBox1.Multiline = value; }
        }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override Color BackColor
        {
            get => base.BackColor;
            set
            {
                base.BackColor = value;
                textBox1.BackColor = value;
            }
        }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override Color ForeColor
        {
            get => base.ForeColor;
            set
            {
                base.ForeColor = value;
                textBox1.ForeColor = value;
            }
        }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override Font Font
        {
            get => base.Font;
            set
            {
                base.Font = value;
                textBox1.Font = value;
                UpdateControlHeight();
            }
        }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Texts
        {
            get
            {
                // If placeholder is active, return empty string only if actual TextBox text equals placeholder text
                if (isPlaceholder && textBox1.Text == placeholderText)
                    return "";
                return textBox1.Text;
            }
            set
            {
                textBox1.Text = value;
                SetPlaceholder(null, null);
            }
        }


        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = value; this.Invalidate(); }
        }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PlaceholderColor
        {
            get => placeholderColor;
            set { placeholderColor = value; if (isPlaceholder) textBox1.ForeColor = value; }
        }

        [Category("RJ Code Advance")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string PlaceholderText
        {
            get => placeholderText;
            set { placeholderText = value; SetPlaceholder(null, null); }
        }

        // Events
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (_TextChanged != null)
                _TextChanged.Invoke(sender, e);
        }

        private void textBox1_Click(object sender, EventArgs e) => this.OnClick(e);
        private void textBox1_MouseEnter(object sender, EventArgs e) => this.OnMouseEnter(e);
        private void textBox1_MouseLeave(object sender, EventArgs e) => this.OnMouseLeave(e);
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e) => this.OnKeyPress(e);
        private void RoundedTextBox_Resize(object sender, EventArgs e) => UpdateControlHeight();

        // Placeholder
        private void SetPlaceholder(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) && !string.IsNullOrEmpty(placeholderText))
            {
                isPlaceholder = true;
                textBox1.Text = placeholderText;
                textBox1.ForeColor = placeholderColor;
                textBox1.UseSystemPasswordChar = false;
            }
        }

        private void RemovePlaceholder(object sender, EventArgs e)
        {
            if (isPlaceholder)
            {
                isPlaceholder = false;
                textBox1.Text = "";
                textBox1.ForeColor = this.ForeColor;
                textBox1.UseSystemPasswordChar = isPasswordChar;
            }
        }

        private void UpdateControlHeight()
        {
            if (!textBox1.Multiline)
            {
                int txtHeight = TextRenderer.MeasureText("Text", this.Font).Height + 1;
                textBox1.Multiline = true;
                textBox1.MinimumSize = new Size(0, txtHeight);
                textBox1.Multiline = false;

                this.Height = textBox1.Height + this.Padding.Top + this.Padding.Bottom;
            }
        }

        // Paint
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graph = e.Graphics;

            using (GraphicsPath pathBorder = GetFigurePath(this.ClientRectangle, borderRadius))
            using (Pen penBorder = new Pen(borderColor, borderSize))
            {
                this.Region = new Region(pathBorder);
                graph.SmoothingMode = SmoothingMode.AntiAlias;

                penBorder.Color = isFocused ? borderFocusColor : borderColor;

                if (underlinedStyle)
                    graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                else
                    graph.DrawPath(penBorder, pathBorder);
            }
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            float curveSize = radius * 2F;
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            isFocused = true;
            this.Invalidate();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            isFocused = false;
            this.Invalidate();
        }
    }
}
