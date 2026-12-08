using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using scholarship_Application.Data;
using scholarship_Application.Enums;

namespace scholarship_Application.Forms
{
    public class RegisterForm : Form
    {
        private Label lblTitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblStudentNo;
        private TextBox txtStudentNo;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Label lblTestCode;
        private TextBox txtCode;
        private Button btnGenerateCode;
        private Button btnVerifyCode;
        private Button btnRegister;
        private Button btnBackToLogin;
        private Label lblStatus;
        private Panel pnlCode;

        private string _verificationCode = "";
        private DateTime _codeExpiry = DateTime.MinValue;
        private bool _codeVerified = false;

        public RegisterForm()
        {
            Text = "Create New Account - Tarlac Scholarship";
            Size = new Size(520, 620);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            BuildUi();
        }

        private void BuildUi()
        {
            int y = 20;
            int inputW = 400;
            int inputH = 32;
            int gap = 14;

            lblTitle = new Label
            {
                Text = "Student Registration",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Location = new Point(60, y)
            };
            y += 40;

            lblEmail = new Label { Text = "School Email *", AutoSize = true, Location = new Point(60, y) };
            y += 6;
            txtEmail = new TextBox { Location = new Point(60, y), Size = new Size(inputW, inputH), PlaceholderText = "example@tarlac.gov.ph" };
            y += inputH + gap;

            lblFullName = new Label { Text = "Full Name *", AutoSize = true, Location = new Point(60, y) };
            y += 6;
            txtFullName = new TextBox { Location = new Point(60, y), Size = new Size(inputW, inputH), PlaceholderText = "Juan Dela Cruz" };
            y += inputH + gap;

            lblStudentNo = new Label { Text = "Student Number *", AutoSize = true, Location = new Point(60, y) };
            y += 6;
            txtStudentNo = new TextBox { Location = new Point(60, y), Size = new Size(inputW, inputH), PlaceholderText = "2023-0001" };
            y += inputH + gap;

            lblPassword = new Label { Text = "Password *", AutoSize = true, Location = new Point(60, y) };
            y += 6;
            txtPassword = new TextBox { Location = new Point(60, y), Size = new Size(inputW, inputH), UseSystemPasswordChar = true, PlaceholderText = "••••••••" };
            y += inputH + gap;

            lblConfirmPassword = new Label { Text = "Confirm Password *", AutoSize = true, Location = new Point(60, y) };
            y += 6;
            txtConfirmPassword = new TextBox { Location = new Point(60, y), Size = new Size(inputW, inputH), UseSystemPasswordChar = true, PlaceholderText = "••••••••" };
            y += inputH + gap + 6;

            pnlCode = new Panel
            {
                Location = new Point(60, y),
                Size = new Size(inputW, 150),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(241, 245, 249)
            };

            Label lblVerifyTitle = new Label
            {
                Text = "Verification Code",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(12, 10),
                AutoSize = true
            };
            pnlCode.Controls.Add(lblVerifyTitle);

            lblTestCode = new Label
            {
                Text = "No code generated yet",
                Font = new Font("Consolas", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                Location = new Point(12, 40),
                AutoSize = true
            };
            pnlCode.Controls.Add(lblTestCode);

            btnGenerateCode = new Button
            {
                Text = "Generate Code",
                Location = new Point(12, 80),
                Size = new Size(130, 34),
                BackColor = Color.FromArgb(30, 58, 138),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGenerateCode.FlatAppearance.BorderSize = 0;
            btnGenerateCode.Click += BtnGenerateCode_Click;
            pnlCode.Controls.Add(btnGenerateCode);

            Label lblCodeInput = new Label
            {
                Text = "Enter code:",
                AutoSize = true,
                Location = new Point(150, 88)
            };
            pnlCode.Controls.Add(lblCodeInput);

            txtCode = new TextBox
            {
                Location = new Point(210, 82),
                Size = new Size(120, 32),
                MaxLength = 6
            };
            pnlCode.Controls.Add(txtCode);

            btnVerifyCode = new Button
            {
                Text = "Verify",
                Location = new Point(340, 80),
                Size = new Size(80, 34),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            btnVerifyCode.FlatAppearance.BorderSize = 0;
            btnVerifyCode.Click += BtnVerifyCode_Click;
            pnlCode.Controls.Add(btnVerifyCode);

            y += 150 + gap;

            lblStatus = new Label
            {
                Text = "",
                AutoSize = true,
                Location = new Point(60, y),
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 9)
            };
            y += 22;

            btnRegister = new Button
            {
                Text = "Register Account",
                Location = new Point(60, y),
                Size = new Size(inputW, 40),
                BackColor = Color.FromArgb(30, 58, 138),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;
            y += 46;

            btnBackToLogin = new Button
            {
                Text = "Back to Login",
                Location = new Point(60, y),
                Size = new Size(inputW, 34),
                BackColor = Color.FromArgb(148, 163, 184),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBackToLogin.FlatAppearance.BorderSize = 0;
            btnBackToLogin.Click += (s, e) => Close();

            Controls.Add(lblTitle);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblStudentNo);
            Controls.Add(txtStudentNo);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(pnlCode);
            Controls.Add(lblStatus);
            Controls.Add(btnRegister);
            Controls.Add(btnBackToLogin);
        }

        private void BtnGenerateCode_Click(object sender, EventArgs e)
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            int value = Math.Abs(BitConverter.ToInt32(bytes, 0)) % 1000000;
            _verificationCode = value.ToString("D6");
            _codeExpiry = DateTime.Now.AddMinutes(5);
            _codeVerified = false;

            lblTestCode.Text = _verificationCode;
            lblTestCode.ForeColor = Color.FromArgb(30, 58, 138);

            btnVerifyCode.Enabled = true;
            btnRegister.Enabled = false;
            lblStatus.Text = "Code generated. Check the label above and enter it below.";
            lblStatus.ForeColor = Color.FromArgb(30, 58, 138);
        }

        private void BtnVerifyCode_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                lblStatus.Text = "Please enter the code.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            if (DateTime.Now > _codeExpiry)
            {
                lblStatus.Text = "Code expired. Generate a new one.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            if (txtCode.Text.Trim() == _verificationCode)
            {
                _codeVerified = true;
                btnRegister.Enabled = true;
                lblStatus.Text = "Code verified. You can now register.";
                lblStatus.ForeColor = Color.FromArgb(16, 185, 129);
            }
            else
            {
                lblStatus.Text = "Incorrect code. Try again.";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (!_codeVerified)
            {
                lblStatus.Text = "Please verify the code first.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            string email = txtEmail.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string studentNo = txtStudentNo.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(studentNo) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "All fields are required.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                lblStatus.Text = "Please enter a valid school email.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            if (password != confirm)
            {
                lblStatus.Text = "Passwords do not match.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            if (password.Length < 6)
            {
                lblStatus.Text = "Password must be at least 6 characters.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            bool success = AppRepository.AddUser(
                email.Split('@')[0],
                password,
                fullName,
                email,
                studentNo,
                isAdmin: false
            );

            if (success)
            {
                lblStatus.Text = "Account created successfully! You can now login.";
                lblStatus.ForeColor = Color.FromArgb(16, 185, 129);
                btnRegister.Enabled = false;

                var timer = new System.Windows.Forms.Timer { Interval = 2000 };
                timer.Tick += (s, args) =>
                {
                    timer.Stop();
                    Close();
                };
                timer.Start();
            }
            else
            {
                lblStatus.Text = "Username or email already exists.";
                lblStatus.ForeColor = Color.Red;
            }
        }
    }
}
