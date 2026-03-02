#nullable disable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    public partial class MenuCard : UserControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Status
        {
            get => MenuItemStatus.Text;
            set => MenuItemStatus.Text = value;
        }

        // Renamed from "Name" to "MenuItemName" to prevent conflict with Control.Name.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MenuItemName
        {
            get => label1.Text;
            set => label1.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Price
        {
            get => decimal.TryParse(label2.Text.Replace("$", ""), out var price) ? price : 0;
            set => label2.Text = $"${value:F2}";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ImagePath { get; set; }

        public void SetImage(Bitmap image)
        {
            MenuCardPic.Image = image;
        }

        // Event that notifies subscribers that a MenuCard was clicked.
        public event EventHandler<MenuCard> MenuCardClicked;

        public MenuCard()
        {
            InitializeComponent();
            // Recursively register click events on this control and all child controls.
            RegisterClickEvent(this);
        }

        private void RegisterClickEvent(Control parent)
        {
            parent.Click += ChildControl_Click;
            foreach (Control child in parent.Controls)
            {
                RegisterClickEvent(child);
            }
        }

        private void ChildControl_Click(object sender, EventArgs e)
        {
            // Raise the MenuCardClicked event passing this instance as both sender and event argument.
            MenuCardClicked?.Invoke(this, this);
        }
    }
}
