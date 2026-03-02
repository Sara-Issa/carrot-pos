namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    partial class OrderItemsCard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMenuItemName = new Label();
            panel1 = new Panel();
            totalPrice = new Label();
            quantity = new Label();
            itemPrice = new Label();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            itemPhoto = new CarrotRestaurantPOS.UserControls.Styled.RoundedPictureBox();
            label2 = new Label();
            panel1.SuspendLayout();
            roundedPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)itemPhoto).BeginInit();
            SuspendLayout();
            // 
            // txtMenuItemName
            // 
            txtMenuItemName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMenuItemName.AutoSize = true;
            txtMenuItemName.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMenuItemName.Location = new Point(105, 26);
            txtMenuItemName.Name = "txtMenuItemName";
            txtMenuItemName.Size = new Size(161, 30);
            txtMenuItemName.TabIndex = 4;
            txtMenuItemName.Text = "Pizza Margarita";
            txtMenuItemName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(totalPrice);
            panel1.Controls.Add(quantity);
            panel1.Controls.Add(itemPrice);
            panel1.Controls.Add(txtMenuItemName);
            panel1.Controls.Add(roundedPanel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(355, 121);
            panel1.TabIndex = 4;
            // 
            // totalPrice
            // 
            totalPrice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            totalPrice.AutoSize = true;
            totalPrice.BackColor = Color.Transparent;
            totalPrice.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalPrice.ForeColor = Color.Black;
            totalPrice.Location = new Point(268, 81);
            totalPrice.Name = "totalPrice";
            totalPrice.Size = new Size(71, 25);
            totalPrice.TabIndex = 8;
            totalPrice.Text = "$26.97";
            totalPrice.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // quantity
            // 
            quantity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            quantity.AutoSize = true;
            quantity.BackColor = Color.Transparent;
            quantity.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            quantity.ForeColor = Color.DimGray;
            quantity.Location = new Point(186, 87);
            quantity.Name = "quantity";
            quantity.Size = new Size(15, 17);
            quantity.TabIndex = 7;
            quantity.Text = "3";
            quantity.TextAlign = ContentAlignment.MiddleLeft;
            quantity.Click += quantity_Click;
            // 
            // itemPrice
            // 
            itemPrice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            itemPrice.AutoSize = true;
            itemPrice.BackColor = Color.Transparent;
            itemPrice.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            itemPrice.ForeColor = Color.DimGray;
            itemPrice.Location = new Point(105, 81);
            itemPrice.Name = "itemPrice";
            itemPrice.Size = new Size(61, 25);
            itemPrice.TabIndex = 6;
            itemPrice.Text = "$8.99";
            itemPrice.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.FromArgb(254, 240, 225);
            roundedPanel2.Controls.Add(itemPhoto);
            roundedPanel2.CornerRadius = 18;
            roundedPanel2.Dock = DockStyle.Left;
            roundedPanel2.Location = new Point(0, 0);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Padding = new Padding(10, 20, 10, 30);
            roundedPanel2.ShadowEnabled = false;
            roundedPanel2.Size = new Size(99, 121);
            roundedPanel2.TabIndex = 3;
            // 
            // itemPhoto
            // 
            itemPhoto.BorderCapStyle = System.Drawing.Drawing2D.DashCap.Flat;
            itemPhoto.BorderColor = Color.Transparent;
            itemPhoto.BorderColor2 = Color.Transparent;
            itemPhoto.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            itemPhoto.BorderSize = 2;
            itemPhoto.GradientAngle = 50F;
            itemPhoto.Image = Properties.Resources.margherita_pizza;
            itemPhoto.Location = new Point(18, 26);
            itemPhoto.Name = "itemPhoto";
            itemPhoto.Size = new Size(63, 63);
            itemPhoto.SizeMode = PictureBoxSizeMode.StretchImage;
            itemPhoto.TabIndex = 1;
            itemPhoto.TabStop = false;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(165, 87);
            label2.Name = "label2";
            label2.Size = new Size(15, 17);
            label2.TabIndex = 9;
            label2.Text = "x";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // OrderItemsCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "OrderItemsCard";
            Size = new Size(355, 121);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            roundedPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)itemPhoto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label txtMenuItemName;
        private Panel panel1;
        private Label totalPrice;
        private Label quantity;
        private Label itemPrice;
        private Label numPersonPnl;
        private Styled.RoundedPanel roundedPanel2;
        private Styled.RoundedPictureBox itemPhoto;
        private Label label2;
    }
}
