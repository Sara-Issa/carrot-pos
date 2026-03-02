#nullable disable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    public partial class CategoryButton : UserControl
    {
        private string _buttonText = "Unnamed";
        private Image _buttonIcon;

        public CategoryButton(string categoryName, Image categoryIcon)
        {
            InitializeComponent();

            RoundedButton1.Padding = new Padding(10, 2, 10, 2); // left, top, right, bottom

            // ✅ Apply values passed from constructor
            ButtonText = categoryName;
            ButtonIcon = categoryIcon;

            // Hover styling
            RoundedButton1.MouseEnter += (s, e) =>
            {
                this.Cursor = Cursors.Hand;
                RoundedButton1.BackColor = Color.FromArgb(236, 121, 5);
                RoundedButton1.ForeColor = Color.White;
            };
            RoundedButton1.MouseLeave += (s, e) =>
            {
                RoundedButton1.BackColor = Color.White;
                RoundedButton1.ForeColor = Color.Black;
            };

            // Click forwarding
            RoundedButton1.Click += (s, e) => CategoryClicked?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Fires when the user clicks this category.
        /// </summary>
        public event EventHandler CategoryClicked;

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string ButtonText
        {
            get => _buttonText;
            set
            {
                _buttonText = string.IsNullOrWhiteSpace(value) ? "Unnamed" : value;
                _buttonText = value;
                RoundedButton1.Text = _buttonText;

                // ✅ Text left, image right, both centered vertically
                RoundedButton1.TextAlign = ContentAlignment.MiddleLeft;
                RoundedButton1.TextImageRelation = TextImageRelation.TextBeforeImage;

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ButtonText)));
            }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Image ButtonIcon
        {
            get => _buttonIcon;
            set
            {
                _buttonIcon = value;

                // Resize the icon for consistency
                RoundedButton1.Image = value != null
                    ? new Bitmap(value, new Size(18, 18)) // Adjust size as needed
                    : null;

                RoundedButton1.ImageAlign = ContentAlignment.MiddleRight;

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ButtonIcon)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
