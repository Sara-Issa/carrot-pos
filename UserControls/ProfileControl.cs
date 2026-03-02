using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CarrotRestaurantPOS.Forms;

namespace CarrotRestaurantPOS.UserControls
{
    public partial class ProfileControl : UserControl
    {
        public ProfileControl()
        {
            InitializeComponent();
        }

        private void ProfileControl_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void roundedPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void roundedButton4_Click(object sender, EventArgs e)
        {
            // Get the instance of MainForm that is currently open
            Form mainForm = Application.OpenForms["MainForm"];
            if (mainForm != null)
            {
                mainForm.Close(); // Close the MainForm instance
            }

            // Show the login form
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

    }
}
