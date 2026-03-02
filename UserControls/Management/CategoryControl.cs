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
using System.IO;

namespace CarrotRestaurantPOS.UserControls.Management
{
    public partial class CategoryControl : System.Windows.Forms.UserControl
    {
        private const string connectionString =
          @"Server=;Database=;Integrated Security=True;TrustServerCertificate=True";

        private string _uploadedImagePath = string.Empty;
        private int _editCategoryId = 0;

        public CategoryControl()
        {
            InitializeComponent();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (userPictureBox.Image == null || string.IsNullOrEmpty(_uploadedImagePath))
            {
                MessageBox.Show("Please upload an image.");
                return;
            }

            string categoryName = categoryNameTextBox.Texts.Trim();
            string description = txtDescreption.Texts.Trim();

            if (string.IsNullOrEmpty(categoryName))
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Categories WHERE Name = @name";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@name", categoryName);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("A category with the same name already exists.");
                        return;
                    }
                }

                string imageFileName = Path.GetFileName(_uploadedImagePath);
                string destDir = Path.Combine(Application.StartupPath, "Resources", "category-icons");
                Directory.CreateDirectory(destDir);
                string destPath = Path.Combine(destDir, imageFileName);
                File.Copy(_uploadedImagePath, destPath, true);
                _uploadedImagePath = imageFileName;

                string query = "INSERT INTO Categories (Name, icon_name, description) VALUES (@name, @photo, @desc)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", categoryName);
                    cmd.Parameters.AddWithValue("@photo", imageFileName);
                    cmd.Parameters.AddWithValue("@desc", description);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Category saved!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saving: " + ex.Message);
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_editCategoryId == 0)
            {
                MessageBox.Show("Please search for a category to update.");
                return;
            }

            string categoryName = categoryNameTextBox.Texts.Trim();
            string description = txtDescreption.Texts.Trim();

            if (string.IsNullOrEmpty(categoryName))
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            string imageFileName;

            if (!string.IsNullOrEmpty(_uploadedImagePath) && File.Exists(_uploadedImagePath))
            {
                // New image uploaded, copy it
                imageFileName = Path.GetFileName(_uploadedImagePath);
                string destDir = Path.Combine(Application.StartupPath, "Resources", "category-icons");
                Directory.CreateDirectory(destDir);
                string destPath = Path.Combine(destDir, imageFileName);

                try
                {
                    File.Copy(_uploadedImagePath, destPath, true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error copying image: " + ex.Message);
                    return;
                }

                _uploadedImagePath = imageFileName;
            }
            else if (!string.IsNullOrEmpty(_uploadedImagePath))
            {
                // _uploadedImagePath already contains file name from DB
                imageFileName = _uploadedImagePath;
            }
            else
            {
                MessageBox.Show("Please upload or reselect an image before updating.");
                return;
            }

            using var conn = new SqlConnection(connectionString);
            conn.Open();
            var sql = "UPDATE Categories SET Name=@name, icon_name=@photo, Description=@desc WHERE WHERE category_id=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", _editCategoryId);
            cmd.Parameters.AddWithValue("@name", categoryName);
            cmd.Parameters.AddWithValue("@desc", description);
            cmd.Parameters.AddWithValue("@photo", imageFileName);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category updated!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating category: " + ex.Message);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_editCategoryId == 0)
                return;

            using var conn = new SqlConnection(connectionString);
            conn.Open();
            var sql = "DELETE FROM Categories WHERE category_id=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", _editCategoryId);
            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category deleted!");
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting category: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = SearchTextBox.Texts.Trim(); // Changed from categoryNameTextBox
            if (string.IsNullOrEmpty(searchText))
            {
                MessageBox.Show("Please enter a search term.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                var sql = "SELECT category_id, Name, Description, icon_name FROM Categories WHERE Name LIKE @p";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@p", $"%{searchText}%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            _editCategoryId = reader.GetInt32(reader.GetOrdinal("category_id"));
                            categoryNameTextBox.Texts = reader.GetString(1);
                            txtDescreption.Texts = reader.GetString(2);

                            string imageFileName = reader["icon_name"].ToString();
                            _uploadedImagePath = imageFileName;

                            string fullPath = Path.Combine(Application.StartupPath, "Resources", "category-icons", imageFileName);
                            if (File.Exists(fullPath))
                            {
                                userPictureBox.Image = Image.FromFile(fullPath);
                            }
                            else
                            {
                                userPictureBox.Image = null;
                            }
                        }
                        else
                        {
                            MessageBox.Show("No category found.");
                        }
                    }
                }
            }
        }


        private void btnReset_Click(object sender, EventArgs e)
        {
            clear();
            userPictureBox.Image = null;
            _uploadedImagePath = string.Empty;
        }

        void clear()
        {
            categoryNameTextBox.Texts = "";
            userPictureBox.Image = null;
            txtDescreption.Texts = "";
            SearchTextBox.Texts = ""; // Add this line
            _editCategoryId = 0;
            _uploadedImagePath = string.Empty;
        }

        private void uplaodPhotoButton_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select a profile photo",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                userPictureBox.Image = Image.FromFile(openFileDialog.FileName);
                _uploadedImagePath = openFileDialog.FileName;
            }
        }

        private void categoryNameTextBox__TextChanged(object sender, EventArgs e)
        {
            // Optional event
        }
    }
}
