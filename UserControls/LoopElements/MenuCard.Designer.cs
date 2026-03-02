namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    partial class MenuCard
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
            MenuCardPanel = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel4 = new Panel();
            MenuItemStatus = new Label();
            panel3 = new Panel();
            label2 = new Label();
            panel2 = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            MenuCardPic = new CarrotRestaurantPOS.UserControls.Styled.RoundedPictureBox();
            MenuCardPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MenuCardPic).BeginInit();
            SuspendLayout();
            // 
            // MenuCardPanel
            // 
            MenuCardPanel.BackColor = Color.WhiteSmoke;
            MenuCardPanel.Controls.Add(tableLayoutPanel1);
            MenuCardPanel.CornerRadius = 25;
            MenuCardPanel.Dock = DockStyle.Fill;
            MenuCardPanel.Location = new Point(0, 0);
            MenuCardPanel.Name = "MenuCardPanel";
            MenuCardPanel.Padding = new Padding(15, 10, 15, 10);
            MenuCardPanel.ShadowOpacity = 0.1F;
            MenuCardPanel.ShadowSides = Styled.ShadowSides.Left | Styled.ShadowSides.Right | Styled.ShadowSides.Bottom;
            MenuCardPanel.ShadowSize = 12;
            MenuCardPanel.Size = new Size(262, 322);
            MenuCardPanel.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel4, 0, 3);
            tableLayoutPanel1.Controls.Add(panel3, 0, 2);
            tableLayoutPanel1.Controls.Add(panel2, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(15, 10);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(232, 302);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(MenuItemStatus);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 274);
            panel4.Name = "panel4";
            panel4.Size = new Size(226, 25);
            panel4.TabIndex = 3;
            // 
            // MenuItemStatus
            // 
            MenuItemStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MenuItemStatus.AutoSize = true;
            MenuItemStatus.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MenuItemStatus.ForeColor = Color.Gray;
            MenuItemStatus.Location = new Point(80, 6);
            MenuItemStatus.Name = "MenuItemStatus";
            MenuItemStatus.Size = new Size(53, 13);
            MenuItemStatus.TabIndex = 10;
            MenuItemStatus.Text = "Available";
            // 
            // panel3
            // 
            panel3.Controls.Add(label2);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 244);
            panel3.Name = "panel3";
            panel3.Size = new Size(226, 24);
            panel3.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Symbol", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(236, 121, 5);
            label2.Location = new Point(85, 3);
            label2.Name = "label2";
            label2.Size = new Size(44, 17);
            label2.TabIndex = 8;
            label2.Text = "$6.57";
            // 
            // panel2
            // 
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 199);
            panel2.Name = "panel2";
            panel2.Size = new Size(226, 39);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(36, 9);
            label1.Name = "label1";
            label1.Size = new Size(145, 21);
            label1.TabIndex = 8;
            label1.Text = "Menu Item Name";
            // 
            // panel1
            // 
            panel1.Controls.Add(MenuCardPic);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(226, 190);
            panel1.TabIndex = 0;
            // 
            // MenuCardPic
            // 
            MenuCardPic.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MenuCardPic.BackColor = Color.Transparent;
            MenuCardPic.BorderCapStyle = System.Drawing.Drawing2D.DashCap.Flat;
            MenuCardPic.BorderColor = Color.FromArgb(236, 121, 5);
            MenuCardPic.BorderColor2 = Color.FromArgb(236, 121, 5);
            MenuCardPic.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            MenuCardPic.BorderSize = 2;
            MenuCardPic.GradientAngle = 50F;
            MenuCardPic.Location = new Point(21, 3);
            MenuCardPic.Name = "MenuCardPic";
            MenuCardPic.Size = new Size(172, 172);
            MenuCardPic.SizeMode = PictureBoxSizeMode.StretchImage;
            MenuCardPic.TabIndex = 6;
            MenuCardPic.TabStop = false;
            // 
            // MenuCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(MenuCardPanel);
            Name = "MenuCard";
            Size = new Size(262, 322);
            MenuCardPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)MenuCardPic).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel MenuCardPanel;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Panel panel1;
        private Styled.RoundedPictureBox MenuCardPic;
        private Label label2;
        private Label label1;
        private Label MenuItemStatus;
    }
}
