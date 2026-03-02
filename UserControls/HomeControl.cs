using CarrotRestaurantPOS.UserControls.Styled;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient; // Ensure you have the Microsoft.Data.SqlClient package installed

namespace CarrotRestaurantPOS.UserControls
{
    public partial class HomeControl : UserControl
    {
        private const string connectionString =
           @"Server=;Database=;Integrated Security=True;TrustServerCertificate=True";

        public HomeControl()
        {
            InitializeComponent();
            this.Load += HomeControl_Load;

        }

        private void HomeControl_Load(object sender, EventArgs e)
        {
            // Load actual data into the charts.
            LoadDailySalesData();
            LoadDonutChartData();

        }


        private void LoadDailySalesData()
        {
            // Query to group payment amounts by date.
            string query = @"
                SELECT 
                   CONVERT(date, paid_at) AS SalesDate, 
                   SUM(amount) AS TotalSales 
                FROM payments 
                GROUP BY CONVERT(date, paid_at)
                ORDER BY SalesDate";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    dt.Load(cmd.ExecuteReader());
                }
            }

            // Clear the existing chart points.
            chart1.Series["Series1"].Points.Clear();

            // Add each daily sales point to the chart.
            foreach (DataRow row in dt.Rows)
            {
                DateTime date = Convert.ToDateTime(row["SalesDate"]);
                double totalSales = Convert.ToDouble(row["TotalSales"]);
                chart1.Series["Series1"].Points.AddXY(date.ToShortDateString(), totalSales);
            }
        }

        
        private void LoadDonutChartData()
        {
            double totalIncome = 0;
            double totalDiscount = 0;
            double totalTax = 0;

            // Total Income from payments.
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string queryIncome = "SELECT SUM(amount) FROM payments";
                using (SqlCommand cmd = new SqlCommand(queryIncome, con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                        totalIncome = Convert.ToDouble(result);
                }
            }

            // Total Discount by joining payments and discounts.
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string queryDiscount = @"
                    SELECT SUM((d.rate/100.0) * p.amount) 
                    FROM payments p 
                    INNER JOIN discounts d ON p.discount_id = d.discount_id";
                using (SqlCommand cmd = new SqlCommand(queryDiscount, con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                        totalDiscount = Convert.ToDouble(result);
                }
            }

            // Total Tax by joining payments and tax_rules.
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string queryTax = @"
                    SELECT SUM((t.rate/100.0) * p.amount) 
                    FROM payments p 
                    INNER JOIN tax_rules t ON p.tax_id = t.tax_id";
                using (SqlCommand cmd = new SqlCommand(queryTax, con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                        totalTax = Convert.ToDouble(result);
                }
            }

            
        }

    }
}
