using System;
using System.Drawing;
using scholarship_Application.Data;
using scholarship_Application.Models;
using scholarship_Application.Enums;

namespace scholarship_Application.Forms;

public partial class LoginForm : Form
{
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
        string? username = ForgotPasswordForm.ShowForgotPassword(this);

        if (username != null)
        {
            lblError.Text = "Password reset successfully! You can now login.";
            lblError.ForeColor = Color.FromArgb(16, 185, 129);
        }
        else
        {
            lblError.Text = "Password reset cancelled.";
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