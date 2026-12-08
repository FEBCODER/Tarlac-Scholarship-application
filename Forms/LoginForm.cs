using System.Drawing;
using scholarship_Application.Models;
using scholarship_Application.Enums;

namespace scholarship_Application.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();

        var btnRegister = new Button
        {
            Text = "Create new account",
            Location = new Point(42, 322),
            Size = new Size(289, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(148, 163, 184),
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.Click += btnRegister_Click;
        pnlMain.Controls.Add(btnRegister);
    }

    private void btnRegister_Click(object sender, EventArgs e)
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
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text.Trim();
        if (username.Length == 0)
        {
            lblError.Text = "Type a username to continue.";
            txtUsername.Focus();
            return;
        }

        User? user = scholarship_Application.Data.AppRepository.SignIn(username, password);

        if (user is null)
        {
            lblError.Text = "Wrong username or password.";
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

    public void Reset()
    {
        Show();
        txtPassword.Clear();
        txtUsername.SelectAll();
        txtUsername.Focus();
    }

    
}
