using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarrotRestaurantPOS.Forms
{
    
    public partial class LoginForm : Form
    {
        SqlConnection con = new SqlConnection(@"Server=SARA\MSSQLSERVER01;Database=CarrotPOS;Integrated Security=True;TrustServerCertificate=True");

        public LoginForm()
        {
            InitializeComponent();
            // No extra painting code needed!
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var email = txtEmail.Texts.Trim();
            var password = txtPassword.Texts;  // plain-text for now

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Missing Credentials",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var cmd = new SqlCommand(
                    @"SELECT user_id, name, role, is_active 
              FROM users 
              WHERE email = @email 
                AND password_hash = @password", con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);

                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Invalid email or password.", "Login Failed",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (!reader.GetBoolean(reader.GetOrdinal("is_active")))
                        {
                            MessageBox.Show("This account is inactive. Contact an administrator.",
                                            "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            // Success: grab user info
                            int userId = reader.GetInt32(reader.GetOrdinal("user_id"));
                            string name = reader.GetString(reader.GetOrdinal("name"));
                            string role = reader.GetString(reader.GetOrdinal("role"));

                            // TODO: store in a global/session object if needed
                            MessageBox.Show($"Welcome, {name}! You are logged in as {role}.",
                                            "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // e.g. open your MainForm
                            this.Hide();
                            var mainForm = new MainForm(userId, name, role);
                            mainForm.Show();
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred:\n{ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

    }
}
