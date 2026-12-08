namespace scholarship_Application.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            pnlScroll = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblStudentNo = new Label();
            txtStudentNo = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            pnlVerify = new Panel();
            lblVerifyTitle = new Label();
            lblTestCode = new Label();
            btnGenerateCode = new Button();
            lblEnterCode = new Label();
            txtCode = new TextBox();
            btnVerifyCode = new Button();
            lblStatus = new Label();
            btnRegister = new Button();
            btnBackToLogin = new Button();
            pnlCard.SuspendLayout();
            pnlScroll.SuspendLayout();
            pnlVerify.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(pnlScroll);
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(460, 740);
            pnlCard.TabIndex = 0;
            pnlCard.Paint += pnlCard_Paint;
            // 
            // pnlScroll
            // 
            pnlScroll.AutoScroll = true;
            pnlScroll.BackColor = Color.Transparent;
            pnlScroll.Controls.Add(lblTitle);
            pnlScroll.Controls.Add(lblSubtitle);
            pnlScroll.Controls.Add(lblEmail);
            pnlScroll.Controls.Add(txtEmail);
            pnlScroll.Controls.Add(lblFullName);
            pnlScroll.Controls.Add(txtFullName);
            pnlScroll.Controls.Add(lblStudentNo);
            pnlScroll.Controls.Add(txtStudentNo);
            pnlScroll.Controls.Add(lblPassword);
            pnlScroll.Controls.Add(txtPassword);
            pnlScroll.Controls.Add(lblConfirmPassword);
            pnlScroll.Controls.Add(txtConfirmPassword);
            pnlScroll.Controls.Add(pnlVerify);
            pnlScroll.Controls.Add(lblStatus);
            pnlScroll.Controls.Add(btnRegister);
            pnlScroll.Controls.Add(btnBackToLogin);
            pnlScroll.Location = new Point(0, 0);
            pnlScroll.Name = "pnlScroll";
            pnlScroll.Size = new Size(460, 750);
            pnlScroll.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 41, 74);
            lblTitle.Location = new Point(30, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(282, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Registration";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(105, 115, 130);
            lblSubtitle.Location = new Point(30, 67);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(258, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Create your Tarlac City scholarship account";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(24, 41, 74);
            lblEmail.Location = new Point(30, 100);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(97, 17);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "School Email *";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(30, 123);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@tarlac.gov.ph";
            txtEmail.Size = new Size(400, 26);
            txtEmail.TabIndex = 3;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(24, 41, 74);
            lblFullName.Location = new Point(30, 179);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(81, 17);
            lblFullName.TabIndex = 4;
            lblFullName.Text = "Full Name *";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 10.5F);
            txtFullName.Location = new Point(30, 202);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Juan Dela Cruz";
            txtFullName.Size = new Size(400, 26);
            txtFullName.TabIndex = 5;
            // 
            // lblStudentNo
            // 
            lblStudentNo.AutoSize = true;
            lblStudentNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStudentNo.ForeColor = Color.FromArgb(24, 41, 74);
            lblStudentNo.Location = new Point(30, 258);
            lblStudentNo.Name = "lblStudentNo";
            lblStudentNo.Size = new Size(120, 17);
            lblStudentNo.TabIndex = 6;
            lblStudentNo.Text = "Student Number *";
            // 
            // txtStudentNo
            // 
            txtStudentNo.Font = new Font("Segoe UI", 10.5F);
            txtStudentNo.Location = new Point(30, 281);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.PlaceholderText = "2023-0001";
            txtStudentNo.Size = new Size(400, 26);
            txtStudentNo.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(24, 41, 74);
            lblPassword.Location = new Point(30, 337);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(76, 17);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Password *";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(30, 360);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "••••••••";
            txtPassword.Size = new Size(400, 26);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConfirmPassword.ForeColor = Color.FromArgb(24, 41, 74);
            lblConfirmPassword.Location = new Point(30, 415);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(130, 17);
            lblConfirmPassword.TabIndex = 10;
            lblConfirmPassword.Text = "Confirm Password *";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10.5F);
            txtConfirmPassword.Location = new Point(30, 438);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PlaceholderText = "••••••••";
            txtConfirmPassword.Size = new Size(400, 26);
            txtConfirmPassword.TabIndex = 11;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // pnlVerify
            // 
            pnlVerify.BackColor = Color.FromArgb(241, 245, 249);
            pnlVerify.BorderStyle = BorderStyle.FixedSingle;
            pnlVerify.Controls.Add(lblVerifyTitle);
            pnlVerify.Controls.Add(lblTestCode);
            pnlVerify.Controls.Add(btnGenerateCode);
            pnlVerify.Controls.Add(lblEnterCode);
            pnlVerify.Controls.Add(txtCode);
            pnlVerify.Controls.Add(btnVerifyCode);
            pnlVerify.Location = new Point(30, 494);
            pnlVerify.Name = "pnlVerify";
            pnlVerify.Size = new Size(400, 116);
            pnlVerify.TabIndex = 12;
            // 
            // lblVerifyTitle
            // 
            lblVerifyTitle.AutoSize = true;
            lblVerifyTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVerifyTitle.ForeColor = Color.FromArgb(24, 41, 74);
            lblVerifyTitle.Location = new Point(14, 12);
            lblVerifyTitle.Name = "lblVerifyTitle";
            lblVerifyTitle.Size = new Size(124, 19);
            lblVerifyTitle.TabIndex = 0;
            lblVerifyTitle.Text = "Verification Code";
            // 
            // lblTestCode
            // 
            lblTestCode.AutoSize = true;
            lblTestCode.Font = new Font("Consolas", 20F, FontStyle.Bold);
            lblTestCode.ForeColor = Color.FromArgb(23, 93, 186);
            lblTestCode.Location = new Point(12, 31);
            lblTestCode.Name = "lblTestCode";
            lblTestCode.Size = new Size(134, 32);
            lblTestCode.TabIndex = 1;
            lblTestCode.Text = "-- -- --";
            // 
            // btnGenerateCode
            // 
            btnGenerateCode.BackColor = Color.FromArgb(23, 93, 186);
            btnGenerateCode.FlatAppearance.BorderSize = 0;
            btnGenerateCode.FlatStyle = FlatStyle.Flat;
            btnGenerateCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGenerateCode.ForeColor = Color.White;
            btnGenerateCode.Location = new Point(6, 76);
            btnGenerateCode.Name = "btnGenerateCode";
            btnGenerateCode.Size = new Size(132, 34);
            btnGenerateCode.TabIndex = 2;
            btnGenerateCode.Text = "Generate Code";
            btnGenerateCode.UseVisualStyleBackColor = false;
            btnGenerateCode.Click += BtnGenerateCode_Click;
            // 
            // lblEnterCode
            // 
            lblEnterCode.AutoSize = true;
            lblEnterCode.Font = new Font("Segoe UI", 9.5F);
            lblEnterCode.ForeColor = Color.FromArgb(105, 115, 130);
            lblEnterCode.Location = new Point(165, 62);
            lblEnterCode.Name = "lblEnterCode";
            lblEnterCode.Size = new Size(74, 17);
            lblEnterCode.TabIndex = 3;
            lblEnterCode.Text = "Enter code:";
            // 
            // txtCode
            // 
            txtCode.Font = new Font("Consolas", 11F);
            txtCode.Location = new Point(162, 82);
            txtCode.MaxLength = 6;
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(108, 25);
            txtCode.TabIndex = 4;
            // 
            // btnVerifyCode
            // 
            btnVerifyCode.BackColor = Color.FromArgb(230, 230, 230);
            btnVerifyCode.Enabled = false;
            btnVerifyCode.FlatAppearance.BorderSize = 0;
            btnVerifyCode.FlatStyle = FlatStyle.Flat;
            btnVerifyCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnVerifyCode.ForeColor = Color.FromArgb(105, 115, 130);
            btnVerifyCode.Location = new Point(299, 76);
            btnVerifyCode.Name = "btnVerifyCode";
            btnVerifyCode.Size = new Size(86, 34);
            btnVerifyCode.TabIndex = 5;
            btnVerifyCode.Text = "Verify";
            btnVerifyCode.UseVisualStyleBackColor = false;
            btnVerifyCode.Click += BtnVerifyCode_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
            lblStatus.Location = new Point(30, 620);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 13;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(23, 93, 186);
            btnRegister.Enabled = false;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(30, 646);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(400, 48);
            btnRegister.TabIndex = 14;
            btnRegister.Text = "Register Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += BtnRegister_Click;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.FlatAppearance.BorderSize = 0;
            btnBackToLogin.FlatStyle = FlatStyle.Flat;
            btnBackToLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBackToLogin.ForeColor = Color.FromArgb(15, 65, 130);
            btnBackToLogin.Location = new Point(30, 704);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(400, 38);
            btnBackToLogin.TabIndex = 15;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseVisualStyleBackColor = false;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 250, 254);
            ClientSize = new Size(520, 780);
            Controls.Add(pnlCard);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(24, 41, 74);
            MaximizeBox = false;
            MinimumSize = new Size(520, 700);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Create New Account - Tarlac Scholarship";
            Resize += RegisterForm_Resize;
            pnlCard.ResumeLayout(false);
            pnlScroll.ResumeLayout(false);
            pnlScroll.PerformLayout();
            pnlVerify.ResumeLayout(false);
            pnlVerify.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblStudentNo;
        private System.Windows.Forms.TextBox txtStudentNo;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Panel pnlVerify;
        private System.Windows.Forms.Label lblVerifyTitle;
        private System.Windows.Forms.Label lblTestCode;
        private System.Windows.Forms.Button btnGenerateCode;
        private System.Windows.Forms.Label lblEnterCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button btnVerifyCode;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnBackToLogin;

        private void pnlCard_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var rect = pnlCard.ClientRectangle;
            using var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(214, 221, 230), 1);
            e.Graphics.DrawRectangle(pen, rect.Left, rect.Top, rect.Width - 1, rect.Height - 1);
        }

        private void RegisterForm_Resize(object sender, System.EventArgs e)
        {
            pnlCard.Location = new System.Drawing.Point(
                (ClientSize.Width - pnlCard.Width) / 2,
                (ClientSize.Height - pnlCard.Height) / 2);
        }
    }
}
