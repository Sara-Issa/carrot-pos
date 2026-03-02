namespace CarrotRestaurantPOS.UserControls
{
    partial class ReportsControl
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            dataGridView1 = new DataGridView();
            roundedPanel3 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            btnExport = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            btnFilter = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            roundedTextBox1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedTextBox();
            dtpStartDate = new CarrotRestaurantPOS.UserControls.Styled.RoundedDateTimePicker();
            dtpEndDate = new CarrotRestaurantPOS.UserControls.Styled.RoundedDateTimePicker();
            roundedPanel1.SuspendLayout();
            roundedPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            roundedPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // roundedPanel1
            // 
            roundedPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            roundedPanel1.BackColor = Color.White;
            roundedPanel1.Controls.Add(roundedPanel2);
            roundedPanel1.Controls.Add(roundedPanel3);
            roundedPanel1.Dock = DockStyle.Fill;
            roundedPanel1.Location = new Point(0, 0);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Padding = new Padding(15);
            roundedPanel1.ShadowOpacity = 0.2F;
            roundedPanel1.Size = new Size(1164, 668);
            roundedPanel1.TabIndex = 1;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.WhiteSmoke;
            roundedPanel2.Controls.Add(dataGridView1);
            roundedPanel2.Dock = DockStyle.Fill;
            roundedPanel2.Location = new Point(15, 123);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Padding = new Padding(50);
            roundedPanel2.ShadowEnabled = false;
            roundedPanel2.Size = new Size(1134, 530);
            roundedPanel2.TabIndex = 10;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.NullValue = null;
            dataGridViewCellStyle3.Padding = new Padding(3);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(254, 240, 225);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.Padding = new Padding(3);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(254, 240, 225);
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.GridColor = Color.Silver;
            dataGridView1.Location = new Point(50, 50);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ShowCellToolTips = false;
            dataGridView1.ShowEditingIcon = false;
            dataGridView1.Size = new Size(1034, 430);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // roundedPanel3
            // 
            roundedPanel3.BackColor = Color.White;
            roundedPanel3.Controls.Add(dtpEndDate);
            roundedPanel3.Controls.Add(btnExport);
            roundedPanel3.Controls.Add(btnFilter);
            roundedPanel3.Controls.Add(roundedTextBox1);
            roundedPanel3.Controls.Add(dtpStartDate);
            roundedPanel3.Dock = DockStyle.Top;
            roundedPanel3.Location = new Point(15, 15);
            roundedPanel3.Name = "roundedPanel3";
            roundedPanel3.Padding = new Padding(10);
            roundedPanel3.ShadowEnabled = false;
            roundedPanel3.Size = new Size(1134, 108);
            roundedPanel3.TabIndex = 11;
            // 
            // btnExport
            // 
            btnExport.AutoSize = true;
            btnExport.BackColor = Color.FromArgb(236, 121, 5);
            btnExport.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnExport.BorderColor = Color.FromArgb(236, 121, 5);
            btnExport.BorderRadius = 15;
            btnExport.BorderSize = 1;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(637, 39);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(130, 35);
            btnExport.TabIndex = 11;
            btnExport.Text = "Export to Excel";
            btnExport.TextColor = Color.White;
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.White;
            btnFilter.BackgroundColor = Color.White;
            btnFilter.BorderColor = Color.FromArgb(236, 121, 5);
            btnFilter.BorderRadius = 15;
            btnFilter.BorderSize = 1;
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.ForeColor = Color.White;
            btnFilter.Image = Properties.Resources.zoom;
            btnFilter.Location = new Point(482, 41);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(137, 30);
            btnFilter.TabIndex = 1;
            btnFilter.TextColor = Color.White;
            btnFilter.UseVisualStyleBackColor = false;
            // 
            // roundedTextBox1
            // 
            roundedTextBox1.BackColor = Color.WhiteSmoke;
            roundedTextBox1.BorderColor = Color.Transparent;
            roundedTextBox1.BorderFocusColor = Color.Transparent;
            roundedTextBox1.BorderRadius = 15;
            roundedTextBox1.BorderSize = 0;
            roundedTextBox1.Location = new Point(34, 41);
            roundedTextBox1.Multiline = false;
            roundedTextBox1.Name = "roundedTextBox1";
            roundedTextBox1.Padding = new Padding(10, 7, 10, 7);
            roundedTextBox1.PasswordChar = false;
            roundedTextBox1.PlaceholderColor = Color.DimGray;
            roundedTextBox1.PlaceholderText = "Search Order Id";
            roundedTextBox1.Size = new Size(585, 30);
            roundedTextBox1.TabIndex = 10;
            roundedTextBox1.Texts = "";
            roundedTextBox1.UnderlinedStyle = false;
            // 
            // dtpStartDate
            // 
            dtpStartDate.BorderColor = Color.White;
            dtpStartDate.BorderRadius = 15;
            dtpStartDate.BorderSize = 1;
            dtpStartDate.CalendarForeColor = Color.White;
            dtpStartDate.CalendarTitleBackColor = SystemColors.ControlLight;
            dtpStartDate.Font = new Font("Segoe UI", 9.5F);
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(814, 41);
            dtpStartDate.MinimumSize = new Size(0, 35);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(122, 35);
            dtpStartDate.SkinColor = Color.FromArgb(236, 121, 5);
            dtpStartDate.TabIndex = 9;
            dtpStartDate.TextColor = Color.White;
            dtpStartDate.ValueChanged += roundedDateTimePicker1_ValueChanged;
            // 
            // dtpEndDate
            // 
            dtpEndDate.BorderColor = Color.White;
            dtpEndDate.BorderRadius = 15;
            dtpEndDate.BorderSize = 1;
            dtpEndDate.CalendarForeColor = Color.White;
            dtpEndDate.CalendarTitleBackColor = SystemColors.ControlLight;
            dtpEndDate.Font = new Font("Segoe UI", 9.5F);
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(942, 41);
            dtpEndDate.MinimumSize = new Size(0, 35);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(122, 35);
            dtpEndDate.SkinColor = Color.FromArgb(236, 121, 5);
            dtpEndDate.TabIndex = 12;
            dtpEndDate.TextColor = Color.White;
            // 
            // ReportsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(roundedPanel1);
            Name = "ReportsControl";
            Size = new Size(1164, 668);
            roundedPanel1.ResumeLayout(false);
            roundedPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            roundedPanel3.ResumeLayout(false);
            roundedPanel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel roundedPanel1;
        private Styled.RoundedPanel roundedPanel2;
        private DataGridView dataGridView1;
        private Styled.RoundedPanel roundedPanel3;
        private Styled.RoundedButton btnExport;
        private Styled.RoundedButton btnFilter;
        private Styled.RoundedTextBox roundedTextBox1;
        private Styled.RoundedDateTimePicker dtpStartDate;
        private Styled.RoundedDateTimePicker dtpEndDate;
    }
}
