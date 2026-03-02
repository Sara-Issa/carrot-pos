namespace CarrotRestaurantPOS.Forms
{
    partial class LoginForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            roundedPanel1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedPanel();
            txtPassword = new CarrotRestaurantPOS.UserControls.Styled.RoundedTextBox();
            txtEmail = new CarrotRestaurantPOS.UserControls.Styled.RoundedTextBox();
            btnLogin = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            roundedPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.FromArgb(254, 248, 242);
            roundedPanel1.Controls.Add(txtPassword);
            roundedPanel1.Controls.Add(txtEmail);
            roundedPanel1.Controls.Add(btnLogin);
            roundedPanel1.Controls.Add(panel1);
            roundedPanel1.Controls.Add(label1);
            roundedPanel1.Location = new Point(241, 43);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Padding = new Padding(10);
            roundedPanel1.ShadowOpacity = 0.2F;
            roundedPanel1.ShadowSides = UserControls.Styled.ShadowSides.Left | UserControls.Styled.ShadowSides.Right | UserControls.Styled.ShadowSides.Bottom;
            roundedPanel1.ShadowSize = 15;
            roundedPanel1.Size = new Size(320, 375);
            roundedPanel1.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderColor = Color.White;
            txtPassword.BorderFocusColor = Color.FromArgb(236, 121, 5);
            txtPassword.BorderRadius = 10;
            txtPassword.BorderSize = 1;
            txtPassword.Location = new Point(38, 207);
            txtPassword.Multiline = false;
            txtPassword.Name = "txtPassword";
            txtPassword.Padding = new Padding(10, 7, 10, 10);
            txtPassword.PasswordChar = true;
            txtPassword.PlaceholderColor = Color.FromArgb(236, 121, 5);
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(239, 33);
            txtPassword.TabIndex = 7;
            txtPassword.Texts = "";
            txtPassword.UnderlinedStyle = true;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderColor = Color.White;
            txtEmail.BorderFocusColor = Color.FromArgb(236, 121, 5);
            txtEmail.BorderRadius = 10;
            txtEmail.BorderSize = 1;
            txtEmail.Location = new Point(38, 168);
            txtEmail.Multiline = false;
            txtEmail.Name = "txtEmail";
            txtEmail.Padding = new Padding(10, 7, 10, 10);
            txtEmail.PasswordChar = false;
            txtEmail.PlaceholderColor = Color.FromArgb(236, 121, 5);
            txtEmail.PlaceholderText = "Example@mail.com";
            txtEmail.Size = new Size(239, 33);
            txtEmail.TabIndex = 6;
            txtEmail.Texts = "";
            txtEmail.UnderlinedStyle = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(236, 121, 5);
            btnLogin.BackgroundColor = Color.FromArgb(236, 121, 5);
            btnLogin.BorderColor = Color.Transparent;
            btnLogin.BorderRadius = 16;
            btnLogin.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Image = (Image)resources.GetObject("btnLogin.Image");
            btnLogin.Location = new Point(38, 257);
            btnLogin.Name = "btnLogin";
            btnLogin.Padding = new Padding(5);
            btnLogin.Size = new Size(239, 40);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Login";
            btnLogin.TextColor = Color.White;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(132, 57);
            panel1.Name = "panel1";
            panel1.Size = new Size(54, 48);
            panel1.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.carrot__2_;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(54, 48);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Tahoma", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(236, 121, 5);
            label1.Location = new Point(110, 99);
            label1.Name = "label1";
            label1.Size = new Size(101, 33);
            label1.TabIndex = 4;
            label1.Text = "Carrot";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(236, 121, 5);
            ClientSize = new Size(800, 450);
            Controls.Add(roundedPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "LoginForm";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private UserControls.Styled.RoundedPanel roundedPanel1;
        private Label label1;
        private Panel panel1;
        private PictureBox pictureBox1;
        private UserControls.Styled.RoundedButton btnLogin;
        private UserControls.Styled.RoundedTextBox txtPassword;
        private UserControls.Styled.RoundedTextBox txtEmail;
    }
}