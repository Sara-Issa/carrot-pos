using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarrotRestaurantPOS.UserControls.Management
{
    public partial class MenuItemControl : System.Windows.Forms.UserControl
    {
        private const string ConnectionString =
           @"Server=;Database=;Integrated Security=True;TrustServerCertificate=True";

        private string _uploadedImagePath = string.Empty;
        private int _editMenuId = 0;

        public MenuItemControl()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            categoryComboBox.Items.Clear();

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                const string sql = "SELECT category_id, name FROM categories";
                using var cmd = new SqlCommand(sql, con);
                using var rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    int id = rdr.GetInt32(0);
                    string name = rdr.GetString(1);
                    categoryComboBox.Items.Add(new ComboBoxItem(name, id));
                }
            }
            catch (Exception ex)
            {
                ShowError("Loading categories failed", ex);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (userPictureBox.Image == null ||
                string.IsNullOrWhiteSpace(_uploadedImagePath))
            {
                MessageBox.Show("Please upload an image.");
                return;
            }

            string name = nameTextBox.Texts.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter a menu item name.");
                return;
            }

            if (!decimal.TryParse(priceTextBox.Texts.Trim(), out decimal price))
            {
                MessageBox.Show("Enter a valid price.");
                return;
            }

            if (!(categoryComboBox.SelectedItem is ComboBoxItem catItem))
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            if (!bool.TryParse(availabilityTextBox.Texts.Trim(), out bool available))
            {
                MessageBox.Show("Enter ‘true’ or ‘false’ for availability.");
                return;
            }

            // Copy image into app folder
            string destDir = Path.Combine(
                Application.StartupPath, "Resources", "menu-images");
            Directory.CreateDirectory(destDir);

            string fileName = Path.GetFileName(_uploadedImagePath);
            string destPath = Path.Combine(destDir, fileName);

            try
            {
                File.Copy(_uploadedImagePath, destPath, overwrite: true);
            }
            catch (Exception ex)
            {
                ShowError("Failed to copy image", ex);
                return;
            }

            // Save to database
            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                const string sql = @"
                    INSERT INTO menu_items 
                        (category_id, name, description, price, availability, image_url, created_at, updated_at)
                    VALUES
                        (@cat, @name, @desc, @price, @avail, @img, GETDATE(), GETDATE())";

                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@cat", SqlDbType.Int).Value = catItem.Value;
                cmd.Parameters.Add("@name", SqlDbType.VarChar, 255).Value = name;
                cmd.Parameters.Add("@desc", SqlDbType.Text).Value = descriptionTextBox.Texts.Trim();
                cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = price;
                cmd.Parameters.Add("@avail", SqlDbType.Bit).Value = available;
                cmd.Parameters.Add("@img", SqlDbType.Text).Value = fileName;

                cmd.ExecuteNonQuery();
                MessageBox.Show("Menu item saved!");
                ClearAll();
            }
            catch (Exception ex)
            {
                ShowError("Saving menu item failed", ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = searchTextBox.Texts.Trim();

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                const string sql = @"
                    SELECT item_id, category_id, name, description, price, availability, image_url
                      FROM menu_items 
                     WHERE name LIKE @p";

                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@p", SqlDbType.VarChar, 255).Value = $"%{searchTerm}%";

                using var rdr = cmd.ExecuteReader();
                if (!rdr.Read())
                {
                    MessageBox.Show("Menu item not found.");
                    return;
                }

                _editMenuId = rdr.GetInt32(0);
                int catId = rdr.GetInt32(1);
                nameTextBox.Texts = rdr.GetString(2);
                descriptionTextBox.Texts = rdr.GetString(3);
                priceTextBox.Texts = rdr.GetDecimal(4).ToString("0.00");
                availabilityTextBox.Texts = rdr.GetBoolean(5).ToString();

                _uploadedImagePath = rdr.GetString(6);
                string fullPath = Path.Combine(
                                           Application.StartupPath,
                                           "Resources",
                                           "menu-images",
                                           _uploadedImagePath);

                userPictureBox.Image = File.Exists(fullPath)
                                         ? Image.FromFile(fullPath)
                                         : null;

                // select matching category
                foreach (ComboBoxItem item in categoryComboBox.Items)
                {
                    if (item.Value == catId)
                    {
                        categoryComboBox.SelectedItem = item;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Search failed", ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_editMenuId == 0)
            {
                MessageBox.Show("Search for a menu item before updating.");
                return;
            }

            // reuse validation and copy logic from Save...
            btnSave_Click(sender, e);
            if (_editMenuId == 0) return;
            // After Save logic, perform UPDATE instead of INSERT if needed
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_editMenuId == 0) return;

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                const string sql = "DELETE FROM menu_items WHERE item_id = @id";
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = _editMenuId;
                cmd.ExecuteNonQuery();

                MessageBox.Show("Menu item deleted.");
                ClearAll();
            }
            catch (Exception ex)
            {
                ShowError("Delete failed", ex);
            }
        }

        private void btnReset_Click(object sender, EventArgs e) => ClearAll();

        private void uploadPhotoButton_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Select a menu image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                userPictureBox.Image = Image.FromFile(ofd.FileName);
                _uploadedImagePath = ofd.FileName;
            }
        }

        private void ClearAll()
        {
            _editMenuId = 0;
            _uploadedImagePath = string.Empty;
            nameTextBox.Texts = "";
            descriptionTextBox.Texts = "";
            priceTextBox.Texts = "";
            availabilityTextBox.Texts = "";
            searchTextBox.Texts = "";
            categoryComboBox.SelectedIndex = -1;
            userPictureBox.Image = null;
        }

        private void ShowError(string title, Exception ex)
        {
            var sb = new StringBuilder();
            sb.AppendLine(title + ":");
            sb.AppendLine(ex.Message);
            if (ex.InnerException != null)
                sb.AppendLine("Inner: " + ex.InnerException.Message);

            MessageBox.Show(sb.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Helper for combo box items
        private class ComboBoxItem
        {
            public string Text { get; }
            public int Value { get; }

            public ComboBoxItem(string text, int value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
