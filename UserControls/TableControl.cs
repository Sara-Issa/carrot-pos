#nullable disable

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CarrotRestaurantPOS.UserControls.Styled;

namespace CarrotRestaurantPOS.UserControls
{
    public partial class TableControl : UserControl
    {
        public TableControl()
        {
            InitializeComponent();
            this.flowLayoutPanelRooms.Visible = false;
        }

        private void TableControl_Load(object sender, EventArgs e)
        {

        }

        private void roundedButton6_Click(object sender, EventArgs e)
        {
            chooselabel.Text = "Choose a Table";
            this.flowLayoutPanelTables.Visible = true;
            this.flowLayoutPanelRooms.Visible = false;
        }

        private void roundedButton7_Click(object sender, EventArgs e)
        {
            chooselabel.Text = "Choose a Room";
            this.flowLayoutPanelRooms.Visible = true;
            this.flowLayoutPanelTables.Visible = false;
        }
    }
}
