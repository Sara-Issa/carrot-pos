using CarrotRestaurantPOS.UserControls.Styled;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarrotRestaurantPOS.Forms
{
    public partial class TestHarnessForm : Form
    {
        public TestHarnessForm()
        {
            InitializeComponent();  
        }

        private void lineChartControl2_Load(object sender, EventArgs e)
        {

        }

        private void TestHarnessForm_Load(object sender, EventArgs e)
        {
            // ✅ Doughnut chart data
            var sampleData = new Dictionary<string, double>
            {
                { "Food", 120 },
                { "Drink", 50 },
                { "Others", 30 }
            };

            doughnutChartControl1.SetData(sampleData);
            doughnutChartControl1.Refresh();

            // ✅ Line chart setup
            var chart = new LineChartControl
            {
                Dock = DockStyle.Top,
                Height = 200
            };

            var timeData = new List<(DateTime, double)>
            {
                (DateTime.Today.AddHours(11), 0),
                (DateTime.Today.AddHours(12), 60),
                (DateTime.Today.AddHours(13), 100),
                (DateTime.Today.AddHours(14), 156),
                (DateTime.Today.AddHours(15), 130),
                (DateTime.Today.AddHours(16), 80),
                (DateTime.Today.AddHours(17), 60),
                (DateTime.Today.AddHours(18), 90),
                (DateTime.Today.AddHours(19), 40),
            };

            chart.SetData(timeData);

            // ✅ Add to a valid container (replace with your actual panel if different)
            lineChartControl2.Controls.Add(chart); // or another panel you've placed in the designer
        }
    }
}
