using System.Windows.Forms;

namespace CarrotRestaurantPOS.UserControls
{
    partial class SettingsControl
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
            Styled.RoundedButton AddCategorybtn;
            tableLayoutPanel1 = new TableLayoutPanel();
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            usersbtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            taxbtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            discountbtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            modifierbtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            menubtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            categorybtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            parentPanel = new Panel();
            userPanel = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel13 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            dataGridView1 = new DataGridView();
            roundedPanel14 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            userLabel = new Label();
            AddUserbtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            TaxPanel = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel11 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            TaxDataGrid = new DataGridView();
            roundedPanel12 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            taxLabel = new Label();
            AddTaxbtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            DiscountPanel = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel9 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            DiscountDataGrid = new DataGridView();
            roundedPanel10 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            DiscountLabel = new Label();
            AddDiscountbtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            ModifierPanel = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel7 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            ModifierDataGrid = new DataGridView();
            roundedPanel8 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            modifierLabel = new Label();
            AddModifierbtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            MenuPanel = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel5 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            MenuDataGrid = new DataGridView();
            roundedPanel6 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            menulabel = new Label();
            AddMenubtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            CategoryPanel = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel4 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            categorrDataGrid = new DataGridView();
            roundedPanel3 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            categorylabel = new Label();
            AddCategorybtn = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            tableLayoutPanel1.SuspendLayout();
            roundedPanel1.SuspendLayout();
            parentPanel.SuspendLayout();
            userPanel.SuspendLayout();
            roundedPanel13.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            roundedPanel14.SuspendLayout();
            TaxPanel.SuspendLayout();
            roundedPanel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TaxDataGrid).BeginInit();
            roundedPanel12.SuspendLayout();
            DiscountPanel.SuspendLayout();
            roundedPanel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DiscountDataGrid).BeginInit();
            roundedPanel10.SuspendLayout();
            ModifierPanel.SuspendLayout();
            roundedPanel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ModifierDataGrid).BeginInit();
            roundedPanel8.SuspendLayout();
            MenuPanel.SuspendLayout();
            roundedPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MenuDataGrid).BeginInit();
            roundedPanel6.SuspendLayout();
            CategoryPanel.SuspendLayout();
            roundedPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)categorrDataGrid).BeginInit();
            roundedPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // AddCategorybtn
            // 
            AddCategorybtn.BackColor = Color.Transparent;
            AddCategorybtn.BackgroundColor = Color.Transparent;
            AddCategorybtn.BorderColor = Color.PaleVioletRed;
            AddCategorybtn.BorderRadius = 0;
            AddCategorybtn.BorderSize = 0;
            AddCategorybtn.FlatAppearance.BorderSize = 0;
            AddCategorybtn.FlatStyle = FlatStyle.Flat;
            AddCategorybtn.ForeColor = Color.Transparent;
            AddCategorybtn.Image = Properties.Resources.read_more;
            AddCategorybtn.Location = new Point(20, 3);
            AddCategorybtn.Name = "AddCategorybtn";
            AddCategorybtn.Size = new Size(36, 40);
            AddCategorybtn.TabIndex = 0;
            AddCategorybtn.TextColor = Color.Transparent;
            AddCategorybtn.UseMnemonic = false;
            AddCategorybtn.UseVisualStyleBackColor = false;
            AddCategorybtn.Click += AddCategorybtn_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.Controls.Add(roundedPanel1, 0, 0);
            tableLayoutPanel1.Controls.Add(parentPanel, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1117, 645);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.White;
            roundedPanel1.Controls.Add(usersbtn);
            roundedPanel1.Controls.Add(taxbtn);
            roundedPanel1.Controls.Add(discountbtn);
            roundedPanel1.Controls.Add(modifierbtn);
            roundedPanel1.Controls.Add(menubtn);
            roundedPanel1.Controls.Add(categorybtn);
            roundedPanel1.Dock = DockStyle.Fill;
            roundedPanel1.Location = new Point(3, 3);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Padding = new Padding(20);
            roundedPanel1.ShadowEnabled = false;
            roundedPanel1.Size = new Size(329, 639);
            roundedPanel1.TabIndex = 2;
            // 
            // usersbtn
            // 
            usersbtn.BackColor = Color.WhiteSmoke;
            usersbtn.BackgroundColor = Color.WhiteSmoke;
            usersbtn.BorderColor = Color.Peru;
            usersbtn.BorderRadius = 20;
            usersbtn.BorderSize = 0;
            usersbtn.FlatAppearance.BorderSize = 0;
            usersbtn.FlatStyle = FlatStyle.Flat;
            usersbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            usersbtn.ForeColor = Color.DimGray;
            usersbtn.Location = new Point(40, 391);
            usersbtn.Name = "usersbtn";
            usersbtn.Padding = new Padding(20, 0, 0, 0);
            usersbtn.RightToLeft = RightToLeft.Yes;
            usersbtn.Size = new Size(244, 35);
            usersbtn.TabIndex = 5;
            usersbtn.Text = "Users Management";
            usersbtn.TextAlign = ContentAlignment.MiddleRight;
            usersbtn.TextColor = Color.DimGray;
            usersbtn.UseVisualStyleBackColor = false;
            usersbtn.Click += usersbtn_Click;
            // 
            // taxbtn
            // 
            taxbtn.BackColor = Color.WhiteSmoke;
            taxbtn.BackgroundColor = Color.WhiteSmoke;
            taxbtn.BorderColor = Color.PaleVioletRed;
            taxbtn.BorderRadius = 20;
            taxbtn.BorderSize = 0;
            taxbtn.FlatAppearance.BorderSize = 0;
            taxbtn.FlatStyle = FlatStyle.Flat;
            taxbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            taxbtn.ForeColor = Color.DimGray;
            taxbtn.Location = new Point(40, 324);
            taxbtn.Name = "taxbtn";
            taxbtn.Padding = new Padding(20, 0, 0, 0);
            taxbtn.RightToLeft = RightToLeft.Yes;
            taxbtn.Size = new Size(244, 35);
            taxbtn.TabIndex = 4;
            taxbtn.Text = "Tax Button";
            taxbtn.TextAlign = ContentAlignment.MiddleRight;
            taxbtn.TextColor = Color.DimGray;
            taxbtn.UseVisualStyleBackColor = false;
            taxbtn.Click += taxbtn_Click;
            // 
            // discountbtn
            // 
            discountbtn.BackColor = Color.WhiteSmoke;
            discountbtn.BackgroundColor = Color.WhiteSmoke;
            discountbtn.BorderColor = Color.PaleVioletRed;
            discountbtn.BorderRadius = 20;
            discountbtn.BorderSize = 0;
            discountbtn.FlatAppearance.BorderSize = 0;
            discountbtn.FlatStyle = FlatStyle.Flat;
            discountbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            discountbtn.ForeColor = Color.DimGray;
            discountbtn.Location = new Point(40, 259);
            discountbtn.Name = "discountbtn";
            discountbtn.Padding = new Padding(20, 0, 0, 0);
            discountbtn.RightToLeft = RightToLeft.Yes;
            discountbtn.Size = new Size(244, 35);
            discountbtn.TabIndex = 3;
            discountbtn.Text = "Discount Management";
            discountbtn.TextAlign = ContentAlignment.MiddleRight;
            discountbtn.TextColor = Color.DimGray;
            discountbtn.UseVisualStyleBackColor = false;
            discountbtn.Click += discountbtn_Click;
            // 
            // modifierbtn
            // 
            modifierbtn.BackColor = Color.WhiteSmoke;
            modifierbtn.BackgroundColor = Color.WhiteSmoke;
            modifierbtn.BorderColor = Color.PaleVioletRed;
            modifierbtn.BorderRadius = 20;
            modifierbtn.BorderSize = 0;
            modifierbtn.FlatAppearance.BorderSize = 0;
            modifierbtn.FlatStyle = FlatStyle.Flat;
            modifierbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            modifierbtn.ForeColor = Color.DimGray;
            modifierbtn.Location = new Point(40, 196);
            modifierbtn.Name = "modifierbtn";
            modifierbtn.Padding = new Padding(20, 0, 0, 0);
            modifierbtn.RightToLeft = RightToLeft.Yes;
            modifierbtn.Size = new Size(244, 35);
            modifierbtn.TabIndex = 2;
            modifierbtn.Text = "Modifier Management";
            modifierbtn.TextAlign = ContentAlignment.MiddleRight;
            modifierbtn.TextColor = Color.DimGray;
            modifierbtn.UseVisualStyleBackColor = false;
            modifierbtn.Click += modifierbtn_Click;
            // 
            // menubtn
            // 
            menubtn.BackColor = Color.WhiteSmoke;
            menubtn.BackgroundColor = Color.WhiteSmoke;
            menubtn.BorderColor = Color.PaleVioletRed;
            menubtn.BorderRadius = 20;
            menubtn.BorderSize = 0;
            menubtn.FlatAppearance.BorderSize = 0;
            menubtn.FlatStyle = FlatStyle.Flat;
            menubtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            menubtn.ForeColor = Color.DimGray;
            menubtn.Location = new Point(40, 126);
            menubtn.Name = "menubtn";
            menubtn.Padding = new Padding(20, 0, 0, 0);
            menubtn.RightToLeft = RightToLeft.Yes;
            menubtn.Size = new Size(244, 35);
            menubtn.TabIndex = 1;
            menubtn.Text = "Menu Management";
            menubtn.TextAlign = ContentAlignment.MiddleRight;
            menubtn.TextColor = Color.DimGray;
            menubtn.UseVisualStyleBackColor = false;
            menubtn.Click += menubtn_Click;
            // 
            // categorybtn
            // 
            categorybtn.BackColor = Color.WhiteSmoke;
            categorybtn.BackgroundColor = Color.WhiteSmoke;
            categorybtn.BorderColor = Color.PaleVioletRed;
            categorybtn.BorderRadius = 20;
            categorybtn.BorderSize = 0;
            categorybtn.FlatAppearance.BorderSize = 0;
            categorybtn.FlatStyle = FlatStyle.Flat;
            categorybtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            categorybtn.ForeColor = Color.DimGray;
            categorybtn.Location = new Point(40, 60);
            categorybtn.Name = "categorybtn";
            categorybtn.Padding = new Padding(20, 0, 0, 0);
            categorybtn.RightToLeft = RightToLeft.Yes;
            categorybtn.Size = new Size(244, 35);
            categorybtn.TabIndex = 0;
            categorybtn.Text = "Category Management";
            categorybtn.TextAlign = ContentAlignment.MiddleRight;
            categorybtn.TextColor = Color.DimGray;
            categorybtn.UseVisualStyleBackColor = false;
            categorybtn.Click += categorybtn_Click;
            categorybtn.MouseHover += categorybtn_Click;
            // 
            // parentPanel
            // 
            parentPanel.BackColor = Color.Transparent;
            parentPanel.Controls.Add(userPanel);
            parentPanel.Controls.Add(TaxPanel);
            parentPanel.Controls.Add(DiscountPanel);
            parentPanel.Controls.Add(ModifierPanel);
            parentPanel.Controls.Add(MenuPanel);
            parentPanel.Controls.Add(CategoryPanel);
            parentPanel.Dock = DockStyle.Fill;
            parentPanel.Location = new Point(338, 3);
            parentPanel.Name = "parentPanel";
            parentPanel.Size = new Size(776, 639);
            parentPanel.TabIndex = 3;
            // 
            // userPanel
            // 
            userPanel.BackColor = Color.White;
            userPanel.Controls.Add(roundedPanel13);
            userPanel.Controls.Add(roundedPanel14);
            userPanel.Dock = DockStyle.Fill;
            userPanel.Location = new Point(0, 0);
            userPanel.Name = "userPanel";
            userPanel.Padding = new Padding(20);
            userPanel.ShadowOpacity = 0.2F;
            userPanel.ShadowSides = Styled.ShadowSides.Left | Styled.ShadowSides.Right | Styled.ShadowSides.Bottom;
            userPanel.ShadowSize = 15;
            userPanel.Size = new Size(776, 639);
            userPanel.TabIndex = 7;
            userPanel.Visible = false;
            // 
            // roundedPanel13
            // 
            roundedPanel13.BackColor = Color.White;
            roundedPanel13.Controls.Add(dataGridView1);
            roundedPanel13.Dock = DockStyle.Fill;
            roundedPanel13.Location = new Point(20, 70);
            roundedPanel13.Name = "roundedPanel13";
            roundedPanel13.Padding = new Padding(20);
            roundedPanel13.ShadowEnabled = false;
            roundedPanel13.Size = new Size(736, 549);
            roundedPanel13.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.GridColor = Color.Silver;
            dataGridView1.Location = new Point(20, 20);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ShowCellToolTips = false;
            dataGridView1.ShowEditingIcon = false;
            dataGridView1.Size = new Size(696, 509);
            dataGridView1.TabIndex = 0;
            // 
            // roundedPanel14
            // 
            roundedPanel14.BackColor = Color.FromArgb(236, 121, 5);
            roundedPanel14.Controls.Add(userLabel);
            roundedPanel14.Controls.Add(AddUserbtn);
            roundedPanel14.Dock = DockStyle.Top;
            roundedPanel14.Location = new Point(20, 20);
            roundedPanel14.Name = "roundedPanel14";
            roundedPanel14.ShadowEnabled = false;
            roundedPanel14.Size = new Size(736, 50);
            roundedPanel14.TabIndex = 2;
            // 
            // userLabel
            // 
            userLabel.AutoSize = true;
            userLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(546, 11);
            userLabel.Name = "userLabel";
            userLabel.Size = new Size(144, 21);
            userLabel.TabIndex = 1;
            userLabel.Text = "User Management";
            // 
            // AddUserbtn
            // 
            AddUserbtn.BackColor = Color.Transparent;
            AddUserbtn.BackgroundColor = Color.Transparent;
            AddUserbtn.BorderColor = Color.Transparent;
            AddUserbtn.BorderRadius = 0;
            AddUserbtn.BorderSize = 0;
            AddUserbtn.FlatAppearance.BorderSize = 0;
            AddUserbtn.FlatStyle = FlatStyle.Flat;
            AddUserbtn.ForeColor = Color.White;
            AddUserbtn.Image = Properties.Resources.read_more;
            AddUserbtn.Location = new Point(20, 7);
            AddUserbtn.Name = "AddUserbtn";
            AddUserbtn.Size = new Size(36, 32);
            AddUserbtn.TabIndex = 0;
            AddUserbtn.TextColor = Color.White;
            AddUserbtn.UseMnemonic = false;
            AddUserbtn.UseVisualStyleBackColor = false;
            AddUserbtn.Visible = false;
            AddUserbtn.Click += AddUserbtn_Click;
            // 
            // TaxPanel
            // 
            TaxPanel.BackColor = Color.White;
            TaxPanel.Controls.Add(roundedPanel11);
            TaxPanel.Controls.Add(roundedPanel12);
            TaxPanel.Dock = DockStyle.Fill;
            TaxPanel.Location = new Point(0, 0);
            TaxPanel.Name = "TaxPanel";
            TaxPanel.Padding = new Padding(20);
            TaxPanel.ShadowOpacity = 0.2F;
            TaxPanel.ShadowSides = Styled.ShadowSides.Left | Styled.ShadowSides.Right | Styled.ShadowSides.Bottom;
            TaxPanel.ShadowSize = 15;
            TaxPanel.Size = new Size(776, 639);
            TaxPanel.TabIndex = 6;
            TaxPanel.Visible = false;
            // 
            // roundedPanel11
            // 
            roundedPanel11.BackColor = Color.White;
            roundedPanel11.Controls.Add(TaxDataGrid);
            roundedPanel11.Dock = DockStyle.Fill;
            roundedPanel11.Location = new Point(20, 70);
            roundedPanel11.Name = "roundedPanel11";
            roundedPanel11.Padding = new Padding(20);
            roundedPanel11.ShadowEnabled = false;
            roundedPanel11.Size = new Size(736, 549);
            roundedPanel11.TabIndex = 3;
            // 
            // TaxDataGrid
            // 
            TaxDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TaxDataGrid.BackgroundColor = Color.White;
            TaxDataGrid.BorderStyle = BorderStyle.None;
            TaxDataGrid.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            TaxDataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            TaxDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TaxDataGrid.Dock = DockStyle.Fill;
            TaxDataGrid.GridColor = Color.Silver;
            TaxDataGrid.Location = new Point(20, 20);
            TaxDataGrid.Name = "TaxDataGrid";
            TaxDataGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            TaxDataGrid.RowHeadersVisible = false;
            TaxDataGrid.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            TaxDataGrid.RowTemplate.Height = 50;
            TaxDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            TaxDataGrid.ShowCellToolTips = false;
            TaxDataGrid.ShowEditingIcon = false;
            TaxDataGrid.Size = new Size(696, 509);
            TaxDataGrid.TabIndex = 0;
            // 
            // roundedPanel12
            // 
            roundedPanel12.BackColor = Color.FromArgb(236, 121, 5);
            roundedPanel12.Controls.Add(taxLabel);
            roundedPanel12.Controls.Add(AddTaxbtn);
            roundedPanel12.Dock = DockStyle.Top;
            roundedPanel12.Location = new Point(20, 20);
            roundedPanel12.Name = "roundedPanel12";
            roundedPanel12.ShadowEnabled = false;
            roundedPanel12.Size = new Size(736, 50);
            roundedPanel12.TabIndex = 2;
            // 
            // taxLabel
            // 
            taxLabel.AutoSize = true;
            taxLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            taxLabel.ForeColor = Color.White;
            taxLabel.Location = new Point(537, 11);
            taxLabel.Name = "taxLabel";
            taxLabel.Size = new Size(134, 21);
            taxLabel.TabIndex = 1;
            taxLabel.Text = "Tax Management";
            // 
            // AddTaxbtn
            // 
            AddTaxbtn.BackColor = Color.Transparent;
            AddTaxbtn.BackgroundColor = Color.Transparent;
            AddTaxbtn.BorderColor = Color.PaleVioletRed;
            AddTaxbtn.BorderRadius = 0;
            AddTaxbtn.BorderSize = 0;
            AddTaxbtn.FlatAppearance.BorderSize = 0;
            AddTaxbtn.FlatStyle = FlatStyle.Flat;
            AddTaxbtn.ForeColor = Color.White;
            AddTaxbtn.Image = Properties.Resources.read_more;
            AddTaxbtn.Location = new Point(20, 3);
            AddTaxbtn.Name = "AddTaxbtn";
            AddTaxbtn.Size = new Size(36, 40);
            AddTaxbtn.TabIndex = 0;
            AddTaxbtn.TextColor = Color.White;
            AddTaxbtn.UseVisualStyleBackColor = false;
            // 
            // DiscountPanel
            // 
            DiscountPanel.BackColor = Color.White;
            DiscountPanel.Controls.Add(roundedPanel9);
            DiscountPanel.Controls.Add(roundedPanel10);
            DiscountPanel.Dock = DockStyle.Fill;
            DiscountPanel.Location = new Point(0, 0);
            DiscountPanel.Name = "DiscountPanel";
            DiscountPanel.Padding = new Padding(20);
            DiscountPanel.ShadowOpacity = 0.2F;
            DiscountPanel.ShadowSides = Styled.ShadowSides.Left | Styled.ShadowSides.Right | Styled.ShadowSides.Bottom;
            DiscountPanel.ShadowSize = 15;
            DiscountPanel.Size = new Size(776, 639);
            DiscountPanel.TabIndex = 5;
            DiscountPanel.Visible = false;
            // 
            // roundedPanel9
            // 
            roundedPanel9.BackColor = Color.White;
            roundedPanel9.Controls.Add(DiscountDataGrid);
            roundedPanel9.Dock = DockStyle.Fill;
            roundedPanel9.Location = new Point(20, 70);
            roundedPanel9.Name = "roundedPanel9";
            roundedPanel9.Padding = new Padding(20);
            roundedPanel9.ShadowEnabled = false;
            roundedPanel9.Size = new Size(736, 549);
            roundedPanel9.TabIndex = 3;
            // 
            // DiscountDataGrid
            // 
            DiscountDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DiscountDataGrid.BackgroundColor = Color.White;
            DiscountDataGrid.BorderStyle = BorderStyle.None;
            DiscountDataGrid.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            DiscountDataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            DiscountDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DiscountDataGrid.Dock = DockStyle.Fill;
            DiscountDataGrid.GridColor = Color.Silver;
            DiscountDataGrid.Location = new Point(20, 20);
            DiscountDataGrid.Name = "DiscountDataGrid";
            DiscountDataGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            DiscountDataGrid.RowHeadersVisible = false;
            DiscountDataGrid.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            DiscountDataGrid.RowTemplate.Height = 50;
            DiscountDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DiscountDataGrid.ShowCellToolTips = false;
            DiscountDataGrid.ShowEditingIcon = false;
            DiscountDataGrid.Size = new Size(696, 509);
            DiscountDataGrid.TabIndex = 0;
            // 
            // roundedPanel10
            // 
            roundedPanel10.BackColor = Color.FromArgb(236, 121, 5);
            roundedPanel10.Controls.Add(DiscountLabel);
            roundedPanel10.Controls.Add(AddDiscountbtn);
            roundedPanel10.Dock = DockStyle.Top;
            roundedPanel10.Location = new Point(20, 20);
            roundedPanel10.Name = "roundedPanel10";
            roundedPanel10.ShadowEnabled = false;
            roundedPanel10.Size = new Size(736, 50);
            roundedPanel10.TabIndex = 2;
            // 
            // DiscountLabel
            // 
            DiscountLabel.AutoSize = true;
            DiscountLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DiscountLabel.ForeColor = Color.White;
            DiscountLabel.Location = new Point(537, 11);
            DiscountLabel.Name = "DiscountLabel";
            DiscountLabel.Size = new Size(175, 21);
            DiscountLabel.TabIndex = 1;
            DiscountLabel.Text = "Discount Management";
            // 
            // AddDiscountbtn
            // 
            AddDiscountbtn.BackColor = Color.Transparent;
            AddDiscountbtn.BackgroundColor = Color.Transparent;
            AddDiscountbtn.BorderColor = Color.PaleVioletRed;
            AddDiscountbtn.BorderRadius = 0;
            AddDiscountbtn.BorderSize = 0;
            AddDiscountbtn.FlatAppearance.BorderSize = 0;
            AddDiscountbtn.FlatStyle = FlatStyle.Flat;
            AddDiscountbtn.ForeColor = Color.White;
            AddDiscountbtn.Image = Properties.Resources.read_more;
            AddDiscountbtn.Location = new Point(3, 3);
            AddDiscountbtn.Name = "AddDiscountbtn";
            AddDiscountbtn.Size = new Size(69, 40);
            AddDiscountbtn.TabIndex = 0;
            AddDiscountbtn.TextColor = Color.White;
            AddDiscountbtn.UseVisualStyleBackColor = false;
            // 
            // ModifierPanel
            // 
            ModifierPanel.BackColor = Color.White;
            ModifierPanel.Controls.Add(roundedPanel7);
            ModifierPanel.Controls.Add(roundedPanel8);
            ModifierPanel.Dock = DockStyle.Fill;
            ModifierPanel.Location = new Point(0, 0);
            ModifierPanel.Name = "ModifierPanel";
            ModifierPanel.Padding = new Padding(20);
            ModifierPanel.ShadowOpacity = 0.2F;
            ModifierPanel.ShadowSides = Styled.ShadowSides.Left | Styled.ShadowSides.Right | Styled.ShadowSides.Bottom;
            ModifierPanel.ShadowSize = 15;
            ModifierPanel.Size = new Size(776, 639);
            ModifierPanel.TabIndex = 4;
            ModifierPanel.Visible = false;
            // 
            // roundedPanel7
            // 
            roundedPanel7.BackColor = Color.White;
            roundedPanel7.Controls.Add(ModifierDataGrid);
            roundedPanel7.Dock = DockStyle.Fill;
            roundedPanel7.Location = new Point(20, 70);
            roundedPanel7.Name = "roundedPanel7";
            roundedPanel7.Padding = new Padding(20);
            roundedPanel7.ShadowEnabled = false;
            roundedPanel7.Size = new Size(736, 549);
            roundedPanel7.TabIndex = 3;
            // 
            // ModifierDataGrid
            // 
            ModifierDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ModifierDataGrid.BackgroundColor = Color.White;
            ModifierDataGrid.BorderStyle = BorderStyle.None;
            ModifierDataGrid.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            ModifierDataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ModifierDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ModifierDataGrid.Dock = DockStyle.Fill;
            ModifierDataGrid.GridColor = Color.Silver;
            ModifierDataGrid.Location = new Point(20, 20);
            ModifierDataGrid.Name = "ModifierDataGrid";
            ModifierDataGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ModifierDataGrid.RowHeadersVisible = false;
            ModifierDataGrid.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ModifierDataGrid.RowTemplate.Height = 50;
            ModifierDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ModifierDataGrid.ShowCellToolTips = false;
            ModifierDataGrid.ShowEditingIcon = false;
            ModifierDataGrid.Size = new Size(696, 509);
            ModifierDataGrid.TabIndex = 0;
            // 
            // roundedPanel8
            // 
            roundedPanel8.BackColor = Color.FromArgb(236, 121, 5);
            roundedPanel8.Controls.Add(modifierLabel);
            roundedPanel8.Controls.Add(AddModifierbtn);
            roundedPanel8.Dock = DockStyle.Top;
            roundedPanel8.Location = new Point(20, 20);
            roundedPanel8.Name = "roundedPanel8";
            roundedPanel8.ShadowEnabled = false;
            roundedPanel8.Size = new Size(736, 50);
            roundedPanel8.TabIndex = 2;
            // 
            // modifierLabel
            // 
            modifierLabel.AutoSize = true;
            modifierLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            modifierLabel.ForeColor = Color.White;
            modifierLabel.Location = new Point(537, 11);
            modifierLabel.Name = "modifierLabel";
            modifierLabel.Size = new Size(175, 21);
            modifierLabel.TabIndex = 1;
            modifierLabel.Text = "Modifier Management";
            // 
            // AddModifierbtn
            // 
            AddModifierbtn.BackColor = Color.Transparent;
            AddModifierbtn.BackgroundColor = Color.Transparent;
            AddModifierbtn.BorderColor = Color.PaleVioletRed;
            AddModifierbtn.BorderRadius = 0;
            AddModifierbtn.BorderSize = 0;
            AddModifierbtn.FlatAppearance.BorderSize = 0;
            AddModifierbtn.FlatStyle = FlatStyle.Flat;
            AddModifierbtn.ForeColor = Color.White;
            AddModifierbtn.Image = Properties.Resources.read_more;
            AddModifierbtn.Location = new Point(20, 3);
            AddModifierbtn.Name = "AddModifierbtn";
            AddModifierbtn.Size = new Size(36, 40);
            AddModifierbtn.TabIndex = 0;
            AddModifierbtn.TextColor = Color.White;
            AddModifierbtn.UseVisualStyleBackColor = false;
            // 
            // MenuPanel
            // 
            MenuPanel.BackColor = Color.White;
            MenuPanel.Controls.Add(roundedPanel5);
            MenuPanel.Controls.Add(roundedPanel6);
            MenuPanel.Dock = DockStyle.Fill;
            MenuPanel.Location = new Point(0, 0);
            MenuPanel.Name = "MenuPanel";
            MenuPanel.Padding = new Padding(20);
            MenuPanel.ShadowOpacity = 0.2F;
            MenuPanel.ShadowSides = Styled.ShadowSides.Left | Styled.ShadowSides.Right | Styled.ShadowSides.Bottom;
            MenuPanel.ShadowSize = 15;
            MenuPanel.Size = new Size(776, 639);
            MenuPanel.TabIndex = 3;
            MenuPanel.Visible = false;
            // 
            // roundedPanel5
            // 
            roundedPanel5.BackColor = Color.White;
            roundedPanel5.Controls.Add(MenuDataGrid);
            roundedPanel5.Dock = DockStyle.Fill;
            roundedPanel5.Location = new Point(20, 70);
            roundedPanel5.Name = "roundedPanel5";
            roundedPanel5.Padding = new Padding(20);
            roundedPanel5.ShadowEnabled = false;
            roundedPanel5.Size = new Size(736, 549);
            roundedPanel5.TabIndex = 3;
            // 
            // MenuDataGrid
            // 
            MenuDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MenuDataGrid.BackgroundColor = Color.White;
            MenuDataGrid.BorderStyle = BorderStyle.None;
            MenuDataGrid.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            MenuDataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            MenuDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            MenuDataGrid.Dock = DockStyle.Fill;
            MenuDataGrid.GridColor = Color.Silver;
            MenuDataGrid.Location = new Point(20, 20);
            MenuDataGrid.Name = "MenuDataGrid";
            MenuDataGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            MenuDataGrid.RowHeadersVisible = false;
            MenuDataGrid.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            MenuDataGrid.RowTemplate.Height = 50;
            MenuDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            MenuDataGrid.ShowCellToolTips = false;
            MenuDataGrid.ShowEditingIcon = false;
            MenuDataGrid.Size = new Size(696, 509);
            MenuDataGrid.TabIndex = 0;
            // 
            // roundedPanel6
            // 
            roundedPanel6.BackColor = Color.FromArgb(236, 121, 5);
            roundedPanel6.Controls.Add(menulabel);
            roundedPanel6.Controls.Add(AddMenubtn);
            roundedPanel6.Dock = DockStyle.Top;
            roundedPanel6.Location = new Point(20, 20);
            roundedPanel6.Name = "roundedPanel6";
            roundedPanel6.ShadowEnabled = false;
            roundedPanel6.Size = new Size(736, 50);
            roundedPanel6.TabIndex = 2;
            // 
            // menulabel
            // 
            menulabel.AutoSize = true;
            menulabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menulabel.ForeColor = Color.White;
            menulabel.Location = new Point(537, 11);
            menulabel.Name = "menulabel";
            menulabel.Size = new Size(153, 21);
            menulabel.TabIndex = 1;
            menulabel.Text = "Menu Management";
            // 
            // AddMenubtn
            // 
            AddMenubtn.BackColor = Color.Transparent;
            AddMenubtn.BackgroundColor = Color.Transparent;
            AddMenubtn.BorderColor = Color.PaleVioletRed;
            AddMenubtn.BorderRadius = 0;
            AddMenubtn.BorderSize = 0;
            AddMenubtn.FlatAppearance.BorderSize = 0;
            AddMenubtn.FlatStyle = FlatStyle.Flat;
            AddMenubtn.ForeColor = Color.White;
            AddMenubtn.Image = Properties.Resources.read_more;
            AddMenubtn.Location = new Point(20, 3);
            AddMenubtn.Name = "AddMenubtn";
            AddMenubtn.Size = new Size(36, 40);
            AddMenubtn.TabIndex = 0;
            AddMenubtn.TextColor = Color.White;
            AddMenubtn.UseVisualStyleBackColor = false;
            AddMenubtn.Click += AddMenubtn_Click;
            // 
            // CategoryPanel
            // 
            CategoryPanel.BackColor = Color.White;
            CategoryPanel.Controls.Add(roundedPanel4);
            CategoryPanel.Controls.Add(roundedPanel3);
            CategoryPanel.Dock = DockStyle.Fill;
            CategoryPanel.Location = new Point(0, 0);
            CategoryPanel.Name = "CategoryPanel";
            CategoryPanel.Padding = new Padding(20);
            CategoryPanel.ShadowOpacity = 0.2F;
            CategoryPanel.ShadowSides = Styled.ShadowSides.Left | Styled.ShadowSides.Right | Styled.ShadowSides.Bottom;
            CategoryPanel.ShadowSize = 15;
            CategoryPanel.Size = new Size(776, 639);
            CategoryPanel.TabIndex = 2;
            CategoryPanel.Visible = false;
            // 
            // roundedPanel4
            // 
            roundedPanel4.BackColor = Color.White;
            roundedPanel4.Controls.Add(categorrDataGrid);
            roundedPanel4.Dock = DockStyle.Fill;
            roundedPanel4.Location = new Point(20, 70);
            roundedPanel4.Name = "roundedPanel4";
            roundedPanel4.Padding = new Padding(20);
            roundedPanel4.ShadowEnabled = false;
            roundedPanel4.Size = new Size(736, 549);
            roundedPanel4.TabIndex = 3;
            // 
            // categorrDataGrid
            // 
            categorrDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            categorrDataGrid.BackgroundColor = Color.White;
            categorrDataGrid.BorderStyle = BorderStyle.None;
            categorrDataGrid.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            categorrDataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            categorrDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            categorrDataGrid.Dock = DockStyle.Fill;
            categorrDataGrid.GridColor = Color.Silver;
            categorrDataGrid.Location = new Point(20, 20);
            categorrDataGrid.Name = "categorrDataGrid";
            categorrDataGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            categorrDataGrid.RowHeadersVisible = false;
            categorrDataGrid.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            categorrDataGrid.RowTemplate.Height = 50;
            categorrDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            categorrDataGrid.ShowCellToolTips = false;
            categorrDataGrid.ShowEditingIcon = false;
            categorrDataGrid.Size = new Size(696, 509);
            categorrDataGrid.TabIndex = 0;
            // 
            // roundedPanel3
            // 
            roundedPanel3.BackColor = Color.FromArgb(236, 121, 5);
            roundedPanel3.Controls.Add(categorylabel);
            roundedPanel3.Controls.Add(AddCategorybtn);
            roundedPanel3.Dock = DockStyle.Top;
            roundedPanel3.Location = new Point(20, 20);
            roundedPanel3.Name = "roundedPanel3";
            roundedPanel3.ShadowEnabled = false;
            roundedPanel3.Size = new Size(736, 50);
            roundedPanel3.TabIndex = 2;
            // 
            // categorylabel
            // 
            categorylabel.AutoSize = true;
            categorylabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            categorylabel.ForeColor = Color.White;
            categorylabel.Location = new Point(537, 11);
            categorylabel.Name = "categorylabel";
            categorylabel.Size = new Size(179, 21);
            categorylabel.TabIndex = 1;
            categorylabel.Text = "Category Management";
            // 
            // SettingsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(tableLayoutPanel1);
            Name = "SettingsControl";
            Size = new Size(1117, 645);
            tableLayoutPanel1.ResumeLayout(false);
            roundedPanel1.ResumeLayout(false);
            parentPanel.ResumeLayout(false);
            userPanel.ResumeLayout(false);
            roundedPanel13.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            roundedPanel14.ResumeLayout(false);
            roundedPanel14.PerformLayout();
            TaxPanel.ResumeLayout(false);
            roundedPanel11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)TaxDataGrid).EndInit();
            roundedPanel12.ResumeLayout(false);
            roundedPanel12.PerformLayout();
            DiscountPanel.ResumeLayout(false);
            roundedPanel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DiscountDataGrid).EndInit();
            roundedPanel10.ResumeLayout(false);
            roundedPanel10.PerformLayout();
            ModifierPanel.ResumeLayout(false);
            roundedPanel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ModifierDataGrid).EndInit();
            roundedPanel8.ResumeLayout(false);
            roundedPanel8.PerformLayout();
            MenuPanel.ResumeLayout(false);
            roundedPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)MenuDataGrid).EndInit();
            roundedPanel6.ResumeLayout(false);
            roundedPanel6.PerformLayout();
            CategoryPanel.ResumeLayout(false);
            roundedPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)categorrDataGrid).EndInit();
            roundedPanel3.ResumeLayout(false);
            roundedPanel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Styled.RoundedPanel roundedPanel1;
        private Styled.RoundedButton modifierbtn;
        private Styled.RoundedButton menubtn;
        private Styled.RoundedButton categorybtn;
        private Styled.RoundedButton usersbtn;
        private Styled.RoundedButton taxbtn;
        private Styled.RoundedButton discountbtn;
        private Panel parentPanel;
        private Styled.RoundedPanel CategoryPanel;
        private Styled.RoundedPanel roundedPanel4;
        private DataGridView categorrDataGrid;
        private Styled.RoundedPanel roundedPanel3;
        private Label categorylabel;
        private Styled.RoundedButton AddCategorybtn;
        private Styled.RoundedPanel MenuPanel;
        private Styled.RoundedPanel roundedPanel5;
        private DataGridView MenuDataGrid;
        private Styled.RoundedPanel roundedPanel6;
        private Label menulabel;
        private Styled.RoundedButton addMenubtn;
        private Styled.RoundedPanel DiscountPanel;
        private Styled.RoundedPanel roundedPanel9;
        private DataGridView DiscountDataGrid;
        private Styled.RoundedPanel roundedPanel10;
        private Label DiscountLabel;
        private Styled.RoundedButton AddDiscountbtn;
        private Styled.RoundedPanel ModifierPanel;
        private Styled.RoundedPanel roundedPanel7;
        private DataGridView ModifierDataGrid;
        private Styled.RoundedPanel roundedPanel8;
        private Label modifierLabel;
        private Styled.RoundedButton AddModifierbtn;
        private Styled.RoundedPanel userPanel;
        private Styled.RoundedPanel roundedPanel13;
        private DataGridView dataGridView1;
        private Styled.RoundedPanel roundedPanel14;
        private Label userLabel;
        private Styled.RoundedButton AddUserbtn;
        private Styled.RoundedPanel TaxPanel;
        private Styled.RoundedPanel roundedPanel11;
        private DataGridView TaxDataGrid;
        private Styled.RoundedPanel roundedPanel12;
        private Label taxLabel;
        private Styled.RoundedButton AddTaxbtn;
        private Styled.RoundedButton AddMenubtn;
    }
}
