using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using CarrotRestaurantPOS.UserControls.Management;

namespace CarrotRestaurantPOS.UserControls
{
    public partial class SettingsControl : System.Windows.Forms.UserControl
    {
        private const string connectionString =
           @"Server=;Database=;Integrated Security=True;TrustServerCertificate=True";

        public SettingsControl()
        {
            InitializeComponent();
            CategoryPanel.Visible = true;
            LoadCategoryData();
        }

        //categotry data grid cell content click event
        private void AddCategorybtn_Click(object sender, EventArgs e)
        {
            Form popupForm = new Form();
            popupForm.Text = "Add Category";
            //popupForm.FormBorderStyle = FormBorderStyle.None ; // Removes Minimize, Maximize, Close buttons
            popupForm.AutoScaleMode = AutoScaleMode.Font;
            popupForm.Size = new Size(500, 550); // Adjust size as needed
            popupForm.AutoScaleMode = AutoScaleMode.Dpi;
            // Put the form on the second screen if available
            popupForm.StartPosition = FormStartPosition.CenterScreen; // Center on the screen


            CategoryControl categoryControl = new CategoryControl
            {
                Dock = DockStyle.Fill
            };
            popupForm.Controls.Add(categoryControl);

            // Bring to front and show
            popupForm.TopMost = true;
            popupForm.Show();
        }



        private void categorybtn_Click(object sender, EventArgs e)
        {


            CategoryPanel.Visible = true;
            MenuPanel.Visible = false;
            ModifierPanel.Visible = false;
            DiscountPanel.Visible = false;
            TaxPanel.Visible = false;
            userPanel.Visible = false;

            LoadCategoryData();
        }


        private void LoadCategoryData()
        {

            string query = "SELECT * FROM categories"; // adjust columns as needed

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    categorrDataGrid.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load categories: " + ex.Message);
                }
            }
        }

        private void LoadDataIntoGrid(string query, DataGridView grid)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    grid.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load data: " + ex.Message);
                }
            }
        }


        private void AddMenubtn_Click(object sender, EventArgs e)
        {
            Form popupForm = new Form();
            popupForm.Text = "Add Menu";
            //popupForm.FormBorderStyle = FormBorderStyle.None ; // Removes Minimize, Maximize, Close buttons
            popupForm.AutoScaleMode = AutoScaleMode.Font;
            popupForm.Size = new Size(500, 650); // Adjust size as needed
            popupForm.AutoScaleMode = AutoScaleMode.Dpi;
            // Put the form on the second screen if available
            popupForm.StartPosition = FormStartPosition.CenterScreen; // Center on the screen


            MenuItemControl menuItemControl = new MenuItemControl
            {
                Dock = DockStyle.Fill
            };
            popupForm.Controls.Add(menuItemControl);

            // Bring to front and show
            popupForm.TopMost = true;
            popupForm.Show();
        }


        private void menubtn_Click(object sender, EventArgs e)
        {
            MenuPanel.Visible = true;
            CategoryPanel.Visible = false;
            ModifierPanel.Visible = false;
            DiscountPanel.Visible = false;
            TaxPanel.Visible = false;
            userPanel.Visible = false;

            LoadDataIntoGrid("SELECT * FROM  menu_items", MenuDataGrid); // use correct table name
        }


        private void modifierbtn_Click(object sender, EventArgs e)
        {
            ModifierPanel.Visible = true;
            CategoryPanel.Visible = false;
            MenuPanel.Visible = false;
            DiscountPanel.Visible = false;
            TaxPanel.Visible = false;
            userPanel.Visible = false;

            LoadDataIntoGrid("SELECT * FROM modifiers", ModifierDataGrid); // use correct table name
        }


        private void discountbtn_Click(object sender, EventArgs e)
        {
            DiscountPanel.Visible = true;
            CategoryPanel.Visible = false;
            MenuPanel.Visible = false;
            ModifierPanel.Visible = false;
            TaxPanel.Visible = false;
            userPanel.Visible = false;

            LoadDataIntoGrid("SELECT * FROM discounts", DiscountDataGrid); // use correct table name
        }


        private void taxbtn_Click(object sender, EventArgs e)
        {
            TaxPanel.Visible = true;
            CategoryPanel.Visible = false;
            MenuPanel.Visible = false;
            ModifierPanel.Visible = false;
            DiscountPanel.Visible = false;
            userPanel.Visible = false;

            LoadDataIntoGrid("SELECT * FROM tax_rules", TaxDataGrid); // use correct table name
        }


        private void usersbtn_Click(object sender, EventArgs e)
        {
            // Change text color to white for better contrast
            userPanel.Visible = true;
            CategoryPanel.Visible = false;
            MenuPanel.Visible = false;
            ModifierPanel.Visible = false;
            DiscountPanel.Visible = false;
            TaxPanel.Visible = false;

            LoadDataIntoGrid("SELECT * FROM users", dataGridView1); // use correct table name
        }

        private void AddUserbtn_Click(object sender, EventArgs e)
        {
            
        }
    }
}
