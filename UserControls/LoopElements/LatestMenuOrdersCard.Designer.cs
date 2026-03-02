namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    partial class LatestMenuOrdersCard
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
            reservationCardPnl = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            txtMenuItemName = new Label();
            roundedPictureBox1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPictureBox();
            label1 = new Label();
            label2 = new Label();
            reservationCardPnl.SuspendLayout();
            roundedPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).BeginInit();
            SuspendLayout();
            // 
            // reservationCardPnl
            // 
            reservationCardPnl.BackColor = Color.White;
            reservationCardPnl.Controls.Add(label1);
            reservationCardPnl.Controls.Add(label2);
            reservationCardPnl.Controls.Add(txtMenuItemName);
            reservationCardPnl.Controls.Add(roundedPanel2);
            reservationCardPnl.CornerRadius = 25;
            reservationCardPnl.Dock = DockStyle.Fill;
            reservationCardPnl.Location = new Point(0, 0);
            reservationCardPnl.Name = "reservationCardPnl";
            reservationCardPnl.ShadowEnabled = false;
            reservationCardPnl.Size = new Size(289, 83);
            reservationCardPnl.TabIndex = 1;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.FromArgb(254, 240, 225);
            roundedPanel2.Controls.Add(roundedPictureBox1);
            roundedPanel2.CornerRadius = 15;
            roundedPanel2.Dock = DockStyle.Left;
            roundedPanel2.Location = new Point(0, 0);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Padding = new Padding(12, 15, 12, 15);
            roundedPanel2.ShadowEnabled = false;
            roundedPanel2.Size = new Size(79, 83);
            roundedPanel2.TabIndex = 0;
            // 
            // txtMenuItemName
            // 
            txtMenuItemName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMenuItemName.AutoSize = true;
            txtMenuItemName.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMenuItemName.Location = new Point(94, 17);
            txtMenuItemName.Name = "txtMenuItemName";
            txtMenuItemName.Size = new Size(161, 30);
            txtMenuItemName.TabIndex = 6;
            txtMenuItemName.Text = "Pizza Margarita";
            txtMenuItemName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPictureBox1
            // 
            roundedPictureBox1.BorderCapStyle = System.Drawing.Drawing2D.DashCap.Flat;
            roundedPictureBox1.BorderColor = Color.Transparent;
            roundedPictureBox1.BorderColor2 = Color.Transparent;
            roundedPictureBox1.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            roundedPictureBox1.BorderSize = 2;
            roundedPictureBox1.GradientAngle = 50F;
            roundedPictureBox1.Image = Properties.Resources.margherita_pizza;
            roundedPictureBox1.Location = new Point(15, 17);
            roundedPictureBox1.Name = "roundedPictureBox1";
            roundedPictureBox1.Size = new Size(46, 46);
            roundedPictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            roundedPictureBox1.TabIndex = 2;
            roundedPictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(236, 121, 5);
            label1.Location = new Point(177, 46);
            label1.Name = "label1";
            label1.Size = new Size(86, 17);
            label1.TabIndex = 10;
            label1.Text = "Extra Cheese";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(94, 46);
            label2.Name = "label2";
            label2.Size = new Size(86, 17);
            label2.TabIndex = 9;
            label2.Text = "Modification:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LatestMenuOrdersCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(reservationCardPnl);
            Name = "LatestMenuOrdersCard";
            Size = new Size(289, 83);
            reservationCardPnl.ResumeLayout(false);
            reservationCardPnl.PerformLayout();
            roundedPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel reservationCardPnl;
        private Styled.RoundedPanel roundedPanel2;
        private Label txtMenuItemName;
        private Styled.RoundedPictureBox roundedPictureBox1;
        private Label label1;
        private Label label2;
    }
}
