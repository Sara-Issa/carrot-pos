#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CarrotRestaurantPOS.UserControls.Styled
{
    public partial class DoughnutChartControl : UserControl
    {
        private Chart chart = null!;
        private Label centerLabel = null!;
        private Label titleLabel = null!;

        [Browsable(false)]
        public Chart Chart => chart;

        public DoughnutChartControl()
        {
            InitializeComponents();
            ConfigureChart();
        }

        private void InitializeComponents()
        {
            // Overall control styling.
            this.BackColor = Color.White;
            this.Padding = new Padding(15);

            // Title label (docked at the top).
            titleLabel = new Label
            {
                Text = "Total Income",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 30,
            };
            this.Controls.Add(titleLabel);

            // Chart control (with Palette set to None for custom coloring).
            chart = new Chart
            {
                //Dock = DockStyle.,
                BackColor = Color.White,
                Palette = ChartColorPalette.None,
                Padding = new Padding(10),
            };
            this.Controls.Add(chart);

            // Center label: instead of docking, we enable AutoSize
            // and position it manually so that it remains centered.
            centerLabel = new Label
            {
                Text = "$0",
                AutoSize = true,
                Font = new Font("Segoe UI", 30F, FontStyle.Bold),
                TextAlign = ContentAlignment.TopCenter,
                ForeColor = Color.Black,
                BackColor = Color.Transparent
            };
            // Add the label to the chart's Controls collection.
            chart.Controls.Add(centerLabel);
            centerLabel.BringToFront();

            // Subscribe to the chart's Resize event to keep the label centered.
            chart.Resize += Chart_Resize;
            Chart_Resize(chart, EventArgs.Empty); // Initial call to center the label.
        }

        private void Chart_Resize(object sender, EventArgs e)
        {
            // Set fixed size for the center label to avoid resizing issues
            centerLabel.Width = 100;
            centerLabel.Height = 40;

            // Recalculate its position based on the chart's center
            centerLabel.Location = new Point(
                (chart.ClientSize.Width - centerLabel.Width) / 2,
                (chart.ClientSize.Height - centerLabel.Height) / 2
            );
        }


        private void ConfigureChart()
        {
            // Clear any existing areas, series, or legends.
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Legends.Clear();

            // Configure the ChartArea.
            var area = new ChartArea("DoughnutArea")
            {
                BackColor = Color.Transparent
            };
            // Remove gridlines and labels.
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Enabled = false;
            area.AxisY.LabelStyle.Enabled = false;
            area.AxisX.LineWidth = 0;
            area.AxisY.LineWidth = 0;
            chart.ChartAreas.Add(area);

            // Configure the Legend.
            var legend = new Legend("DoughnutLegend")
            {
                Docking = Docking.Bottom,
                Font = new Font("Segoe UI", 9F),
                LegendStyle = LegendStyle.Row,
                IsTextAutoFit = true
            };
            chart.Legends.Add(legend);

            // Add and configure the Doughnut series.
            var series = new Series("Series1")
            {
                ChartType = SeriesChartType.Doughnut,
                ChartArea = "DoughnutArea",
                Legend = "DoughnutLegend",
                IsValueShownAsLabel = false,
                BorderWidth = 0
            };

            // Custom property: Increase the inner radius to create ample space.
            series["DoughnutRadius"] = "30"; // Adjust the value as needed.

            // Set palette to 'None' so that custom colors are applied.
            series.Palette = ChartColorPalette.None;
            series.Color = Color.Transparent;
            chart.Series.Add(series);
        }

        /// <summary>
        /// Sets the doughnut chart data and updates the center label.
        /// </summary>
        public void SetData(Dictionary<string, double> data)
        {
            var series = chart.Series["Series1"];
            series.Points.Clear();

            double total = 0;
            foreach (var kv in data)
                total += kv.Value;

            // Define custom colors in the desired order.
            var colors = new[]
            {
                Color.FromArgb(91, 207, 154),
                Color.FromArgb(247, 97, 97),
                Color.FromArgb(255, 197, 66)
            };
            int colorIndex = 0;

            foreach (var kv in data)
            {
                var pt = series.Points.Add(kv.Value);
                pt.LegendText = kv.Key;
                pt.Label = string.Empty;
                pt.Color = colors[colorIndex % colors.Length];
                pt.BorderColor = this.BackColor; // Use control's background for a clean border.
                pt.BorderWidth = 4;              // Provides a clean, rounded appearance.
                colorIndex++;
            }

            // Update the center label with the total value.
            centerLabel.Text = $"${total:F0}";

            // Re-center the label after updating text.
            Chart_Resize(chart, EventArgs.Empty);

            // Force the chart to redraw with the new data.
            chart.Invalidate();
        }
    }
}
