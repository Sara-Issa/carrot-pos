using CarrotRestaurantPOS.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace CarrotRestaurantPOS
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent(); // ⚡ Keep this as is// 🔥 Attach event after initialization
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            roundedProgressBar1.Increment(2);
            if (roundedProgressBar1.Value == 100)
            {
                // don't forget to stop the timer!
                timer1.Stop();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Hide();
            }
        }
    }
}
