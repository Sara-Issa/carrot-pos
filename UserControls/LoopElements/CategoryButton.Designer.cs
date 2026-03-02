namespace CarrotRestaurantPOS.UserControls.LoopElements
{
    partial class CategoryButton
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
            RoundedButton1 = new CarrotRestaurantPOS.UserControls.Styled.RoundedButton();
            SuspendLayout();
            // 
            // RoundedButton1
            // 
            RoundedButton1.BackColor = Color.White;
            RoundedButton1.BackgroundColor = Color.White;
            RoundedButton1.BorderColor = Color.FromArgb(236, 121, 5);
            RoundedButton1.BorderRadius = 15;
            RoundedButton1.BorderSize = 1;
            RoundedButton1.FlatAppearance.BorderSize = 0;
            RoundedButton1.FlatStyle = FlatStyle.Flat;
            RoundedButton1.ForeColor = Color.Black;
            RoundedButton1.Location = new Point(3, 3);
            RoundedButton1.Name = "RoundedButton1";
            RoundedButton1.Size = new Size(139, 27);
            RoundedButton1.TabIndex = 0;
            RoundedButton1.TextColor = Color.Black;
            RoundedButton1.UseVisualStyleBackColor = false;
            // 
            // CategoryButton
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(RoundedButton1);
            Name = "CategoryButton";
            Size = new Size(145, 33);
            ResumeLayout(false);
        }

        #endregion

        private Styled.RoundedButton RoundedButton1;
    }
}
