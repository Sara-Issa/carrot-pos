namespace CarrotRestaurantPOS.UserControls
{
    partial class MenuControl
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
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            categoryRoundedPanel = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            categoryFlowPanel = new FlowLayoutPanel();
            menuFlowPanel = new FlowLayoutPanel();
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedButton1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            roundedTextBox1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedTextBox();
            OrderPlaceTablePanel = new TableLayoutPanel();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            ItemsLabel = new Label();
            TotalAmountLabel = new Label();
            TotalTaxAmountLabel = new Label();
            TotalItemsAmountLabel = new Label();
            Total = new Label();
            TaxLabel = new Label();
            tableLayoutPanel4 = new TableLayoutPanel();
            rbTakeAway = new RadioButton();
            rbDineIn = new RadioButton();
            FlowPanelOrder = new FlowLayoutPanel();
            panel1 = new Panel();
            cboTableNumber = new ComboBox();
            label4 = new Label();
            OrderIDLabel = new Label();
            label1 = new Label();
            btnPlaceOrder = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            categoryRoundedPanel.SuspendLayout();
            roundedPanel1.SuspendLayout();
            OrderPlaceTablePanel.SuspendLayout();
            roundedPanel2.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(OrderPlaceTablePanel, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1200, 922);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(categoryRoundedPanel, 0, 1);
            tableLayoutPanel2.Controls.Add(menuFlowPanel, 0, 2);
            tableLayoutPanel2.Controls.Add(roundedPanel1, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(834, 916);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // categoryRoundedPanel
            // 
            categoryRoundedPanel.BackColor = Color.White;
            categoryRoundedPanel.Controls.Add(categoryFlowPanel);
            categoryRoundedPanel.Dock = DockStyle.Fill;
            categoryRoundedPanel.Location = new Point(3, 83);
            categoryRoundedPanel.Name = "categoryRoundedPanel";
            categoryRoundedPanel.Size = new Size(828, 54);
            categoryRoundedPanel.TabIndex = 0;
            // 
            // categoryFlowPanel
            // 
            categoryFlowPanel.AutoScroll = true;
            categoryFlowPanel.BackColor = Color.Transparent;
            categoryFlowPanel.Dock = DockStyle.Fill;
            categoryFlowPanel.FlowDirection = FlowDirection.TopDown;
            categoryFlowPanel.Location = new Point(0, 0);
            categoryFlowPanel.Name = "categoryFlowPanel";
            categoryFlowPanel.Padding = new Padding(20, 5, 10, 5);
            categoryFlowPanel.Size = new Size(828, 54);
            categoryFlowPanel.TabIndex = 0;
            // 
            // menuFlowPanel
            // 
            menuFlowPanel.AutoScroll = true;
            menuFlowPanel.BackColor = Color.White;
            menuFlowPanel.Dock = DockStyle.Fill;
            menuFlowPanel.Location = new Point(3, 143);
            menuFlowPanel.Name = "menuFlowPanel";
            menuFlowPanel.Size = new Size(828, 770);
            menuFlowPanel.TabIndex = 0;
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.White;
            roundedPanel1.Controls.Add(roundedButton1);
            roundedPanel1.Controls.Add(roundedTextBox1);
            roundedPanel1.Dock = DockStyle.Fill;
            roundedPanel1.Location = new Point(3, 3);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(828, 74);
            roundedPanel1.TabIndex = 1;
            // 
            // roundedButton1
            // 
            roundedButton1.BackColor = Color.White;
            roundedButton1.BackgroundColor = Color.White;
            roundedButton1.BorderColor = Color.FromArgb(236, 121, 5);
            roundedButton1.BorderRadius = 15;
            roundedButton1.BorderSize = 1;
            roundedButton1.FlatAppearance.BorderSize = 0;
            roundedButton1.FlatStyle = FlatStyle.Flat;
            roundedButton1.ForeColor = Color.White;
            roundedButton1.Image = Properties.Resources.zoom;
            roundedButton1.Location = new Point(662, 23);
            roundedButton1.Name = "roundedButton1";
            roundedButton1.Size = new Size(135, 30);
            roundedButton1.TabIndex = 11;
            roundedButton1.TextColor = Color.White;
            roundedButton1.UseVisualStyleBackColor = false;
            // 
            // roundedTextBox1
            // 
            roundedTextBox1.BackColor = Color.WhiteSmoke;
            roundedTextBox1.BorderColor = Color.Transparent;
            roundedTextBox1.BorderFocusColor = Color.Transparent;
            roundedTextBox1.BorderRadius = 15;
            roundedTextBox1.BorderSize = 0;
            roundedTextBox1.Location = new Point(29, 23);
            roundedTextBox1.Multiline = false;
            roundedTextBox1.Name = "roundedTextBox1";
            roundedTextBox1.Padding = new Padding(10, 7, 10, 7);
            roundedTextBox1.PasswordChar = false;
            roundedTextBox1.PlaceholderColor = Color.DimGray;
            roundedTextBox1.PlaceholderText = "Search Order Id";
            roundedTextBox1.Size = new Size(768, 30);
            roundedTextBox1.TabIndex = 12;
            roundedTextBox1.Texts = "";
            roundedTextBox1.UnderlinedStyle = false;
            // 
            // OrderPlaceTablePanel
            // 
            OrderPlaceTablePanel.BackColor = Color.Transparent;
            OrderPlaceTablePanel.ColumnCount = 1;
            OrderPlaceTablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            OrderPlaceTablePanel.Controls.Add(roundedPanel2, 0, 3);
            OrderPlaceTablePanel.Controls.Add(tableLayoutPanel4, 0, 1);
            OrderPlaceTablePanel.Controls.Add(FlowPanelOrder, 0, 2);
            OrderPlaceTablePanel.Controls.Add(panel1, 0, 0);
            OrderPlaceTablePanel.Controls.Add(btnPlaceOrder, 0, 4);
            OrderPlaceTablePanel.Dock = DockStyle.Fill;
            OrderPlaceTablePanel.Location = new Point(843, 3);
            OrderPlaceTablePanel.Name = "OrderPlaceTablePanel";
            OrderPlaceTablePanel.Padding = new Padding(5);
            OrderPlaceTablePanel.RowCount = 5;
            OrderPlaceTablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.11111F));
            OrderPlaceTablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 8.888889F));
            OrderPlaceTablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 61.11111F));
            OrderPlaceTablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 18.88889F));
            OrderPlaceTablePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            OrderPlaceTablePanel.Size = new Size(354, 916);
            OrderPlaceTablePanel.TabIndex = 0;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.White;
            roundedPanel2.Controls.Add(ItemsLabel);
            roundedPanel2.Controls.Add(TotalAmountLabel);
            roundedPanel2.Controls.Add(TotalTaxAmountLabel);
            roundedPanel2.Controls.Add(TotalItemsAmountLabel);
            roundedPanel2.Controls.Add(Total);
            roundedPanel2.Controls.Add(TaxLabel);
            roundedPanel2.Dock = DockStyle.Fill;
            roundedPanel2.Location = new Point(8, 693);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Size = new Size(338, 153);
            roundedPanel2.TabIndex = 3;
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
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(rbTakeAway, 1, 0);
            tableLayoutPanel4.Controls.Add(rbDineIn, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(8, 101);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.Padding = new Padding(10);
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(338, 69);
            tableLayoutPanel4.TabIndex = 1;
            // 
            // rbTakeAway
            // 
            rbTakeAway.AutoSize = true;
            rbTakeAway.Dock = DockStyle.Fill;
            rbTakeAway.Location = new Point(172, 13);
            rbTakeAway.Name = "rbTakeAway";
            rbTakeAway.Size = new Size(153, 43);
            rbTakeAway.TabIndex = 1;
            rbTakeAway.TabStop = true;
            rbTakeAway.Text = "Take-Away";
            rbTakeAway.UseVisualStyleBackColor = true;
            // 
            // rbDineIn
            // 
            rbDineIn.AutoSize = true;
            rbDineIn.Dock = DockStyle.Fill;
            rbDineIn.Location = new Point(13, 13);
            rbDineIn.Name = "rbDineIn";
            rbDineIn.Size = new Size(153, 43);
            rbDineIn.TabIndex = 0;
            rbDineIn.TabStop = true;
            rbDineIn.Text = "Dine-In";
            rbDineIn.UseVisualStyleBackColor = true;
            // 
            // FlowPanelOrder
            // 
            FlowPanelOrder.AutoScroll = true;
            FlowPanelOrder.BackColor = Color.WhiteSmoke;
            FlowPanelOrder.Dock = DockStyle.Fill;
            FlowPanelOrder.Location = new Point(8, 176);
            FlowPanelOrder.Name = "FlowPanelOrder";
            FlowPanelOrder.Size = new Size(338, 511);
            FlowPanelOrder.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(cboTableNumber);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(OrderIDLabel);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10, 5, 10, 5);
            panel1.Size = new Size(338, 87);
            panel1.TabIndex = 2;
            // 
            // cboTableNumber
            // 
            cboTableNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboTableNumber.FormattingEnabled = true;
            cboTableNumber.Location = new Point(204, 46);
            cboTableNumber.Name = "cboTableNumber";
            cboTableNumber.Size = new Size(121, 23);
            cboTableNumber.TabIndex = 5;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(280, 5);
            label4.Name = "label4";
            label4.Size = new Size(45, 21);
            label4.TabIndex = 4;
            label4.Text = "Table";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // OrderIDLabel
            // 
            OrderIDLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            OrderIDLabel.AutoSize = true;
            OrderIDLabel.FlatStyle = FlatStyle.Flat;
            OrderIDLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            OrderIDLabel.ForeColor = SystemColors.ActiveCaptionText;
            OrderIDLabel.Location = new Point(13, 46);
            OrderIDLabel.Name = "OrderIDLabel";
            OrderIDLabel.Size = new Size(19, 21);
            OrderIDLabel.TabIndex = 3;
            OrderIDLabel.Text = "#";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(13, 5);
            label1.Name = "label1";
            label1.Size = new Size(115, 21);
            label1.TabIndex = 2;
            label1.Text = "Current Orders";
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.BackColor = Color.FromArgb(236, 121, 5);
            btnPlaceOrder.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnPlaceOrder.BorderColor = Color.FromArgb(236, 121, 5);
            btnPlaceOrder.BorderRadius = 20;
            btnPlaceOrder.BorderSize = 0;
            btnPlaceOrder.Dock = DockStyle.Fill;
            btnPlaceOrder.FlatAppearance.BorderSize = 0;
            btnPlaceOrder.FlatStyle = FlatStyle.Flat;
            btnPlaceOrder.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlaceOrder.ForeColor = Color.White;
            btnPlaceOrder.Location = new Point(8, 852);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(338, 56);
            btnPlaceOrder.TabIndex = 4;
            btnPlaceOrder.Text = "Place Order";
            btnPlaceOrder.TextColor = Color.White;
            btnPlaceOrder.UseVisualStyleBackColor = false;
            // 
            // MenuControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "MenuControl";
            Size = new Size(1200, 922);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            categoryRoundedPanel.ResumeLayout(false);
            roundedPanel1.ResumeLayout(false);
            OrderPlaceTablePanel.ResumeLayout(false);
            roundedPanel2.ResumeLayout(false);
            roundedPanel2.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel roundedPanel1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Styled.RoundedPanel roundedPanel4;
        private Styled.RoundedPanel roundedPanel3;
        private Styled.RoundedPanel roundedPanel5;
        private FlowLayoutPanel categoryFlowPanel;
        private Styled.RoundedPanel OrderReplacingPanel;
        private TableLayoutPanel OrderPlaceTablePanel;
        private FlowLayoutPanel FlowPanelOrder;
        private TableLayoutPanel tableLayoutPanel4;
        private Styled.RoundedButton roundedButton1;
        private Panel panel1;
        private Label label4;
        private Label OrderIDLabel;
        private Label label1;
        private Styled.RoundedButton roundedButton3;
        private Styled.RoundedTextBox roundedTextBox1;
        private FlowLayoutPanel menuFlowPanel;
        private Styled.RoundedPanel roundedPanel2;
        private Label label8;
        private Label TotalItemsAmountLabel;
        private Label TaxAmountLabel;
        private Label ItemsTotalQuantityLabel;
        private Styled.RoundedPanel PricePanel;
        private Label label10;
        private Label TaxLabel;
        private Label TotalAmountLabel;
        private Label TotalTaxAmountLabel;
        private Label Total;
        private ComboBox cboTableNumber;
        private RadioButton rbDineIn;
        private RadioButton rbTakeAway;
        private Styled.RoundedPanel categoryRoundedPanel;
        private Styled.RoundedButton btnPlaceOrder;
        private Label ItemsLabel;
    }
}
