namespace Shop_Management
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            userNamebox = new TextBox();
            textBox2 = new TextBox();
            lblUserName = new Label();
            lblPassword = new Label();
            btnLoggin = new Button();
            pictureBox1 = new PictureBox();
            cancelbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // userNamebox
            // 
            userNamebox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            userNamebox.BackColor = SystemColors.Window;
            userNamebox.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userNamebox.Location = new Point(574, 217);
            userNamebox.Name = "userNamebox";
            userNamebox.Size = new Size(237, 33);
            userNamebox.TabIndex = 0;
            userNamebox.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(574, 297);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(237, 33);
            textBox2.TabIndex = 1;
            // 
            // lblUserName
            // 
            lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.Location = new Point(574, 180);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(98, 23);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "User Name";
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(574, 267);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(86, 23);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnLoggin
            // 
            btnLoggin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoggin.BackColor = SystemColors.Highlight;
            btnLoggin.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoggin.Location = new Point(574, 359);
            btnLoggin.Name = "btnLoggin";
            btnLoggin.Size = new Size(210, 35);
            btnLoggin.TabIndex = 4;
            btnLoggin.Text = "Login";
            btnLoggin.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(129, 139);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(340, 255);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // cancelbtn
            // 
            cancelbtn.Image = (Image)resources.GetObject("cancelbtn.Image");
            cancelbtn.Location = new Point(935, 3);
            cancelbtn.Name = "cancelbtn";
            cancelbtn.Size = new Size(30, 30);
            cancelbtn.TabIndex = 6;
            cancelbtn.UseVisualStyleBackColor = true;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.ForestGreen;
            ClientSize = new Size(966, 513);
            Controls.Add(cancelbtn);
            Controls.Add(pictureBox1);
            Controls.Add(btnLoggin);
            Controls.Add(lblPassword);
            Controls.Add(lblUserName);
            Controls.Add(textBox2);
            Controls.Add(userNamebox);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            Text = "Shop Management Application";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox userNamebox;
        private TextBox textBox2;
        private Label lblUserName;
        private Label lblPassword;
        private Button btnLoggin;
        private PictureBox pictureBox1;
        private Button cancelbtn;
    }
}
