using scholarship_Application.Data;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace scholarship_Application.Forms
{
    public partial class AdminRegisterForm : Form
    {
        private string _verificationCode = "";
        private DateTime _codeExpiry = DateTime.MinValue;
        private bool _codeVerified = false;

        public AdminRegisterForm()
        {
            InitializeComponent();

            btnRegister.Enabled = false;
            btnVerifyCode.Enabled = false;
        }

        private void btnGenerateCode_Click(object sender, EventArgs e)
        {
            _verificationCode = RandomNumberGenerator.GetInt32(1000000).ToString("D6");
            _codeExpiry = DateTime.Now.AddMinutes(5);
            _codeVerified = false;

            lblTestCode.Text = _verificationCode;
            txtCode.Clear();

            btnVerifyCode.Enabled = true;
            btnRegister.Enabled = false;

            ShowStatus("Code generated. Enter the 6-digit code.",
                Color.FromArgb(23, 93, 186));
        }

        private void btnVerifyCode_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_verificationCode))
            {
                ShowStatus("Please generate a verification code first.",
                    Color.FromArgb(199, 56, 56));
                return;
            }

            if (DateTime.Now > _codeExpiry)
            {
                _codeVerified = false;
                btnRegister.Enabled = false;

                ShowStatus("Code expired. Generate a new one.",
                    Color.FromArgb(199, 56, 56));
                return;
            }

            if (txtCode.Text.Trim() == _verificationCode)
            {
                _codeVerified = true;
                btnRegister.Enabled = true;
                btnVerifyCode.Enabled = false;

                ShowStatus("Code verified. Click Create Admin Account.",
                    Color.FromArgb(16, 185, 129));
            }
            else
            {
                ShowStatus("Incorrect code. Try again.",
                    Color.FromArgb(199, 56, 56));
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!_codeVerified || DateTime.Now > _codeExpiry)
            {
                _codeVerified = false;
                btnRegister.Enabled = false;

                ShowStatus("Please verify a new code first.",
                    Color.FromArgb(199, 56, 56));
                return;
            }

            string email = txtEmail.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (email == "" || fullName == "" || username == ""
                || password == "" || confirm == "")
            {
                ShowStatus("All fields are required.",
                    Color.FromArgb(199, 56, 56));
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                ShowStatus("Please enter a valid email.",
                    Color.FromArgb(199, 56, 56));
                return;
            }

            if (password.Length < 6)
            {
                ShowStatus("Password must be at least 6 characters.",
                    Color.FromArgb(199, 56, 56));
                return;
            }

            if (password != confirm)
            {
                ShowStatus("Passwords do not match.",
                    Color.FromArgb(199, 56, 56));
                return;
            }

            try
            {
                bool success = AppRepository.AddUser(
                    username,
                    password,
                    fullName,
                    email,
                    "",
                    isAdmin: true
                );

                if (!success)
                {
                    ShowStatus("Username or email already exists.",
                        Color.FromArgb(199, 56, 56));
                    return;
                }

                _codeVerified = false;
                btnRegister.Enabled = false;
                btnGenerateCode.Enabled = false;

                ShowStatus("Admin account created successfully!",
                    Color.FromArgb(16, 185, 129));

                System.Windows.Forms.Timer timer =
                    new System.Windows.Forms.Timer();

                timer.Interval = 1800;

                timer.Tick += (s, args) =>
                {
                    timer.Stop();
                    timer.Dispose();
                    Close();
                };

                timer.Start();
            }
            catch (Exception ex)
            {
                ShowStatus("Registration failed: " + ex.Message,
                    Color.FromArgb(199, 56, 56));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ShowStatus(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }
    }
}