namespace CarrotRestaurantPOS.UserControls.Management
{
    partial class CategoryControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            label1 = new Label();
            SearchTextBox = new CarrotRestaurantPOS.UserControls.Styled.RoundedTextBox();
            panel2 = new Panel();
            userPictureBox = new PictureBox();
            uplaodPhotoButton = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            txtDescreption = new CarrotRestaurantPOS.UserControls.Styled.RoundedTextBox();
            categoryNameTextBox = new CarrotRestaurantPOS.UserControls.Styled.RoundedTextBox();
            btnSearch = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            btnDelete = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            btnReset = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            btnUpdate = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            btnSave = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            roundedPanel2 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            panel1 = new Panel();
            label5 = new Label();
            label2 = new Label();
            label3 = new Label();
            roundedPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)userPictureBox).BeginInit();
            roundedPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.White;
            roundedPanel1.Controls.Add(label1);
            roundedPanel1.Controls.Add(SearchTextBox);
            roundedPanel1.Controls.Add(panel2);
            roundedPanel1.Controls.Add(uplaodPhotoButton);
            roundedPanel1.Controls.Add(txtDescreption);
            roundedPanel1.Controls.Add(categoryNameTextBox);
            roundedPanel1.Controls.Add(btnSearch);
            roundedPanel1.Controls.Add(btnDelete);
            roundedPanel1.Controls.Add(btnReset);
            roundedPanel1.Controls.Add(btnUpdate);
            roundedPanel1.Controls.Add(btnSave);
            roundedPanel1.Controls.Add(roundedPanel2);
            roundedPanel1.Controls.Add(label5);
            roundedPanel1.Controls.Add(label2);
            roundedPanel1.Controls.Add(label3);
            roundedPanel1.Dock = DockStyle.Fill;
            roundedPanel1.Location = new Point(0, 0);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Padding = new Padding(5);
            roundedPanel1.Size = new Size(500, 550);
            roundedPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            label1.Location = new Point(55, 103);
            label1.Name = "label1";
            label1.Size = new Size(45, 13);
            label1.TabIndex = 51;
            label1.Text = "search";
            // 
            // SearchTextBox
            // 
            SearchTextBox.BackColor = Color.WhiteSmoke;
            SearchTextBox.BorderColor = Color.Gainsboro;
            SearchTextBox.BorderFocusColor = Color.Gainsboro;
            SearchTextBox.BorderRadius = 15;
            SearchTextBox.BorderSize = 0;
            SearchTextBox.Location = new Point(141, 95);
            SearchTextBox.Multiline = false;
            SearchTextBox.Name = "SearchTextBox";
            SearchTextBox.Padding = new Padding(10, 7, 10, 7);
            SearchTextBox.PasswordChar = false;
            SearchTextBox.PlaceholderColor = Color.DarkGray;
            SearchTextBox.PlaceholderText = "";
            SearchTextBox.Size = new Size(186, 30);
            SearchTextBox.TabIndex = 50;
            SearchTextBox.Texts = "";
            SearchTextBox.UnderlinedStyle = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(userPictureBox);
            panel2.Location = new Point(141, 201);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 32);
            panel2.TabIndex = 49;
            // 
            // userPictureBox
            // 
            userPictureBox.Dock = DockStyle.Fill;
            userPictureBox.Location = new Point(0, 0);
            userPictureBox.Name = "userPictureBox";
            userPictureBox.Size = new Size(200, 32);
            userPictureBox.TabIndex = 47;
            userPictureBox.TabStop = false;
            // 
            // uplaodPhotoButton
            // 
            uplaodPhotoButton.BackColor = Color.White;
            uplaodPhotoButton.BackgroundColor = Color.White;
            uplaodPhotoButton.BorderColor = Color.FromArgb(236, 121, 5);
            uplaodPhotoButton.BorderRadius = 10;
            uplaodPhotoButton.BorderSize = 1;
            uplaodPhotoButton.FlatAppearance.BorderSize = 0;
            uplaodPhotoButton.FlatStyle = FlatStyle.Flat;
            uplaodPhotoButton.ForeColor = Color.FromArgb(236, 121, 5);
            uplaodPhotoButton.Location = new Point(348, 201);
            uplaodPhotoButton.Name = "uplaodPhotoButton";
            uplaodPhotoButton.Size = new Size(100, 32);
            uplaodPhotoButton.TabIndex = 48;
            uplaodPhotoButton.Text = "Upload";
            uplaodPhotoButton.TextColor = Color.FromArgb(236, 121, 5);
            uplaodPhotoButton.UseVisualStyleBackColor = false;
            uplaodPhotoButton.Click += uplaodPhotoButton_Click_1;
            // 
            // txtDescreption
            // 
            txtDescreption.BackColor = Color.WhiteSmoke;
            txtDescreption.BorderColor = Color.Gainsboro;
            txtDescreption.BorderFocusColor = Color.Gainsboro;
            txtDescreption.BorderRadius = 15;
            txtDescreption.BorderSize = 0;
            txtDescreption.Location = new Point(141, 259);
            txtDescreption.Multiline = true;
            txtDescreption.Name = "txtDescreption";
            txtDescreption.Padding = new Padding(10, 7, 10, 7);
            txtDescreption.PasswordChar = false;
            txtDescreption.PlaceholderColor = Color.DarkGray;
            txtDescreption.PlaceholderText = "";
            txtDescreption.Size = new Size(307, 119);
            txtDescreption.TabIndex = 45;
            txtDescreption.Texts = "";
            txtDescreption.UnderlinedStyle = false;
            // 
            // categoryNameTextBox
            // 
            categoryNameTextBox.BackColor = Color.WhiteSmoke;
            categoryNameTextBox.BorderColor = Color.Gainsboro;
            categoryNameTextBox.BorderFocusColor = Color.Gainsboro;
            categoryNameTextBox.BorderRadius = 15;
            categoryNameTextBox.BorderSize = 0;
            categoryNameTextBox.Location = new Point(141, 144);
            categoryNameTextBox.Multiline = false;
            categoryNameTextBox.Name = "categoryNameTextBox";
            categoryNameTextBox.Padding = new Padding(10, 7, 10, 7);
            categoryNameTextBox.PasswordChar = false;
            categoryNameTextBox.PlaceholderColor = Color.DarkGray;
            categoryNameTextBox.PlaceholderText = "";
            categoryNameTextBox.Size = new Size(307, 30);
            categoryNameTextBox.TabIndex = 44;
            categoryNameTextBox.Texts = "";
            categoryNameTextBox.UnderlinedStyle = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(236, 121, 5);
            btnSearch.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnSearch.BorderColor = Color.PaleVioletRed;
            btnSearch.BorderRadius = 10;
            btnSearch.BorderSize = 0;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(348, 93);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.TabIndex = 43;
            btnSearch.Text = "Search";
            btnSearch.TextColor = Color.White;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(236, 121, 5);
            btnDelete.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnDelete.BorderColor = Color.PaleVioletRed;
            btnDelete.BorderRadius = 10;
            btnDelete.BorderSize = 0;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(361, 443);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 32);
            btnDelete.TabIndex = 42;
            btnDelete.Text = "Delete";
            btnDelete.TextColor = Color.White;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(236, 121, 5);
            btnReset.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnReset.BorderColor = Color.PaleVioletRed;
            btnReset.BorderRadius = 10;
            btnReset.BorderSize = 0;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(255, 443);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 32);
            btnReset.TabIndex = 41;
            btnReset.Text = "Reset";
            btnReset.TextColor = Color.White;
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(236, 121, 5);
            btnUpdate.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnUpdate.BorderColor = Color.PaleVioletRed;
            btnUpdate.BorderRadius = 10;
            btnUpdate.BorderSize = 0;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(149, 443);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 32);
            btnUpdate.TabIndex = 40;
            btnUpdate.Text = "Update";
            btnUpdate.TextColor = Color.White;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(236, 121, 5);
            btnSave.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnSave.BorderColor = Color.PaleVioletRed;
            btnSave.BorderRadius = 10;
            btnSave.BorderSize = 0;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(43, 443);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 32);
            btnSave.TabIndex = 39;
            btnSave.Text = "Save";
            btnSave.TextColor = Color.White;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.FromArgb(236, 121, 5);
            roundedPanel2.Controls.Add(panel1);
            roundedPanel2.Dock = DockStyle.Top;
            roundedPanel2.Location = new Point(5, 5);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.ShadowEnabled = false;
            roundedPanel2.Size = new Size(490, 67);
            roundedPanel2.TabIndex = 38;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 54);
            panel1.Name = "panel1";
            panel1.Size = new Size(490, 13);
            panel1.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            label5.Location = new Point(53, 155);
            label5.Name = "label5";
            label5.Size = new Size(43, 13);
            label5.TabIndex = 32;
            label5.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            label2.Location = new Point(53, 207);
            label2.Name = "label2";
            label2.Size = new Size(44, 13);
            label2.TabIndex = 21;
            label2.Text = "Photo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            label3.Location = new Point(55, 259);
            label3.Name = "label3";
            label3.Size = new Size(71, 13);
            label3.TabIndex = 22;
            label3.Text = "Description";
            // 
            // CategoryControl
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Transparent;
            Controls.Add(roundedPanel1);
            Name = "CategoryControl";
            Size = new Size(500, 550);
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)userPictureBox).EndInit();
            roundedPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedPanel roundedPanel1;
        private Styled.RoundedPanel roundedPanel2;
        private Panel panel1;
        private Label label5;
        private Label label2;
        private Label label3;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private Styled.RoundedButton btnSearch;
        private Styled.RoundedButton btnDelete;
        private Styled.RoundedButton btnReset;
        private Styled.RoundedButton btnUpdate;
        private Styled.RoundedButton btnSave;
        private Styled.RoundedTextBox txtDescreption;
        private Styled.RoundedTextBox categoryNameTextBox;
        private PictureBox userPictureBox;
        private Styled.RoundedButton uplaodPhotoButton;
        private Styled.RoundedTextBox _editingCategoryId;
        private Panel panel2;
        private Label label1;
        private Styled.RoundedTextBox SearchTextBox;
    }
}
