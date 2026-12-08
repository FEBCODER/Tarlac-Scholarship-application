namespace scholarship_Application.Forms
{
    partial class AdminRegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnClose = new Button();
            btnRegister = new Button();
            pnlVerify = new Panel();
            btnVerifyCode = new Button();
            txtCode = new TextBox();
            label3 = new Label();
            btnGenerateCode = new Button();
            lblTestCode = new Label();
            lblVerifyTitle = new Label();
            txtConfirmPassword = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            lblStatus = new Label();
            label2 = new Label();
            label1 = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            pnlVerify.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.AutoSize = true;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(btnRegister);
            panel1.Controls.Add(pnlVerify);
            panel1.Controls.Add(txtConfirmPassword);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(txtFullName);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(-3, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(449, 709);
            panel1.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.FromArgb(15, 65, 130);
            btnClose.Location = new Point(30, 666);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(400, 37);
            btnClose.TabIndex = 15;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(23, 93, 186);
            btnRegister.Enabled = false;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(30, 623);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(400, 37);
            btnRegister.TabIndex = 14;
            btnRegister.Text = "Create Admin Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // pnlVerify
            // 
            pnlVerify.BackColor = Color.FromArgb(241, 245, 249);
            pnlVerify.BorderStyle = BorderStyle.FixedSingle;
            pnlVerify.Controls.Add(btnVerifyCode);
            pnlVerify.Controls.Add(txtCode);
            pnlVerify.Controls.Add(label3);
            pnlVerify.Controls.Add(btnGenerateCode);
            pnlVerify.Controls.Add(lblTestCode);
            pnlVerify.Controls.Add(lblVerifyTitle);
            pnlVerify.Location = new Point(30, 482);
            pnlVerify.Name = "pnlVerify";
            pnlVerify.Size = new Size(306, 123);
            pnlVerify.TabIndex = 13;
            // 
            // btnVerifyCode
            // 
            btnVerifyCode.BackColor = Color.FromArgb(230, 230, 230);
            btnVerifyCode.Enabled = false;
            btnVerifyCode.FlatStyle = FlatStyle.Flat;
            btnVerifyCode.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerifyCode.ForeColor = Color.FromArgb(105, 115, 130);
            btnVerifyCode.Location = new Point(211, 95);
            btnVerifyCode.Name = "btnVerifyCode";
            btnVerifyCode.Size = new Size(75, 23);
            btnVerifyCode.TabIndex = 19;
            btnVerifyCode.Text = "Verify";
            btnVerifyCode.UseVisualStyleBackColor = false;
            btnVerifyCode.Click += btnVerifyCode_Click;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(94, 95);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(100, 23);
            txtCode.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(105, 115, 130);
            label3.Location = new Point(94, 77);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 17;
            label3.Text = "Enter code:";
            // 
            // btnGenerateCode
            // 
            btnGenerateCode.BackColor = Color.FromArgb(23, 93, 186);
            btnGenerateCode.FlatStyle = FlatStyle.Flat;
            btnGenerateCode.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateCode.ForeColor = Color.White;
            btnGenerateCode.Location = new Point(3, 94);
            btnGenerateCode.Name = "btnGenerateCode";
            btnGenerateCode.Size = new Size(85, 23);
            btnGenerateCode.TabIndex = 16;
            btnGenerateCode.Text = "Generate Code";
            btnGenerateCode.UseVisualStyleBackColor = false;
            btnGenerateCode.Click += btnGenerateCode_Click;
            // 
            // lblTestCode
            // 
            lblTestCode.AutoSize = true;
            lblTestCode.Font = new Font("Consolas", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTestCode.ForeColor = Color.FromArgb(23, 93, 186);
            lblTestCode.Location = new Point(-1, 27);
            lblTestCode.Name = "lblTestCode";
            lblTestCode.Size = new Size(134, 32);
            lblTestCode.TabIndex = 15;
            lblTestCode.Text = "-- -- --";
            // 
            // lblVerifyTitle
            // 
            lblVerifyTitle.AutoSize = true;
            lblVerifyTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVerifyTitle.ForeColor = Color.FromArgb(24, 41, 74);
            lblVerifyTitle.Location = new Point(-1, 0);
            lblVerifyTitle.Name = "lblVerifyTitle";
            lblVerifyTitle.Size = new Size(114, 17);
            lblVerifyTitle.TabIndex = 14;
            lblVerifyTitle.Text = "Verification Code";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(30, 438);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PlaceholderText = "••••••••";
            txtConfirmPassword.Size = new Size(400, 23);
            txtConfirmPassword.TabIndex = 12;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(30, 281);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "e.g. admin2";
            txtUsername.Size = new Size(400, 23);
            txtUsername.TabIndex = 11;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(30, 360);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "••••••••";
            txtPassword.Size = new Size(400, 23);
            txtPassword.TabIndex = 10;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(30, 202);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Juan Dela Cruz";
            txtFullName.Size = new Size(400, 23);
            txtFullName.TabIndex = 9;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(30, 123);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@tarlac.gov.ph";
            txtEmail.Size = new Size(400, 23);
            txtEmail.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(24, 41, 74);
            label7.Location = new Point(30, 179);
            label7.Name = "label7";
            label7.Size = new Size(67, 15);
            label7.TabIndex = 7;
            label7.Text = "Full Name*";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(24, 41, 74);
            label6.Location = new Point(30, 258);
            label6.Name = "label6";
            label6.Size = new Size(69, 15);
            label6.TabIndex = 6;
            label6.Text = "Username*";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(24, 41, 74);
            label5.Location = new Point(30, 337);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 5;
            label5.Text = "Password*";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(24, 41, 74);
            label4.Location = new Point(30, 415);
            label4.Name = "label4";
            label4.Size = new Size(112, 15);
            label4.TabIndex = 4;
            label4.Text = "Confirm Password*";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
            lblStatus.Location = new Point(30, 620);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(24, 41, 74);
            label2.Location = new Point(30, 100);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 2;
            label2.Text = "Email*";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(105, 115, 130);
            label1.Location = new Point(30, 67);
            label1.Name = "label1";
            label1.Size = new Size(190, 13);
            label1.TabIndex = 1;
            label1.Text = "Create a new administrator account";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(24, 41, 74);
            lblTitle.Location = new Point(30, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(267, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Admin Registration";
            // 
            // AdminRegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 250, 254);
            ClientSize = new Size(444, 701);
            Controls.Add(panel1);
            Name = "AdminRegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Create Admin Account - Tarlac Scholarship";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlVerify.ResumeLayout(false);
            pnlVerify.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label lblTitle;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label lblStatus;
        private Label label2;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private Panel pnlVerify;
        private TextBox txtConfirmPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblVerifyTitle;
        private Button btnGenerateCode;
        private Label lblTestCode;
        private Label label3;
        private Button btnRegister;
        private Button btnVerifyCode;
        private TextBox txtCode;
        private Button btnClose;
    }
}