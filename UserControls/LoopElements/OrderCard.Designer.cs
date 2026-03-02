namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    partial class OrderCard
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
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            Deletebtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            Decreasebtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            Increasebtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            QuantityLabel = new Label();
            Pricelabel = new Label();
            ModificationLabel = new Label();
            MenuNameLabel = new Label();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            menuPicture = new CarrotRestaurantPOS.UserControls.Styled.RoundedPictureBox();
            roundedPanel1.SuspendLayout();
            roundedPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)menuPicture).BeginInit();
            SuspendLayout();
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.White;
            roundedPanel1.Controls.Add(Deletebtn);
            roundedPanel1.Controls.Add(Decreasebtn);
            roundedPanel1.Controls.Add(Increasebtn);
            roundedPanel1.Controls.Add(QuantityLabel);
            roundedPanel1.Controls.Add(Pricelabel);
            roundedPanel1.Controls.Add(ModificationLabel);
            roundedPanel1.Controls.Add(MenuNameLabel);
            roundedPanel1.Controls.Add(roundedPanel2);
            roundedPanel1.Dock = DockStyle.Fill;
            roundedPanel1.Location = new Point(0, 0);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.ShadowEnabled = false;
            roundedPanel1.Size = new Size(349, 125);
            roundedPanel1.TabIndex = 0;
            // 
            // Deletebtn
            // 
            Deletebtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Deletebtn.BackColor = Color.Transparent;
            Deletebtn.BackgroundColor = Color.Transparent;
            Deletebtn.BorderColor = Color.Transparent;
            Deletebtn.BorderRadius = 0;
            Deletebtn.BorderSize = 0;
            Deletebtn.FlatStyle = FlatStyle.Flat;
            Deletebtn.Font = new Font("Segoe UI", 9F);
            Deletebtn.ForeColor = Color.Black;
            Deletebtn.Image = Properties.Resources.trash;
            Deletebtn.Location = new Point(270, 90);
            Deletebtn.Name = "Deletebtn";
            Deletebtn.Padding = new Padding(8);
            Deletebtn.Size = new Size(27, 23);
            Deletebtn.TabIndex = 20;
            Deletebtn.TextColor = Color.Black;
            Deletebtn.UseVisualStyleBackColor = false;
            Deletebtn.Click += Deletebtn_Click;
            // 
            // Decreasebtn
            // 
            Decreasebtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Decreasebtn.BackColor = Color.Transparent;
            Decreasebtn.BackgroundColor = Color.Transparent;
            Decreasebtn.BorderColor = Color.Transparent;
            Decreasebtn.BorderRadius = 0;
            Decreasebtn.BorderSize = 0;
            Decreasebtn.FlatStyle = FlatStyle.Flat;
            Decreasebtn.Font = new Font("Segoe UI", 9F);
            Decreasebtn.ForeColor = Color.Black;
            Decreasebtn.Image = Properties.Resources.delete1;
            Decreasebtn.Location = new Point(159, 90);
            Decreasebtn.Name = "Decreasebtn";
            Decreasebtn.Padding = new Padding(8);
            Decreasebtn.Size = new Size(25, 23);
            Decreasebtn.TabIndex = 19;
            Decreasebtn.TextColor = Color.Black;
            Decreasebtn.UseVisualStyleBackColor = false;
            Decreasebtn.Click += Decreasebtn_Click;
            // 
            // Increasebtn
            // 
            Increasebtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Increasebtn.BackColor = Color.Transparent;
            Increasebtn.BackgroundColor = Color.Transparent;
            Increasebtn.BorderColor = Color.Transparent;
            Increasebtn.BorderRadius = 0;
            Increasebtn.BorderSize = 0;
            Increasebtn.FlatStyle = FlatStyle.Flat;
            Increasebtn.Font = new Font("Segoe UI", 9F);
            Increasebtn.ForeColor = Color.Black;
            Increasebtn.Image = Properties.Resources.circle__1_;
            Increasebtn.Location = new Point(109, 90);
            Increasebtn.Name = "Increasebtn";
            Increasebtn.Padding = new Padding(8);
            Increasebtn.Size = new Size(23, 23);
            Increasebtn.TabIndex = 18;
            Increasebtn.TextColor = Color.Black;
            Increasebtn.UseVisualStyleBackColor = false;
            Increasebtn.Click += Increasebtn_Click;
            // 
            // QuantityLabel
            // 
            QuantityLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            QuantityLabel.AutoSize = true;
            QuantityLabel.BackColor = Color.Transparent;
            QuantityLabel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            QuantityLabel.ForeColor = Color.Black;
            QuantityLabel.Location = new Point(138, 94);
            QuantityLabel.Name = "QuantityLabel";
            QuantityLabel.Size = new Size(15, 17);
            QuantityLabel.TabIndex = 17;
            QuantityLabel.Text = "3";
            QuantityLabel.TextAlign = ContentAlignment.MiddleLeft;
            QuantityLabel.Click += QuantityLabel_Click;
            // 
            // Pricelabel
            // 
            Pricelabel.AutoSize = true;
            Pricelabel.BackColor = Color.Transparent;
            Pricelabel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Pricelabel.ForeColor = Color.Black;
            Pricelabel.Location = new Point(105, 64);
            Pricelabel.Name = "Pricelabel";
            Pricelabel.Size = new Size(39, 17);
            Pricelabel.TabIndex = 16;
            Pricelabel.Text = "$8.99";
            Pricelabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ModificationLabel
            // 
            ModificationLabel.AutoSize = true;
            ModificationLabel.BackColor = Color.Transparent;
            ModificationLabel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ModificationLabel.ForeColor = Color.DimGray;
            ModificationLabel.Location = new Point(109, 47);
            ModificationLabel.Name = "ModificationLabel";
            ModificationLabel.Size = new Size(166, 17);
            ModificationLabel.TabIndex = 15;
            ModificationLabel.Text = "Modification: Extra cheese";
            ModificationLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MenuNameLabel
            // 
            MenuNameLabel.AutoSize = true;
            MenuNameLabel.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MenuNameLabel.Location = new Point(105, 17);
            MenuNameLabel.Name = "MenuNameLabel";
            MenuNameLabel.Size = new Size(161, 30);
            MenuNameLabel.TabIndex = 14;
            MenuNameLabel.Text = "Pizza Margarita";
            MenuNameLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.FromArgb(254, 240, 225);
            roundedPanel2.Controls.Add(menuPicture);
            roundedPanel2.CornerRadius = 18;
            roundedPanel2.Dock = DockStyle.Left;
            roundedPanel2.Location = new Point(0, 0);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Padding = new Padding(10, 20, 10, 30);
            roundedPanel2.ShadowEnabled = false;
            roundedPanel2.Size = new Size(99, 125);
            roundedPanel2.TabIndex = 13;
            // 
            // menuPicture
            // 
            menuPicture.BorderCapStyle = System.Drawing.Drawing2D.DashCap.Flat;
            menuPicture.BorderColor = Color.Transparent;
            menuPicture.BorderColor2 = Color.Transparent;
            menuPicture.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            menuPicture.BorderSize = 2;
            menuPicture.GradientAngle = 50F;
            menuPicture.Image = Properties.Resources.margherita_pizza;
            menuPicture.Location = new Point(18, 26);
            menuPicture.Name = "menuPicture";
            menuPicture.Size = new Size(63, 63);
            menuPicture.SizeMode = PictureBoxSizeMode.StretchImage;
            menuPicture.TabIndex = 1;
            menuPicture.TabStop = false;
            // 
            // OrderCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(roundedPanel1);
            Name = "OrderCard";
            Size = new Size(349, 125);
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            roundedPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)menuPicture).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel roundedPanel1;
        private Styled.RoundedButton Deletebtn;
        private Styled.RoundedButton Decreasebtn;
        private Styled.RoundedButton Increasebtn;
        private Label QuantityLabel;
        private Label Pricelabel;
        private Label ModificationLabel;
        private Label MenuNameLabel;
        private Styled.RoundedPanel roundedPanel2;
        private Styled.RoundedPictureBox menuPicture;
    }
}
