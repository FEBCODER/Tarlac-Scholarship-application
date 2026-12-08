using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using scholarship_Application.Data;

namespace scholarship_Application.Forms
{
    public class RegisterForm : Form
    {
        // ---- Colors ----
        private static readonly Color Primary = Color.FromArgb(23, 93, 186);
        private static readonly Color PrimaryDark = Color.FromArgb(15, 65, 130);
        private static readonly Color Surface = Color.FromArgb(247, 250, 254);
        private static readonly Color CardBg = Color.White;
        private static readonly Color TextMain = Color.FromArgb(24, 41, 74);
        private static readonly Color TextMuted = Color.FromArgb(105, 115, 130);
        private static readonly Color Border = Color.FromArgb(214, 221, 230);
        private static readonly Color Error = Color.FromArgb(199, 56, 56);
        private static readonly Color Success = Color.FromArgb(16, 185, 129);

        // ---- Controls ----
        private Panel pnlCard;
        private Label lblTitle;
        private Label lblSubtitle;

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

        private Panel pnlVerify;
        private Label lblVerifyTitle;
        private Label lblTestCode;
        private Button btnGenerateCode;
        private TextBox txtCode;
        private Button btnVerifyCode;

        private Label lblStatus;

        private Button btnRegister;
        private Button btnBackToLogin;

        private string _verificationCode = "";
        private DateTime _codeExpiry = DateTime.MinValue;
        private bool _codeVerified = false;

        public RegisterForm()
        {
            Text = "Create New Account - Tarlac Scholarship";
            Size = new Size(500, 720);
            MinimumSize = new Size(500, 720);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            BackColor = Surface;

            BuildUi();
        }

        private void BuildUi()
        {
            // Outer card panel
            pnlCard = new Panel
            {
                BackColor = CardBg,
                Location = new Point(0, 0),
                Size = new Size(460, 690),
                Anchor = AnchorStyles.None
            };
            pnlCard.Paint += (s, e) =>
            {
                var rect = pnlCard.ClientRectangle;
                using var pen = new Pen(Border, 1);
                e.Graphics.DrawRectangle(pen, rect.Left, rect.Top, rect.Width - 1, rect.Height - 1);
            };

            int cx = pnlCard.Width / 2;
            int x = 30;
            int w = pnlCard.Width - 60;
            int y = 30;

            // Header
            lblTitle = new Label
            {
                Text = "Student Registration",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = TextMain,
                AutoSize = true,
                Location = new Point(x, y)
            };
            y += lblTitle.Height + 4;

            lblSubtitle = new Label
            {
                Text = "Create your Tarlac City scholarship account",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(x, y)
            };
            y += lblSubtitle.Height + 24;

            // Helper: field builder
            TextBox AddField(string label, string placeholder, bool isPassword = false)
            {
                var lb = new Label
                {
                    Text = label + " *",
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = TextMain,
                    AutoSize = true,
                    Location = new Point(x, y)
                };
                pnlCard.Controls.Add(lb);
                y += lb.Height + 6;

                var tb = new TextBox
                {
                    Location = new Point(x, y),
                    Size = new Size(w, 40),
                    Font = new Font("Segoe UI", 10.5f),
                    PlaceholderText = placeholder,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Surface,
                    ForeColor = TextMain
                };
                if (isPassword) tb.UseSystemPasswordChar = true;
                pnlCard.Controls.Add(tb);
                y += tb.Height + 16;
                return tb;
            }

            lblEmail = new Label
            {
                Text = "School Email *",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TextMain,
                AutoSize = true,
                Location = new Point(x, y)
            };
            pnlCard.Controls.Add(lblEmail);
            y += lblEmail.Height + 6;

            txtEmail = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 40),
                Font = new Font("Segoe UI", 10.5f),
                PlaceholderText = "example@tarlac.gov.ph",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Surface,
                ForeColor = TextMain
            };
            pnlCard.Controls.Add(txtEmail);
            y += txtEmail.Height + 16;

            lblFullName = new Label
            {
                Text = "Full Name *",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TextMain,
                AutoSize = true,
                Location = new Point(x, y)
            };
            pnlCard.Controls.Add(lblFullName);
            y += lblFullName.Height + 6;

            txtFullName = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 40),
                Font = new Font("Segoe UI", 10.5f),
                PlaceholderText = "Juan Dela Cruz",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Surface,
                ForeColor = TextMain
            };
            pnlCard.Controls.Add(txtFullName);
            y += txtFullName.Height + 16;

            lblStudentNo = new Label
            {
                Text = "Student Number *",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TextMain,
                AutoSize = true,
                Location = new Point(x, y)
            };
            pnlCard.Controls.Add(lblStudentNo);
            y += lblStudentNo.Height + 6;

            txtStudentNo = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 40),
                Font = new Font("Segoe UI", 10.5f),
                PlaceholderText = "2023-0001",
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Surface,
                ForeColor = TextMain
            };
            pnlCard.Controls.Add(txtStudentNo);
            y += txtStudentNo.Height + 16;

            lblPassword = new Label
            {
                Text = "Password *",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TextMain,
                AutoSize = true,
                Location = new Point(x, y)
            };
            pnlCard.Controls.Add(lblPassword);
            y += lblPassword.Height + 6;

            txtPassword = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 40),
                Font = new Font("Segoe UI", 10.5f),
                PlaceholderText = "••••••••",
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Surface,
                ForeColor = TextMain
            };
            pnlCard.Controls.Add(txtPassword);
            y += txtPassword.Height + 16;

            lblConfirmPassword = new Label
            {
                Text = "Confirm Password *",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TextMain,
                AutoSize = true,
                Location = new Point(x, y)
            };
            pnlCard.Controls.Add(lblConfirmPassword);
            y += lblConfirmPassword.Height + 6;

            txtConfirmPassword = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 40),
                Font = new Font("Segoe UI", 10.5f),
                PlaceholderText = "••••••••",
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Surface,
                ForeColor = TextMain
            };
            pnlCard.Controls.Add(txtConfirmPassword);
            y += txtConfirmPassword.Height + 24;

            // Verification panel
            pnlVerify = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, 118),
                BackColor = Color.FromArgb(241, 245, 249),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblVerifyTitle = new Label
            {
                Text = "Verification Code",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = TextMain,
                Location = new Point(16, 12),
                AutoSize = true
            };
            pnlVerify.Controls.Add(lblVerifyTitle);

            lblTestCode = new Label
            {
                Text = "-- -- --",
                Font = new Font("Consolas", 20, FontStyle.Bold),
                ForeColor = Primary,
                Location = new Point(16, 42),
                AutoSize = true
            };
            pnlVerify.Controls.Add(lblTestCode);

            btnGenerateCode = new Button
            {
                Text = "Generate Code",
                Location = new Point(16, 78),
                Size = new Size(130, 34),
                BackColor = Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnGenerateCode.FlatAppearance.BorderSize = 0;
            btnGenerateCode.Click += BtnGenerateCode_Click;
            pnlVerify.Controls.Add(btnGenerateCode);

            Label lblEnter = new Label
            {
                Text = "Enter code:",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = TextMuted,
                Location = new Point(160, 86),
                AutoSize = true
            };
            pnlVerify.Controls.Add(lblEnter);

            txtCode = new TextBox
            {
                Location = new Point(216, 80),
                Size = new Size(110, 32),
                Font = new Font("Consolas", 11f),
                MaxLength = 6,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Surface,
                ForeColor = TextMain
            };
            pnlVerify.Controls.Add(txtCode);

            btnVerifyCode = new Button
            {
                Text = "Verify",
                Location = new Point(340, 78),
                Size = new Size(84, 34),
                BackColor = Color.FromArgb(230, 230, 230),
                ForeColor = TextMuted,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnVerifyCode.FlatAppearance.BorderSize = 0;
            btnVerifyCode.Click += BtnVerifyCode_Click;
            pnlVerify.Controls.Add(btnVerifyCode);

            pnlCard.Controls.Add(pnlVerify);
            y += pnlVerify.Height + 20;

            // Status label
            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Error,
                AutoSize = true,
                Location = new Point(x, y)
            };
            pnlCard.Controls.Add(lblStatus);
            y += lblStatus.Height + 14;

            // Register button
            btnRegister = new Button
            {
                Text = "Register Account",
                Location = new Point(x, y),
                Size = new Size(w, 44),
                BackColor = Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;
            pnlCard.Controls.Add(btnRegister);
            y += btnRegister.Height + 16;

            // Back to login
            btnBackToLogin = new Button
            {
                Text = "Back to Login",
                Location = new Point(x, y),
                Size = new Size(w, 38),
                BackColor = Color.Transparent,
                ForeColor = PrimaryDark,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btnBackToLogin.FlatAppearance.BorderSize = 0;
            btnBackToLogin.Click += (s, e) => Close();
            pnlCard.Controls.Add(btnBackToLogin);

            pnlCard.Location = new Point((ClientSize.Width - pnlCard.Width) / 2, (ClientSize.Height - pnlCard.Height) / 2);
            Controls.Add(pnlCard);

            // Center card when resized
            Resize += (s, e) =>
            {
                pnlCard.Location = new Point((ClientSize.Width - pnlCard.Width) / 2, (ClientSize.Height - pnlCard.Height) / 2);
            };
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
            lblTestCode.ForeColor = Primary;

            btnVerifyCode.Enabled = true;
            btnVerifyCode.BackColor = Success;
            btnVerifyCode.ForeColor = Color.White;
            btnRegister.Enabled = false;

            lblStatus.Text = "Code generated. Enter the 6-digit code above.";
            lblStatus.ForeColor = Primary;
        }

        private void BtnVerifyCode_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                lblStatus.Text = "Please enter the code.";
                lblStatus.ForeColor = Error;
                return;
            }

            if (DateTime.Now > _codeExpiry)
            {
                lblStatus.Text = "Code expired. Generate a new one.";
                lblStatus.ForeColor = Error;
                return;
            }

            if (txtCode.Text.Trim() == _verificationCode)
            {
                _codeVerified = true;
                btnRegister.Enabled = true;
                lblStatus.Text = "Code verified. Click Register Account.";
                lblStatus.ForeColor = Success;
            }
            else
            {
                lblStatus.Text = "Incorrect code. Try again.";
                lblStatus.ForeColor = Error;
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (!_codeVerified)
            {
                lblStatus.Text = "Please verify the code first.";
                lblStatus.ForeColor = Error;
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
                lblStatus.ForeColor = Error;
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                lblStatus.Text = "Please enter a valid school email.";
                lblStatus.ForeColor = Error;
                return;
            }

            if (password != confirm)
            {
                lblStatus.Text = "Passwords do not match.";
                lblStatus.ForeColor = Error;
                return;
            }

            if (password.Length < 6)
            {
                lblStatus.Text = "Password must be at least 6 characters.";
                lblStatus.ForeColor = Error;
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
                lblStatus.ForeColor = Success;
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
                lblStatus.ForeColor = Error;
            }
        }
    }
}
