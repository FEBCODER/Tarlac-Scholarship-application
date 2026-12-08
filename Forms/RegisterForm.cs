using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using scholarship_Application.Data;

namespace scholarship_Application.Forms
{
    public class RegisterForm : Form
    {
        private static readonly Color Primary = Color.FromArgb(23, 93, 186);
        private static readonly Color PrimaryDark = Color.FromArgb(15, 65, 130);
        private static readonly Color Surface = Color.FromArgb(247, 250, 254);
        private static readonly Color CardBg = Color.White;
        private static readonly Color TextMain = Color.FromArgb(24, 41, 74);
        private static readonly Color TextMuted = Color.FromArgb(105, 115, 130);
        private static readonly Color Border = Color.FromArgb(214, 221, 230);
        private static readonly Color Error = Color.FromArgb(199, 56, 56);
        private static readonly Color Success = Color.FromArgb(16, 185, 129);

        private Panel pnlCard;
        private Panel pnlScroll;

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
            Size = new Size(520, 780);
            MinimumSize = new Size(520, 700);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            BackColor = Surface;

            BuildUi();
        }

        private void BuildUi()
        {
            // Outer scrollable card - centers content and prevents overflow overlap
            pnlCard = new Panel
            {
                BackColor = CardBg,
                Location = new Point(0, 0),
                Size = new Size(460, 740),
                Anchor = AnchorStyles.None
            };
            pnlCard.Paint += (s, e) =>
            {
                var rect = pnlCard.ClientRectangle;
                using var pen = new Pen(Border, 1);
                e.Graphics.DrawRectangle(pen, rect.Left, rect.Top, rect.Width - 1, rect.Height - 1);
            };

            pnlScroll = new Panel
            {
                AutoScroll = true,
                Location = new Point(0, 0),
                Size = pnlCard.Size,
                BackColor = Color.Transparent
            };
            pnlCard.Controls.Add(pnlScroll);

            int x = 30;
            int w = pnlCard.Width - 60;
            int y = 24;

            // Header
            lblTitle = new Label
            {
                Text = "Student Registration",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = TextMain,
                AutoSize = true,
                Location = new Point(x, y)
            };
            pnlScroll.Controls.Add(lblTitle);
            y += lblTitle.Height + 6;

            lblSubtitle = new Label
            {
                Text = "Create your Tarlac City scholarship account",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(x, y)
            };
            pnlScroll.Controls.Add(lblSubtitle);
            y += lblSubtitle.Height + 26;

            // --- Field helper ---
            void AddField(Label lbl, TextBox txt, string labelText, string placeholder, bool isPassword)
            {
                lbl.Text = labelText + " *";
                lbl.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                lbl.ForeColor = TextMain;
                lbl.AutoSize = true;
                lbl.Location = new Point(x, y);
                pnlScroll.Controls.Add(lbl);
                y += lbl.Height + 6;

                txt.Location = new Point(x, y);
                txt.Size = new Size(w, 42);
                txt.Font = new Font("Segoe UI", 10.5f);
                txt.PlaceholderText = placeholder;
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = Surface;
                txt.ForeColor = TextMain;
                if (isPassword) txt.UseSystemPasswordChar = true;
                pnlScroll.Controls.Add(txt);
                y += txt.Height + 18;
            }

            lblEmail = new Label();
            txtEmail = new TextBox();
            AddField(lblEmail, txtEmail, "School Email", "example@tarlac.gov.ph", false);

            lblFullName = new Label();
            txtFullName = new TextBox();
            AddField(lblFullName, txtFullName, "Full Name", "Juan Dela Cruz", false);

            lblStudentNo = new Label();
            txtStudentNo = new TextBox();
            AddField(lblStudentNo, txtStudentNo, "Student Number", "2023-0001", false);

            lblPassword = new Label();
            txtPassword = new TextBox();
            AddField(lblPassword, txtPassword, "Password", "••••••••", true);

            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            AddField(lblConfirmPassword, txtConfirmPassword, "Confirm Password", "••••••••", true);

            // --- Verification panel ---
            pnlVerify = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, 116),
                BackColor = Color.FromArgb(241, 245, 249),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblVerifyTitle = new Label
            {
                Text = "Verification Code",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = TextMain,
                Location = new Point(14, 12),
                AutoSize = true
            };
            pnlVerify.Controls.Add(lblVerifyTitle);

            lblTestCode = new Label
            {
                Text = "-- -- --",
                Font = new Font("Consolas", 20, FontStyle.Bold),
                ForeColor = Primary,
                Location = new Point(14, 44),
                AutoSize = true
            };
            pnlVerify.Controls.Add(lblTestCode);

            btnGenerateCode = new Button
            {
                Text = "Generate Code",
                Location = new Point(14, 78),
                Size = new Size(132, 34),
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
                Location = new Point(206, 80),
                Size = new Size(108, 32),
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
                Location = new Point(328, 78),
                Size = new Size(86, 34),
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

            pnlScroll.Controls.Add(pnlVerify);
            y += pnlVerify.Height + 20;

            // --- Status label ---
            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Error,
                AutoSize = true,
                Location = new Point(x, y),
                MaximumSize = new Size(w, 0)
            };
            pnlScroll.Controls.Add(lblStatus);
            y += 30; // reserve space for up to 2 lines

            // --- Register button ---
            btnRegister = new Button
            {
                Text = "Register Account",
                Location = new Point(x, y),
                Size = new Size(w, 48),
                BackColor = Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;
            pnlScroll.Controls.Add(btnRegister);
            y += btnRegister.Height + 20;

            // --- Back to Login ---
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
            pnlScroll.Controls.Add(btnBackToLogin);
            y += btnBackToLogin.Height + 24;

            pnlScroll.Size = new Size(w, y);

            // Center the card
            pnlCard.Location = new Point((ClientSize.Width - pnlCard.Width) / 2, (ClientSize.Height - pnlCard.Height) / 2);
            Controls.Add(pnlCard);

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
