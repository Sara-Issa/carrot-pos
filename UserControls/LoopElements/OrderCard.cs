using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CarrotRestaurantPOS.UserControls.LoopElements;
using Microsoft.Data.SqlClient;

namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    public partial class OrderCard : UserControl
    {
        public OrderCard()
        {
            InitializeComponent();
            AppliedModifiers = new List<ModifierModel>();
        }

        public event EventHandler QuantityChanged;
        public event EventHandler Removed;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public string MenuNameText
        {
            get => MenuNameLabel.Text;
            set => MenuNameLabel.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public string PriceText
        {
            get => Pricelabel.Text;
            set => Pricelabel.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public int Quantity
        {
            get => int.TryParse(QuantityLabel.Text, out var q) ? q : 0;
            set => QuantityLabel.Text = value.ToString();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public string ModificationText
        {
            get => ModificationLabel.Text;
            set => ModificationLabel.Text = value;
        }

        public List<ModifierModel> AppliedModifiers { get; }

        public void SetImage(Bitmap bmp)
        {
            menuPicture.Image = bmp;
        }

        private void Increasebtn_Click(object sender, EventArgs e)
        {
            Quantity++;
            QuantityChanged?.Invoke(this, EventArgs.Empty);
        }

        private void Decreasebtn_Click(object sender, EventArgs e)
        {
            if (Quantity > 1)
            {
                Quantity--;
                QuantityChanged?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                DeleteThisCard();
            }
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            DeleteThisCard();
        }

        private void DeleteThisCard()
        {
            Removed?.Invoke(this, EventArgs.Empty);
            if (this.Parent is FlowLayoutPanel flp)
            {
                flp.Controls.Remove(this);
                this.Dispose();
            }
        }

        private FlowLayoutPanel modifierPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Location = new Point(10, 80), // adjust location as needed
            Name = "modifierPanel"
        };

        public void RefreshModifiersDisplay()
        {
            modifierPanel.Controls.Clear();
            foreach (var mod in AppliedModifiers)
            {
                var modBtn = new Button
                {
                    Text = mod.Name,
                    AutoSize = true,
                    BackColor = Color.LightGray,
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(2),
                    Tag = mod
                };

                modBtn.Click += (s, e) =>
                {
                    AppliedModifiers.Remove(mod);
                    RefreshModifiersDisplay();
                    UpdateModificationText();
                };

                modifierPanel.Controls.Add(modBtn);
            } 

            if (!Controls.Contains(modifierPanel))
                Controls.Add(modifierPanel);

            UpdateModificationText();
        }

        private void UpdateModificationText()
        {
            ModificationLabel.Text = string.Join(", ", AppliedModifiers.ConvertAll(m => m.Name));
        }

        private void QuantityLabel_Click(object sender, EventArgs e)
        {
           
        }
    }
}