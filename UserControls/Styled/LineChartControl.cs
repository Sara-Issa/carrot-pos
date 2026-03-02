#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CarrotRestaurantPOS.UserControls.Styled
{
    public partial class LineChartControl : UserControl
    {
        private Chart chart = null!;

        [Browsable(false)]
        public Chart Chart => chart;

        public LineChartControl()
        {
            InitializeComponent(); // <-- This one stays (from Designer)
            ConfigureChart();
        }

        private void ConfigureChart()
        {
            chart = new Chart { Dock = DockStyle.Fill };
            this.Controls.Add(chart);

            var area = new ChartArea("LineArea");
            area.AxisX.Title = "Date";
            area.AxisY.Title = "Value";
            area.BackColor = Color.Transparent;
            chart.ChartAreas.Add(area);

            var legend = new Legend("LineLegend") { Docking = Docking.Bottom };
            chart.Legends.Add(legend);

            var series = new Series("Series1")
            {
                ChartType = SeriesChartType.Line,
                ChartArea = "LineArea",
                Legend = "LineLegend",
                BorderWidth = 2,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 6
            };
            chart.Series.Add(series);
        }

        public void SetData(IEnumerable<(DateTime X, double Y)> points)
        {
            var series = chart.Series["Series1"];
            series.Points.Clear();
            foreach (var pt in points)
            {
                series.Points.AddXY(pt.X, pt.Y);
            }
            chart.ChartAreas["LineArea"].RecalculateAxesScale();
        }
    }
}
