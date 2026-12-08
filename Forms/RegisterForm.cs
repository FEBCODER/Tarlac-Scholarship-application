using System;
using System.Security.Cryptography;
using System.Windows.Forms;
using scholarship_Application.Data;

namespace scholarship_Application.Forms
{
    public partial class RegisterForm : Form
    {
        private string _verificationCode = "";
        private DateTime _codeExpiry = DateTime.MinValue;
        private bool _codeVerified = false;

        public RegisterForm()
        {
            InitializeComponent();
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
            lblTestCode.ForeColor = Color.FromArgb(23, 93, 186);

            btnVerifyCode.Enabled = true;
            btnVerifyCode.BackColor = Color.FromArgb(16, 185, 129);
            btnVerifyCode.ForeColor = Color.White;
            btnRegister.Enabled = false;

            lblStatus.Text = "Code generated. Enter the 6-digit code above.";
            lblStatus.ForeColor = Color.FromArgb(23, 93, 186);
        }

        private void BtnVerifyCode_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                lblStatus.Text = "Please enter the code.";
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
                return;
            }

            if (DateTime.Now > _codeExpiry)
            {
                lblStatus.Text = "Code expired. Generate a new one.";
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
                return;
            }

            if (txtCode.Text.Trim() == _verificationCode)
            {
                _codeVerified = true;
                btnRegister.Enabled = true;
                lblStatus.Text = "Code verified. Click Register Account.";
                lblStatus.ForeColor = Color.FromArgb(16, 185, 129);
            }
            else
            {
                lblStatus.Text = "Incorrect code. Try again.";
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (!_codeVerified)
            {
                lblStatus.Text = "Please verify the code first.";
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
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
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                lblStatus.Text = "Please enter a valid school email.";
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
                return;
            }

            if (password != confirm)
            {
                lblStatus.Text = "Passwords do not match.";
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
                return;
            }

            if (password.Length < 6)
            {
                lblStatus.Text = "Password must be at least 6 characters.";
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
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
                lblStatus.Text = "Account created successfully!";
                lblStatus.ForeColor = Color.FromArgb(16, 185, 129);
                btnRegister.Enabled = false;

                var timer = new System.Windows.Forms.Timer { Interval = 1800 };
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
                lblStatus.ForeColor = Color.FromArgb(199, 56, 56);
            }
        }
    }
}
