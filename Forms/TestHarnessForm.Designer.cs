namespace CarrotRestaurantPOS.Forms
{
    partial class TestHarnessForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            roundedCheckBox1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedCheckBox();
            checkBox1 = new CheckBox();
            lineChartControl2 = new CarrotRestaurantPOS.UserControls.Styled.LineChartControl();
            doughnutChartControl1 = new CarrotRestaurantPOS.UserControls.Styled.DoughnutChartControl();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            roundedPictureBox1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPictureBox();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // roundedCheckBox1
            // 
            roundedCheckBox1.Appearance = Appearance.Button;
            roundedCheckBox1.AutoSize = true;
            roundedCheckBox1.FlatStyle = FlatStyle.Flat;
            roundedCheckBox1.Location = new Point(261, 120);
            roundedCheckBox1.MinimumSize = new Size(20, 20);
            roundedCheckBox1.Name = "roundedCheckBox1";
            roundedCheckBox1.Size = new Size(20, 20);
            roundedCheckBox1.TabIndex = 10;
            roundedCheckBox1.TextAlign = ContentAlignment.MiddleRight;
            roundedCheckBox1.TextImageRelation = TextImageRelation.ImageBeforeText;
            roundedCheckBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(317, 120);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(83, 19);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // lineChartControl2
            // 
            lineChartControl2.Location = new Point(134, 251);
            lineChartControl2.Name = "lineChartControl2";
            lineChartControl2.Size = new Size(316, 150);
            lineChartControl2.TabIndex = 8;
            lineChartControl2.Load += lineChartControl2_Load;
            // 
            // doughnutChartControl1
            // 
            doughnutChartControl1.BackColor = Color.White;
            doughnutChartControl1.Location = new Point(512, 26);
            doughnutChartControl1.Name = "doughnutChartControl1";
            doughnutChartControl1.Padding = new Padding(10);
            doughnutChartControl1.Size = new Size(268, 327);
            doughnutChartControl1.TabIndex = 7;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // roundedPictureBox1
            // 
            roundedPictureBox1.BorderCapStyle = System.Drawing.Drawing2D.DashCap.Flat;
            roundedPictureBox1.BorderColor = Color.RoyalBlue;
            roundedPictureBox1.BorderColor2 = Color.HotPink;
            roundedPictureBox1.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            roundedPictureBox1.BorderSize = 0;
            roundedPictureBox1.GradientAngle = 50F;
            roundedPictureBox1.Image = Properties.Resources.margherita_pizza;
            roundedPictureBox1.Location = new Point(406, 132);
            roundedPictureBox1.Name = "roundedPictureBox1";
            roundedPictureBox1.Size = new Size(100, 100);
            roundedPictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            roundedPictureBox1.TabIndex = 11;
            roundedPictureBox1.TabStop = false;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(22, 12);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(590, 300);
            chart1.TabIndex = 12;
            chart1.Text = "chart1";
            // 
            // TestHarnessForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chart1);
            Controls.Add(roundedPictureBox1);
            Controls.Add(roundedCheckBox1);
            Controls.Add(checkBox1);
            Controls.Add(lineChartControl2);
            Controls.Add(doughnutChartControl1);
            Name = "TestHarnessForm";
            Text = "TestHarnessForm";
            Load += TestHarnessForm_Load;
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private UserControls.Styled.RoundedCheckBox roundedCheckBox1;
        private CheckBox checkBox1;
        private UserControls.Styled.LineChartControl lineChartControl2;
        private UserControls.Styled.DoughnutChartControl doughnutChartControl1;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private UserControls.Styled.RoundedPictureBox roundedPictureBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}