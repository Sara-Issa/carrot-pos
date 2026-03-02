namespace CarrotRestaurantPOS.UserControls
{
    partial class AlertControl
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
            roundedPanel4 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            ordersListCard3 = new CarrotRestaurantPOS.UserControls.LoopElements.OrdersListCard();
            ordersListCard2 = new CarrotRestaurantPOS.UserControls.LoopElements.OrdersListCard();
            ordersListCard1 = new CarrotRestaurantPOS.UserControls.LoopElements.OrdersListCard();
            roundedPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // roundedPanel4
            // 
            roundedPanel4.BackColor = Color.White;
            roundedPanel4.Controls.Add(ordersListCard3);
            roundedPanel4.Controls.Add(ordersListCard2);
            roundedPanel4.Controls.Add(ordersListCard1);
            roundedPanel4.Dock = DockStyle.Fill;
            roundedPanel4.Location = new Point(0, 0);
            roundedPanel4.Name = "roundedPanel4";
            roundedPanel4.Padding = new Padding(20);
            roundedPanel4.ShadowEnabled = false;
            roundedPanel4.Size = new Size(830, 726);
            roundedPanel4.TabIndex = 4;
            // 
            // ordersListCard3
            // 
            ordersListCard3.BackColor = Color.Transparent;
            ordersListCard3.Location = new Point(23, 245);
            ordersListCard3.Name = "ordersListCard3";
            ordersListCard3.Size = new Size(784, 120);
            ordersListCard3.TabIndex = 2;
            // 
            // ordersListCard2
            // 
            ordersListCard2.BackColor = Color.Transparent;
            ordersListCard2.Location = new Point(23, 134);
            ordersListCard2.Name = "ordersListCard2";
            ordersListCard2.Size = new Size(784, 105);
            ordersListCard2.TabIndex = 1;
            // 
            // ordersListCard1
            // 
            ordersListCard1.BackColor = Color.Transparent;
            ordersListCard1.Location = new Point(23, 23);
            ordersListCard1.Name = "ordersListCard1";
            ordersListCard1.Size = new Size(784, 105);
            ordersListCard1.TabIndex = 0;
            // 
            // AlertControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(roundedPanel4);
            Name = "AlertControl";
            Size = new Size(830, 726);
            Load += AlertControl_Load;
            roundedPanel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel roundedPanel4;
        private LoopElements.OrdersListCard ordersListCard1;
        private LoopElements.OrdersListCard ordersListCard3;
        private LoopElements.OrdersListCard ordersListCard2;
    }
}
