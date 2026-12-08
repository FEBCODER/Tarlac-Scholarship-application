using System;
using System.Drawing;
using System.Security.Cryptography;
using scholarship_Application.Models;
using scholarship_Application.Enums;
using scholarship_Application.Data;

namespace scholarship_Application.Forms;

public partial class LoginForm : Form
{
    private string _verificationCode = "";
    private DateTime _codeExpiry = DateTime.MinValue;
    private bool _codeVerified = false;

    public LoginForm()
    {
        InitializeComponent();
    }

    private void Create_New_AccountBTN_Click(object sender, EventArgs e)
    {
        var reg = new RegisterForm();
        reg.ShowDialog();
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {
        txtUsername.SelectAll();
        txtUsername.Focus();
    }

    private void chkShow_CheckedChanged(object sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShow.Checked;
    }

    private void btnSignIn_Click(object sender, EventArgs e)
    {
        string loginInput = txtUsername.Text.Trim();
        string password = txtPassword.Text.Trim();
        if (loginInput.Length == 0)
        {
            lblError.Text = "Type a username or email to continue.";
            txtUsername.Focus();
            return;
        }

        User? user = AppRepository.SignIn(loginInput, password);

        if (user is null)
        {
            lblError.Text = "Wrong username/email or password.";
            txtPassword.Clear();
            txtPassword.Focus();
            return;
        }

        scholarship_Application.Data.AppSession.Username = user.Username;
        scholarship_Application.Data.AppSession.FullName = user.FullName;
        scholarship_Application.Data.AppSession.StudentNumber = user.StudentNumber;
        scholarship_Application.Data.AppSession.IsAdmin = user.Role == UserRole.Admin;

        DashboardBase shell = user.Role == UserRole.Admin
            ? (DashboardBase)new AdminDashboard(this)
            : new StudentDashboard(this);

        shell.FormClosed += (_, _) =>
        {
            if (!IsDisposed && !Visible)
            {
                Application.Exit();
            }
        };

        Hide();
        shell.Show();

        txtPassword.Clear();
        lblError.Text = "";
    }

    private void forgetpasswordBTN_Click(object sender, EventArgs e)
    {
        // Show forgot password - ask for username or email
        string input = Microsoft.VisualBasic.Interaction.InputBox(
            "Enter your username or email address to reset your password:",
            "Forgot Password",
            "",
            -1, -1);

        if (string.IsNullOrWhiteSpace(input))
        {
            lblError.Text = "Input cancelled.";
            return;
        }

        // Generate verification code
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[4];
        rng.GetBytes(bytes);
        int value = Math.Abs(BitConverter.ToInt32(bytes, 0)) % 1000000;
        _verificationCode = value.ToString("D6");
        _codeExpiry = DateTime.Now.AddMinutes(5);
        _codeVerified = false;

        // Verify the code using InputBox
        string enteredCode = Microsoft.VisualBasic.Interaction.InputBox(
            "A verification code has been sent. Enter the 6-digit code:",
            "Verify Code",
            "",
            -1, -1);

        if (string.IsNullOrWhiteSpace(enteredCode))
        {
            lblError.Text = "Verification cancelled.";
            return;
        }

        if (enteredCode == _verificationCode)
        {
            _codeVerified = true;
            // Reset password - ask for new password
            string newPassword = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new password (minimum 6 characters):",
                "Reset Password",
                "",
                -1, -1);

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                lblError.Text = "Password must be at least 6 characters.";
                return;
            }

            // Confirm password
            string confirmPassword = Microsoft.VisualBasic.Interaction.InputBox(
                "Confirm new password:",
                "Confirm Password",
                "",
                -1, -1);

            if (newPassword != confirmPassword)
            {
                lblError.Text = "Passwords do not match.";
                return;
            }

            // Determine username from input
            string username = input;
            if (input.Contains("@"))
            {
                username = input.Split('@')[0];
            }

            // Add user with new password
            bool success = AppRepository.AddUser(username, newPassword, "", input + "@tarlac.gov.ph", "", false);

            if (success)
            {
                lblError.Text = "Password reset successfully! You can now login.";
                lblError.ForeColor = Color.FromArgb(16, 185, 129);
            }
            else
            {
                lblError.Text = "Username already exists. Please login instead.";
                lblError.ForeColor = Color.FromArgb(199, 56, 56);
            }
        }
        else
        {
            lblError.Text = "Incorrect verification code.";
            lblError.ForeColor = Color.FromArgb(199, 56, 56);
        }
    }


    public void Reset()
    {
        Show();
        txtPassword.Clear();
        txtUsername.SelectAll();
        txtUsername.Focus();
        lblError.Text = "";
    }
    
}