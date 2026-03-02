namespace CarrotRestaurantPOS.UserControls
{
    partial class HistoryControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            dataGridView1 = new DataGridView();
            roundedPanel3 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            btnExport = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            btnFilter = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            roundedTextBox1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedTextBox();
            roundedDateTimePicker1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedDateTimePicker();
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
            roundedPanel1.Size = new Size(1117, 656);
            roundedPanel1.TabIndex = 0;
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
            roundedPanel2.Size = new Size(1087, 518);
            roundedPanel2.TabIndex = 10;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.Padding = new Padding(3);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(254, 240, 225);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new Padding(3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(254, 240, 225);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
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
            dataGridView1.Size = new Size(987, 418);
            dataGridView1.TabIndex = 0;
            // 
            // roundedPanel3
            // 
            roundedPanel3.BackColor = Color.White;
            roundedPanel3.Controls.Add(btnExport);
            roundedPanel3.Controls.Add(btnFilter);
            roundedPanel3.Controls.Add(roundedTextBox1);
            roundedPanel3.Controls.Add(roundedDateTimePicker1);
            roundedPanel3.Dock = DockStyle.Top;
            roundedPanel3.Location = new Point(15, 15);
            roundedPanel3.Name = "roundedPanel3";
            roundedPanel3.Padding = new Padding(10);
            roundedPanel3.ShadowEnabled = false;
            roundedPanel3.Size = new Size(1087, 108);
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
            btnExport.Location = new Point(691, 36);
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
            // roundedDateTimePicker1
            // 
            roundedDateTimePicker1.BorderColor = Color.White;
            roundedDateTimePicker1.BorderRadius = 15;
            roundedDateTimePicker1.BorderSize = 1;
            roundedDateTimePicker1.CalendarForeColor = Color.White;
            roundedDateTimePicker1.CalendarTitleBackColor = SystemColors.ControlLight;
            roundedDateTimePicker1.Font = new Font("Segoe UI", 9.5F);
            roundedDateTimePicker1.Location = new Point(846, 36);
            roundedDateTimePicker1.MinimumSize = new Size(0, 35);
            roundedDateTimePicker1.Name = "roundedDateTimePicker1";
            roundedDateTimePicker1.Size = new Size(191, 35);
            roundedDateTimePicker1.SkinColor = Color.FromArgb(236, 121, 5);
            roundedDateTimePicker1.TabIndex = 9;
            roundedDateTimePicker1.TextColor = Color.White;
            // 
            // HistoryControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(roundedPanel1);
            Name = "HistoryControl";
            Size = new Size(1117, 656);
            Load += HistoryControl_Load;
            roundedPanel1.ResumeLayout(false);
            roundedPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            roundedPanel3.ResumeLayout(false);
            roundedPanel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel roundedPanel1;
        private Styled.RoundedDateTimePicker roundedDateTimePicker1;
        private Styled.RoundedPanel roundedPanel3;
        private Styled.RoundedPanel roundedPanel2;
        private DataGridView dataGridView1;
        private Styled.RoundedButton btnFilter;
        private Styled.RoundedTextBox roundedTextBox1;
        private Styled.RoundedButton btnExport;
    }
}
