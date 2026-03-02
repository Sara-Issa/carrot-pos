namespace CarrotRestaurantPOS.UserControls
{
    partial class OrderControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderControl));
            tableLayoutPanel1 = new TableLayoutPanel();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            ItemsLabel = new Label();
            TotalAmountLabel = new Label();
            TotalTaxAmountLabel = new Label();
            TotalItemsAmountLabel = new Label();
            Total = new Label();
            TaxLabel = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            orderItemsCard1 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderItemsCard();
            orderItemsCard2 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderItemsCard();
            orderItemsCard3 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderItemsCard();
            orderItemsCard4 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderItemsCard();
            orderItemsCard5 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderItemsCard();
            panel1 = new Panel();
            comboBoxPayMethod = new ComboBox();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnLogin = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            tableLayoutPanel2 = new TableLayoutPanel();
            roundedPanel5 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            orderPageCard1 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderPageCard();
            orderPageCard2 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderPageCard();
            orderPageCard3 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderPageCard();
            orderPageCard4 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderPageCard();
            orderPageCard5 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderPageCard();
            orderPageCard6 = new CarrotRestaurantPOS.UserControls.LoopElements.OrderPageCard();
            roundedPanel3 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedButton4 = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            roundedButton3 = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            tableLayoutPanel1.SuspendLayout();
            roundedPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            roundedPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            roundedPanel5.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            roundedPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.Controls.Add(roundedPanel2, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1453, 912);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.White;
            roundedPanel2.Controls.Add(tableLayoutPanel3);
            roundedPanel2.Dock = DockStyle.Fill;
            roundedPanel2.Location = new Point(1020, 3);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Padding = new Padding(10, 20, 20, 20);
            roundedPanel2.ShadowEnabled = false;
            roundedPanel2.Size = new Size(430, 906);
            roundedPanel2.TabIndex = 2;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.Transparent;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(roundedPanel1, 0, 2);
            tableLayoutPanel3.Controls.Add(flowLayoutPanel1, 0, 1);
            tableLayoutPanel3.Controls.Add(panel1, 0, 0);
            tableLayoutPanel3.Controls.Add(btnLogin, 0, 3);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(10, 20);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.Padding = new Padding(10);
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 63F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 17F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(400, 866);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.White;
            roundedPanel1.Controls.Add(ItemsLabel);
            roundedPanel1.Controls.Add(TotalAmountLabel);
            roundedPanel1.Controls.Add(TotalTaxAmountLabel);
            roundedPanel1.Controls.Add(TotalItemsAmountLabel);
            roundedPanel1.Controls.Add(Total);
            roundedPanel1.Controls.Add(TaxLabel);
            roundedPanel1.Dock = DockStyle.Fill;
            roundedPanel1.Location = new Point(13, 629);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(374, 137);
            roundedPanel1.TabIndex = 7;
            // 
            // ItemsLabel
            // 
            ItemsLabel.AutoSize = true;
            ItemsLabel.BackColor = Color.Transparent;
            ItemsLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ItemsLabel.ForeColor = Color.DimGray;
            ItemsLabel.Location = new Point(23, 19);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(85, 25);
            ItemsLabel.TabIndex = 6;
            ItemsLabel.Text = "Items (#)";
            // 
            // TotalAmountLabel
            // 
            TotalAmountLabel.AutoSize = true;
            TotalAmountLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TotalAmountLabel.Location = new Point(218, 102);
            TotalAmountLabel.Name = "TotalAmountLabel";
            TotalAmountLabel.Size = new Size(22, 25);
            TotalAmountLabel.TabIndex = 5;
            TotalAmountLabel.Text = "$";
            // 
            // TotalTaxAmountLabel
            // 
            TotalTaxAmountLabel.AutoSize = true;
            TotalTaxAmountLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TotalTaxAmountLabel.Location = new Point(218, 53);
            TotalTaxAmountLabel.Name = "TotalTaxAmountLabel";
            TotalTaxAmountLabel.Size = new Size(22, 25);
            TotalTaxAmountLabel.TabIndex = 4;
            TotalTaxAmountLabel.Text = "$";
            // 
            // TotalItemsAmountLabel
            // 
            TotalItemsAmountLabel.AutoSize = true;
            TotalItemsAmountLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TotalItemsAmountLabel.Location = new Point(218, 19);
            TotalItemsAmountLabel.Name = "TotalItemsAmountLabel";
            TotalItemsAmountLabel.Size = new Size(22, 25);
            TotalItemsAmountLabel.TabIndex = 3;
            TotalItemsAmountLabel.Text = "$";
            // 
            // Total
            // 
            Total.AutoSize = true;
            Total.BackColor = Color.Transparent;
            Total.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Total.ForeColor = Color.DimGray;
            Total.Location = new Point(23, 102);
            Total.Name = "Total";
            Total.Size = new Size(64, 25);
            Total.TabIndex = 2;
            Total.Text = "(Total)";
            // 
            // TaxLabel
            // 
            TaxLabel.AutoSize = true;
            TaxLabel.BackColor = Color.Transparent;
            TaxLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TaxLabel.ForeColor = Color.DimGray;
            TaxLabel.Location = new Point(23, 53);
            TaxLabel.Name = "TaxLabel";
            TaxLabel.Size = new Size(72, 25);
            TaxLabel.TabIndex = 1;
            TaxLabel.Text = "Tax (%)";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.WhiteSmoke;
            flowLayoutPanel1.Controls.Add(orderItemsCard1);
            flowLayoutPanel1.Controls.Add(orderItemsCard2);
            flowLayoutPanel1.Controls.Add(orderItemsCard3);
            flowLayoutPanel1.Controls.Add(orderItemsCard4);
            flowLayoutPanel1.Controls.Add(orderItemsCard5);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(13, 97);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(374, 526);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // orderItemsCard1
            // 
            orderItemsCard1.Location = new Point(3, 3);
            orderItemsCard1.Name = "orderItemsCard1";
            orderItemsCard1.Size = new Size(349, 121);
            orderItemsCard1.TabIndex = 0;
            // 
            // orderItemsCard2
            // 
            orderItemsCard2.Location = new Point(3, 130);
            orderItemsCard2.Name = "orderItemsCard2";
            orderItemsCard2.Size = new Size(349, 121);
            orderItemsCard2.TabIndex = 1;
            // 
            // orderItemsCard3
            // 
            orderItemsCard3.Location = new Point(3, 257);
            orderItemsCard3.Name = "orderItemsCard3";
            orderItemsCard3.Size = new Size(349, 121);
            orderItemsCard3.TabIndex = 2;
            // 
            // orderItemsCard4
            // 
            orderItemsCard4.Location = new Point(3, 384);
            orderItemsCard4.Name = "orderItemsCard4";
            orderItemsCard4.Size = new Size(349, 121);
            orderItemsCard4.TabIndex = 3;
            // 
            // orderItemsCard5
            // 
            orderItemsCard5.Location = new Point(3, 511);
            orderItemsCard5.Name = "orderItemsCard5";
            orderItemsCard5.Size = new Size(349, 121);
            orderItemsCard5.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(comboBoxPayMethod);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(13, 13);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10, 5, 10, 5);
            panel1.Size = new Size(374, 78);
            panel1.TabIndex = 2;
            // 
            // comboBoxPayMethod
            // 
            comboBoxPayMethod.FormattingEnabled = true;
            comboBoxPayMethod.Location = new Point(224, 44);
            comboBoxPayMethod.Name = "comboBoxPayMethod";
            comboBoxPayMethod.Size = new Size(121, 23);
            comboBoxPayMethod.TabIndex = 6;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(224, 12);
            label4.Name = "label4";
            label4.Size = new Size(128, 21);
            label4.TabIndex = 4;
            label4.Text = "Payment Method";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(13, 46);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 3;
            label2.Text = "#907653";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(13, 10);
            label1.Name = "label1";
            label1.Size = new Size(115, 21);
            label1.TabIndex = 2;
            label1.Text = "Current Orders";
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLogin.BackColor = Color.FromArgb(236, 121, 5);
            btnLogin.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnLogin.BorderColor = Color.Transparent;
            btnLogin.BorderRadius = 25;
            btnLogin.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Image = (Image)resources.GetObject("btnLogin.Image");
            btnLogin.Location = new Point(13, 772);
            btnLogin.Name = "btnLogin";
            btnLogin.Padding = new Padding(5, 20, 5, 20);
            btnLogin.Size = new Size(374, 81);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Print Bills";
            btnLogin.TextColor = Color.White;
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(roundedPanel5, 0, 1);
            tableLayoutPanel2.Controls.Add(roundedPanel3, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(1011, 906);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // roundedPanel5
            // 
            roundedPanel5.BackColor = Color.WhiteSmoke;
            roundedPanel5.Controls.Add(flowLayoutPanel2);
            roundedPanel5.Dock = DockStyle.Fill;
            roundedPanel5.Location = new Point(3, 138);
            roundedPanel5.Name = "roundedPanel5";
            roundedPanel5.Padding = new Padding(20, 10, 20, 20);
            roundedPanel5.ShadowEnabled = false;
            roundedPanel5.Size = new Size(1005, 765);
            roundedPanel5.TabIndex = 4;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoScroll = true;
            flowLayoutPanel2.Controls.Add(orderPageCard1);
            flowLayoutPanel2.Controls.Add(orderPageCard2);
            flowLayoutPanel2.Controls.Add(orderPageCard3);
            flowLayoutPanel2.Controls.Add(orderPageCard4);
            flowLayoutPanel2.Controls.Add(orderPageCard5);
            flowLayoutPanel2.Controls.Add(orderPageCard6);
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.Location = new Point(20, 10);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(965, 735);
            flowLayoutPanel2.TabIndex = 0;
            // 
            // orderPageCard1
            // 
            orderPageCard1.BackColor = Color.Transparent;
            orderPageCard1.Location = new Point(3, 3);
            orderPageCard1.Name = "orderPageCard1";
            orderPageCard1.Padding = new Padding(5);
            orderPageCard1.Size = new Size(776, 123);
            orderPageCard1.TabIndex = 0;
            // 
            // orderPageCard2
            // 
            orderPageCard2.BackColor = Color.Transparent;
            orderPageCard2.Location = new Point(3, 132);
            orderPageCard2.Name = "orderPageCard2";
            orderPageCard2.Padding = new Padding(5);
            orderPageCard2.Size = new Size(776, 123);
            orderPageCard2.TabIndex = 1;
            // 
            // orderPageCard3
            // 
            orderPageCard3.BackColor = Color.Transparent;
            orderPageCard3.Location = new Point(3, 261);
            orderPageCard3.Name = "orderPageCard3";
            orderPageCard3.Padding = new Padding(5);
            orderPageCard3.Size = new Size(776, 123);
            orderPageCard3.TabIndex = 2;
            // 
            // orderPageCard4
            // 
            orderPageCard4.BackColor = Color.Transparent;
            orderPageCard4.Location = new Point(3, 390);
            orderPageCard4.Name = "orderPageCard4";
            orderPageCard4.Padding = new Padding(5);
            orderPageCard4.Size = new Size(776, 123);
            orderPageCard4.TabIndex = 3;
            // 
            // orderPageCard5
            // 
            orderPageCard5.BackColor = Color.Transparent;
            orderPageCard5.Location = new Point(3, 519);
            orderPageCard5.Name = "orderPageCard5";
            orderPageCard5.Padding = new Padding(5);
            orderPageCard5.Size = new Size(776, 123);
            orderPageCard5.TabIndex = 4;
            // 
            // orderPageCard6
            // 
            orderPageCard6.BackColor = Color.Transparent;
            orderPageCard6.Location = new Point(3, 648);
            orderPageCard6.Name = "orderPageCard6";
            orderPageCard6.Padding = new Padding(5);
            orderPageCard6.Size = new Size(776, 123);
            orderPageCard6.TabIndex = 5;
            // 
            // roundedPanel3
            // 
            roundedPanel3.BackColor = Color.White;
            roundedPanel3.Controls.Add(roundedButton4);
            roundedPanel3.Controls.Add(roundedButton3);
            roundedPanel3.Dock = DockStyle.Fill;
            roundedPanel3.Location = new Point(3, 3);
            roundedPanel3.Name = "roundedPanel3";
            roundedPanel3.Padding = new Padding(20, 10, 20, 20);
            roundedPanel3.ShadowEnabled = false;
            roundedPanel3.Size = new Size(1005, 129);
            roundedPanel3.TabIndex = 2;
            // 
            // roundedButton4
            // 
            roundedButton4.BackColor = Color.PapayaWhip;
            roundedButton4.BackgroundColor = Color.PapayaWhip;
            roundedButton4.BorderColor = Color.PapayaWhip;
            roundedButton4.BorderRadius = 12;
            roundedButton4.BorderSize = 1;
            roundedButton4.FlatStyle = FlatStyle.Flat;
            roundedButton4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            roundedButton4.ForeColor = Color.FromArgb(236, 121, 5);
            roundedButton4.Image = (Image)resources.GetObject("roundedButton4.Image");
            roundedButton4.Location = new Point(31, 30);
            roundedButton4.Name = "roundedButton4";
            roundedButton4.Padding = new Padding(5, 3, 5, 3);
            roundedButton4.Size = new Size(118, 33);
            roundedButton4.TabIndex = 4;
            roundedButton4.Text = "On-process";
            roundedButton4.TextColor = Color.FromArgb(236, 121, 5);
            roundedButton4.UseVisualStyleBackColor = false;
            // 
            // roundedButton3
            // 
            roundedButton3.BackColor = Color.WhiteSmoke;
            roundedButton3.BackgroundColor = Color.WhiteSmoke;
            roundedButton3.BorderColor = Color.WhiteSmoke;
            roundedButton3.BorderRadius = 12;
            roundedButton3.BorderSize = 1;
            roundedButton3.FlatStyle = FlatStyle.Flat;
            roundedButton3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            roundedButton3.ForeColor = Color.Gray;
            roundedButton3.Image = (Image)resources.GetObject("roundedButton3.Image");
            roundedButton3.Location = new Point(165, 30);
            roundedButton3.Name = "roundedButton3";
            roundedButton3.Padding = new Padding(5, 3, 5, 3);
            roundedButton3.Size = new Size(118, 33);
            roundedButton3.TabIndex = 3;
            roundedButton3.Text = "Completed";
            roundedButton3.TextColor = Color.Gray;
            roundedButton3.UseVisualStyleBackColor = false;
            // 
            // OrderControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(tableLayoutPanel1);
            Name = "OrderControl";
            Size = new Size(1453, 912);
            Load += OrderControl_Load;
            tableLayoutPanel1.ResumeLayout(false);
            roundedPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            roundedPanel5.ResumeLayout(false);
            flowLayoutPanel2.ResumeLayout(false);
            roundedPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Styled.RoundedPanel roundedPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private Label label4;
        private Label label2;
        private Label label1;
        private Styled.RoundedButton btnLogin;
        private LoopElements.OrderItemsCard orderItemsCard1;
        private LoopElements.OrderItemsCard orderItemsCard2;
        private LoopElements.OrderItemsCard orderItemsCard3;
        private LoopElements.OrderItemsCard orderItemsCard4;
        private LoopElements.OrderItemsCard orderItemsCard5;
        private Styled.RoundedPanel roundedPanel5;
        private Styled.RoundedPanel roundedPanel3;
        private Styled.RoundedButton roundedButton4;
        private Styled.RoundedButton roundedButton3;
        private FlowLayoutPanel flowLayoutPanel2;
        private LoopElements.OrderPageCard orderPageCard1;
        private LoopElements.OrderPageCard orderPageCard2;
        private LoopElements.OrderPageCard orderPageCard3;
        private LoopElements.OrderPageCard orderPageCard4;
        private LoopElements.OrderPageCard orderPageCard5;
        private LoopElements.OrderPageCard orderPageCard6;
        private Styled.RoundedPanel roundedPanel1;
        private Label ItemsLabel;
        private Label TotalAmountLabel;
        private Label TotalTaxAmountLabel;
        private Label TotalItemsAmountLabel;
        private Label Total;
        private Label TaxLabel;
        private ComboBox comboBoxPayMethod;
    }
}
