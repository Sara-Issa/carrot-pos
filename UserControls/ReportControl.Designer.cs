namespace CarrotRestaurantPOS.UserControls
{
    partial class ReportControl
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            tableLayoutPanel1 = new TableLayoutPanel();
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            roundedPanel5 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel4 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel3 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tableLayoutPanel1.SuspendLayout();
            roundedPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            roundedPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart2).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.Controls.Add(roundedPanel1, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1178, 697);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.DarkBlue;
            roundedPanel1.Controls.Add(chart2);
            roundedPanel1.Dock = DockStyle.Fill;
            roundedPanel1.Location = new Point(3, 3);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Padding = new Padding(20);
            roundedPanel1.ShadowEnabled = false;
            roundedPanel1.Size = new Size(347, 691);
            roundedPanel1.TabIndex = 2;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(roundedPanel5, 0, 3);
            tableLayoutPanel2.Controls.Add(roundedPanel4, 0, 2);
            tableLayoutPanel2.Controls.Add(roundedPanel3, 0, 1);
            tableLayoutPanel2.Controls.Add(roundedPanel2, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(356, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 4;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.Size = new Size(819, 691);
            tableLayoutPanel2.TabIndex = 3;
            // 
            // roundedPanel5
            // 
            roundedPanel5.BackColor = Color.Teal;
            roundedPanel5.Dock = DockStyle.Fill;
            roundedPanel5.Location = new Point(3, 451);
            roundedPanel5.Name = "roundedPanel5";
            roundedPanel5.Padding = new Padding(20, 5, 20, 20);
            roundedPanel5.ShadowEnabled = false;
            roundedPanel5.Size = new Size(813, 237);
            roundedPanel5.TabIndex = 6;
            // 
            // roundedPanel4
            // 
            roundedPanel4.BackColor = Color.White;
            roundedPanel4.Controls.Add(chart1);
            roundedPanel4.Dock = DockStyle.Fill;
            roundedPanel4.Location = new Point(3, 175);
            roundedPanel4.Name = "roundedPanel4";
            roundedPanel4.Padding = new Padding(20, 5, 20, 5);
            roundedPanel4.ShadowEnabled = false;
            roundedPanel4.Size = new Size(813, 270);
            roundedPanel4.TabIndex = 5;
            // 
            // roundedPanel3
            // 
            roundedPanel3.BackColor = Color.MediumPurple;
            roundedPanel3.Dock = DockStyle.Fill;
            roundedPanel3.Location = new Point(3, 72);
            roundedPanel3.Name = "roundedPanel3";
            roundedPanel3.Padding = new Padding(20, 5, 20, 5);
            roundedPanel3.ShadowEnabled = false;
            roundedPanel3.Size = new Size(813, 97);
            roundedPanel3.TabIndex = 4;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.Goldenrod;
            roundedPanel2.CornerRadius = 10;
            roundedPanel2.Dock = DockStyle.Fill;
            roundedPanel2.Location = new Point(3, 3);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Padding = new Padding(20, 20, 20, 5);
            roundedPanel2.ShadowEnabled = false;
            roundedPanel2.Size = new Size(813, 63);
            roundedPanel2.TabIndex = 3;
            // 
            // chart1
            // 
            chart1.BackColor = Color.Transparent;
            chart1.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.AxisX.Interval = 1D;
            chartArea2.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea2.AxisX.Title = "Time";
            chartArea2.AxisY.Interval = 50D;
            chartArea2.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea2.AxisY.Title = "Sales";
            chartArea2.BackColor = Color.White;
            chartArea2.BorderColor = Color.White;
            chartArea2.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea2);
            chart1.Dock = DockStyle.Fill;
            legend2.Enabled = false;
            legend2.Name = "Legend1";
            chart1.Legends.Add(legend2);
            chart1.Location = new Point(20, 5);
            chart1.Name = "chart1";
            series2.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.TopBottom;
            series2.BackSecondaryColor = Color.White;
            series2.BorderWidth = 3;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.SplineArea;
            series2.Color = Color.FromArgb(236, 121, 5);
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart1.Series.Add(series2);
            chart1.Size = new Size(773, 260);
            chart1.TabIndex = 0;
            chart1.Text = "chart1";
            // 
            // chart2
            // 
            chartArea1.Name = "ChartArea1";
            chart2.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            chart2.Legends.Add(legend1);
            chart2.Location = new Point(47, 112);
            chart2.Name = "chart2";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart2.Series.Add(series1);
            chart2.Size = new Size(300, 300);
            chart2.TabIndex = 0;
            chart2.Text = "chart2";
            // 
            // ReportControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "ReportControl";
            Size = new Size(1178, 697);
            Load += ReportControl_Load;
            tableLayoutPanel1.ResumeLayout(false);
            roundedPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            roundedPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Styled.RoundedPanel roundedPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Styled.RoundedPanel roundedPanel5;
        private Styled.RoundedPanel roundedPanel4;
        private Styled.RoundedPanel roundedPanel3;
        private Styled.RoundedPanel roundedPanel2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
    }
}
