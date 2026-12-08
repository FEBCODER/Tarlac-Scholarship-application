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
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblStudentNo = new System.Windows.Forms.Label();
            this.txtStudentNo = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.pnlVerify = new System.Windows.Forms.Panel();
            this.lblVerifyTitle = new System.Windows.Forms.Label();
            this.lblTestCode = new System.Windows.Forms.Label();
            this.btnGenerateCode = new System.Windows.Forms.Button();
            this.lblEnterCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.btnVerifyCode = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnBackToLogin = new System.Windows.Forms.Button();
            this.pnlCard.SuspendLayout();
            this.pnlScroll.SuspendLayout();
            this.pnlVerify.SuspendLayout();
            this.SuspendLayout();

            // pnlCard
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(460, 740);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);

            // pnlScroll
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.BackColor = System.Drawing.Color.Transparent;
            this.pnlScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(460, 740);
            this.pnlScroll.TabIndex = 1;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 41, 74);
            this.lblTitle.Location = new System.Drawing.Point(30, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(218, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Student Registration";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(105, 115, 130);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 67);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(240, 17);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Create your Tarlac City scholarship account";

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(24, 41, 74);
            this.lblEmail.Location = new System.Drawing.Point(30, 100);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(84, 17);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "School Email *";

            // txtEmail
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtEmail.Location = new System.Drawing.Point(30, 123);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(400, 42);
            this.txtEmail.TabIndex = 3;
            this.txtEmail.PlaceholderText = "example@tarlac.gov.ph";

            // lblFullName
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(24, 41, 74);
            this.lblFullName.Location = new System.Drawing.Point(30, 179);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(64, 17);
            this.lblFullName.TabIndex = 4;
            this.lblFullName.Text = "Full Name *";

            // txtFullName
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtFullName.Location = new System.Drawing.Point(30, 202);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(400, 42);
            this.txtFullName.TabIndex = 5;
            this.txtFullName.PlaceholderText = "Juan Dela Cruz";

            // lblStudentNo
            this.lblStudentNo.AutoSize = true;
            this.lblStudentNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStudentNo.ForeColor = System.Drawing.Color.FromArgb(24, 41, 74);
            this.lblStudentNo.Location = new System.Drawing.Point(30, 258);
            this.lblStudentNo.Name = "lblStudentNo";
            this.lblStudentNo.Size = new System.Drawing.Size(91, 17);
            this.lblStudentNo.TabIndex = 6;
            this.lblStudentNo.Text = "Student Number *";

            // txtStudentNo
            this.txtStudentNo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtStudentNo.Location = new System.Drawing.Point(30, 281);
            this.txtStudentNo.Name = "txtStudentNo";
            this.txtStudentNo.Size = new System.Drawing.Size(400, 42);
            this.txtStudentNo.TabIndex = 7;
            this.txtStudentNo.PlaceholderText = "2023-0001";

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(24, 41, 74);
            this.lblPassword.Location = new System.Drawing.Point(30, 337);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(62, 17);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "Password *";

            // txtPassword
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPassword.Location = new System.Drawing.Point(30, 360);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(400, 42);
            this.txtPassword.TabIndex = 9;
            this.txtPassword.PlaceholderText = "••••••••";
            this.txtPassword.UseSystemPasswordChar = true;

            // lblConfirmPassword
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(24, 41, 74);
            this.lblConfirmPassword.Location = new System.Drawing.Point(30, 415);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(109, 17);
            this.lblConfirmPassword.TabIndex = 10;
            this.lblConfirmPassword.Text = "Confirm Password *";

            // txtConfirmPassword
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(30, 438);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(400, 42);
            this.txtConfirmPassword.TabIndex = 11;
            this.txtConfirmPassword.PlaceholderText = "••••••••";
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            // pnlVerify
            this.pnlVerify.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlVerify.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVerify.Controls.Add(this.lblVerifyTitle);
            this.pnlVerify.Controls.Add(this.lblTestCode);
            this.pnlVerify.Controls.Add(this.btnGenerateCode);
            this.pnlVerify.Controls.Add(this.lblEnterCode);
            this.pnlVerify.Controls.Add(this.txtCode);
            this.pnlVerify.Controls.Add(this.btnVerifyCode);
            this.pnlVerify.Location = new System.Drawing.Point(30, 494);
            this.pnlVerify.Name = "pnlVerify";
            this.pnlVerify.Size = new System.Drawing.Size(400, 116);
            this.pnlVerify.TabIndex = 12;

            // lblVerifyTitle
            this.lblVerifyTitle.AutoSize = true;
            this.lblVerifyTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVerifyTitle.ForeColor = System.Drawing.Color.FromArgb(24, 41, 74);
            this.lblVerifyTitle.Location = new System.Drawing.Point(14, 12);
            this.lblVerifyTitle.Name = "lblVerifyTitle";
            this.lblVerifyTitle.Size = new System.Drawing.Size(118, 19);
            this.lblVerifyTitle.TabIndex = 0;
            this.lblVerifyTitle.Text = "Verification Code";

            // lblTestCode
            this.lblTestCode.AutoSize = true;
            this.lblTestCode.Font = new System.Drawing.Font("Consolas", 20F, System.Drawing.FontStyle.Bold);
            this.lblTestCode.ForeColor = System.Drawing.Color.FromArgb(23, 93, 186);
            this.lblTestCode.Location = new System.Drawing.Point(14, 44);
            this.lblTestCode.Name = "lblTestCode";
            this.lblTestCode.Size = new System.Drawing.Size(126, 32);
            this.lblTestCode.TabIndex = 1;
            this.lblTestCode.Text = "-- -- --";

            // btnGenerateCode
            this.btnGenerateCode.BackColor = System.Drawing.Color.FromArgb(23, 93, 186);
            this.btnGenerateCode.FlatAppearance.BorderSize = 0;
            this.btnGenerateCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerateCode.ForeColor = System.Drawing.Color.White;
            this.btnGenerateCode.Location = new System.Drawing.Point(14, 82);
            this.btnGenerateCode.Name = "btnGenerateCode";
            this.btnGenerateCode.Size = new System.Drawing.Size(132, 34);
            this.btnGenerateCode.TabIndex = 2;
            this.btnGenerateCode.Text = "Generate Code";
            this.btnGenerateCode.UseVisualStyleBackColor = false;
            this.btnGenerateCode.Click += new System.EventHandler(this.BtnGenerateCode_Click);

            // lblEnterCode
            this.lblEnterCode.AutoSize = true;
            this.lblEnterCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEnterCode.ForeColor = System.Drawing.Color.FromArgb(105, 115, 130);
            this.lblEnterCode.Location = new System.Drawing.Point(160, 90);
            this.lblEnterCode.Name = "lblEnterCode";
            this.lblEnterCode.Size = new System.Drawing.Size(80, 17);
            this.lblEnterCode.TabIndex = 3;
            this.lblEnterCode.Text = "Enter code:";

            // txtCode
            this.txtCode.Font = new System.Drawing.Font("Consolas", 11F);
            this.txtCode.Location = new System.Drawing.Point(206, 82);
            this.txtCode.MaxLength = 6;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(108, 32);
            this.txtCode.TabIndex = 4;

            // btnVerifyCode
            this.btnVerifyCode.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnVerifyCode.Enabled = false;
            this.btnVerifyCode.FlatAppearance.BorderSize = 0;
            this.btnVerifyCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerifyCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnVerifyCode.ForeColor = System.Drawing.Color.FromArgb(105, 115, 130);
            this.btnVerifyCode.Location = new System.Drawing.Point(328, 82);
            this.btnVerifyCode.Name = "btnVerifyCode";
            this.btnVerifyCode.Size = new System.Drawing.Size(86, 34);
            this.btnVerifyCode.TabIndex = 5;
            this.btnVerifyCode.Text = "Verify";
            this.btnVerifyCode.UseVisualStyleBackColor = false;
            this.btnVerifyCode.Click += new System.EventHandler(this.BtnVerifyCode_Click);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(199, 56, 56);
            this.lblStatus.Location = new System.Drawing.Point(30, 620);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 15);
            this.lblStatus.TabIndex = 13;

            // btnRegister
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(23, 93, 186);
            this.btnRegister.Enabled = false;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(30, 646);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(400, 48);
            this.btnRegister.TabIndex = 14;
            this.btnRegister.Text = "Register Account";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);

            // btnBackToLogin
            this.btnBackToLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnBackToLogin.FlatAppearance.BorderSize = 0;
            this.btnBackToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackToLogin.ForeColor = System.Drawing.Color.FromArgb(15, 65, 130);
            this.btnBackToLogin.Location = new System.Drawing.Point(30, 704);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new System.Drawing.Size(400, 38);
            this.btnBackToLogin.TabIndex = 15;
            this.btnBackToLogin.Text = "Back to Login";
            this.btnBackToLogin.UseVisualStyleBackColor = false;
            this.btnBackToLogin.Click += new System.EventHandler(this.btnBackToLogin_Click);

            // pnlScroll layout
            this.pnlScroll.Controls.Add(this.lblTitle);
            this.pnlScroll.Controls.Add(this.lblSubtitle);
            this.pnlScroll.Controls.Add(this.lblEmail);
            this.pnlScroll.Controls.Add(this.txtEmail);
            this.pnlScroll.Controls.Add(this.lblFullName);
            this.pnlScroll.Controls.Add(this.txtFullName);
            this.pnlScroll.Controls.Add(this.lblStudentNo);
            this.pnlScroll.Controls.Add(this.txtStudentNo);
            this.pnlScroll.Controls.Add(this.lblPassword);
            this.pnlScroll.Controls.Add(this.txtPassword);
            this.pnlScroll.Controls.Add(this.lblConfirmPassword);
            this.pnlScroll.Controls.Add(this.txtConfirmPassword);
            this.pnlScroll.Controls.Add(this.pnlVerify);
            this.pnlScroll.Controls.Add(this.lblStatus);
            this.pnlScroll.Controls.Add(this.btnRegister);
            this.pnlScroll.Controls.Add(this.btnBackToLogin);
            this.pnlScroll.Size = new System.Drawing.Size(460, 750);

            // pnlCard layout
            this.pnlCard.Controls.Add(this.pnlScroll);

            // RegisterForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 250, 254);
            this.ClientSize = new System.Drawing.Size(520, 780);
            this.Controls.Add(this.pnlCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(24, 41, 74);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(520, 700);
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create New Account - Tarlac Scholarship";
            this.Resize += new System.EventHandler(this.RegisterForm_Resize);
            this.pnlCard.ResumeLayout(false);
            this.pnlScroll.ResumeLayout(false);
            this.pnlScroll.PerformLayout();
            this.pnlVerify.ResumeLayout(false);
            this.pnlVerify.PerformLayout();
            this.ResumeLayout(false);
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
