using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using scholarship_Application.Data;
using scholarship_Application.Models;
using scholarship_Application.Enums;

namespace scholarship_Application.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        private DateTime _codeExpiry = DateTime.MinValue;

        public ForgotPasswordForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        // Show the forgot password flow modally and return the username, or null if cancelled
        public static string? ShowForgotPassword(IWin32Window owner)
        {
            // Step 1: Ask for username or email
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter your username or email address to reset your password:",
                "Forgot Password",
                "",
                -1, -1);

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show(owner, "Input cancelled.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            // Generate verification code
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            int value = Math.Abs(BitConverter.ToInt32(bytes, 0)) % 1000000;
            string verificationCode = value.ToString("D6");
            DateTime codeExpiry = DateTime.Now.AddMinutes(5);

            // Step 2: Show the code in a MessageBox so user can copy it
            string codeMessage = $"Your 6-digit verification code is:\n\n{verificationCode}\n\n" +
                "You can copy this code and enter it below, or click OK to verify:";
            if (MessageBox.Show(owner, codeMessage, "Verification Code", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                // Step 3: Ask user to enter the code they copied
                string enteredCode = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter the 6-digit verification code you copied:",
                    "Verify Code",
                    "",
                    -1, -1);

                if (string.IsNullOrWhiteSpace(enteredCode))
                {
                    MessageBox.Show(owner, "Verification cancelled.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return null;
                }

                if (enteredCode != verificationCode)
                {
                    MessageBox.Show(owner, "Incorrect verification code.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
            else
            {
                return null;
            }

            // Step 3: Ask for new password
            string newPassword = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new password (minimum 6 characters):",
                "Reset Password",
                "",
                -1, -1);

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                MessageBox.Show(owner, "Password must be at least 6 characters.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            // Confirm password
            string confirmPassword = Microsoft.VisualBasic.Interaction.InputBox(
                "Confirm new password:",
                "Confirm Password",
                "",
                -1, -1);

            if (newPassword != confirmPassword)
            {
                MessageBox.Show(owner, "Passwords do not match.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            // Determine username from input (if it contains @, use part before @)
            string username = input;
            if (input.Contains("@"))
            {
                username = input.Split('@')[0];
            }

            // Update user's password in database (uses new ResetPassword method)
            // This updates the existing user rather than creating a new one
            bool success = AppRepository.ResetPassword(username, newPassword);

            if (success)
            {
                MessageBox.Show(owner, "Password reset successfully! You can now login.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return username;
            }
            else
            {
                MessageBox.Show(owner, "Username not found. Please register or login instead.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void InitializeComponent()
        {
            // No designer components - all interactions via InputBox/MessageBox
        }
    }
}