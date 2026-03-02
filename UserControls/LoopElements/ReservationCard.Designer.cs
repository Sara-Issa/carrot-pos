namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    partial class ReservationCard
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
            numPersonPnl = new Label();
            revertaionPersonPnl = new Label();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            resevedTablePnl = new Label();
            reservationCardPnl.SuspendLayout();
            roundedPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // reservationCardPnl
            // 
            reservationCardPnl.BackColor = Color.WhiteSmoke;
            reservationCardPnl.Controls.Add(numPersonPnl);
            reservationCardPnl.Controls.Add(revertaionPersonPnl);
            reservationCardPnl.Controls.Add(roundedPanel2);
            reservationCardPnl.CornerRadius = 25;
            reservationCardPnl.Dock = DockStyle.Fill;
            reservationCardPnl.Location = new Point(0, 0);
            reservationCardPnl.Name = "reservationCardPnl";
            reservationCardPnl.ShadowEnabled = false;
            reservationCardPnl.Size = new Size(318, 77);
            reservationCardPnl.TabIndex = 0;
            // 
            // numPersonPnl
            // 
            numPersonPnl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            numPersonPnl.AutoSize = true;
            numPersonPnl.BackColor = Color.Transparent;
            numPersonPnl.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numPersonPnl.ForeColor = Color.DimGray;
            numPersonPnl.Location = new Point(240, 32);
            numPersonPnl.Name = "numPersonPnl";
            numPersonPnl.Size = new Size(60, 17);
            numPersonPnl.TabIndex = 2;
            numPersonPnl.Text = "5 person";
            numPersonPnl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // revertaionPersonPnl
            // 
            revertaionPersonPnl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            revertaionPersonPnl.AutoSize = true;
            revertaionPersonPnl.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            revertaionPersonPnl.Location = new Point(85, 24);
            revertaionPersonPnl.Name = "revertaionPersonPnl";
            revertaionPersonPnl.Size = new Size(116, 30);
            revertaionPersonPnl.TabIndex = 2;
            revertaionPersonPnl.Text = "Jhon Ciena";
            revertaionPersonPnl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.Gainsboro;
            roundedPanel2.Controls.Add(resevedTablePnl);
            roundedPanel2.CornerRadius = 15;
            roundedPanel2.Dock = DockStyle.Left;
            roundedPanel2.Location = new Point(0, 0);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Padding = new Padding(12, 15, 12, 15);
            roundedPanel2.ShadowEnabled = false;
            roundedPanel2.Size = new Size(79, 77);
            roundedPanel2.TabIndex = 0;
            // 
            // resevedTablePnl
            // 
            resevedTablePnl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            resevedTablePnl.AutoSize = true;
            resevedTablePnl.BackColor = Color.Transparent;
            resevedTablePnl.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            resevedTablePnl.ForeColor = Color.DimGray;
            resevedTablePnl.Location = new Point(25, 24);
            resevedTablePnl.Name = "resevedTablePnl";
            resevedTablePnl.Size = new Size(33, 30);
            resevedTablePnl.TabIndex = 1;
            resevedTablePnl.Text = "T1";
            resevedTablePnl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ReservationCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(reservationCardPnl);
            Name = "ReservationCard";
            Size = new Size(318, 77);
            reservationCardPnl.ResumeLayout(false);
            reservationCardPnl.PerformLayout();
            roundedPanel2.ResumeLayout(false);
            roundedPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel reservationCardPnl;
        private Styled.RoundedPanel roundedPanel2;
        private Label numPersonPnl;
        private Label revertaionPersonPnl;
        private Label resevedTablePnl;
    }
}
