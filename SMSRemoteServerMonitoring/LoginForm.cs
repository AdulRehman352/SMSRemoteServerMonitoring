
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SMSRemoteServerMonitoring
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!;

        private readonly string connectionString =
            "Server=MANI-PC;Database=SMSRemoteMonitoringDB;Integrated Security=True;TrustServerCertificate=True;";

        public LoginForm()
        {
            InitializeComponent();
            CreateLoginUI();
        }

        private void CreateLoginUI()
        {
            Text = "SMS Remote Server Monitoring - Admin Login";
            Size = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(12, 20, 35);
            Font = new Font("Segoe UI", 10);

            Panel loginPanel = new Panel
            {
                Size = new Size(440, 520),
                Location = new Point(320, 70),
                BackColor = Color.FromArgb(25, 38, 58)
            };

            Label lblTitle = new Label
            {
                Text = "SERVER MONITOR",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 45),
                Size = new Size(380, 50)
            };

            Label lblSubtitle = new Label
            {
                Text = "ADMINISTRATOR LOGIN",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 170, 255),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 110),
                Size = new Size(380, 35)
            };

            Label lblUser = new Label
            {
                Text = "Username",
                ForeColor = Color.White,
                Location = new Point(50, 180),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(50, 210),
                Size = new Size(340, 40),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(40, 55, 75),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPass = new Label
            {
                Text = "Password",
                ForeColor = Color.White,
                Location = new Point(50, 275),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(50, 305),
                Size = new Size(340, 40),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(40, 55, 75),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            chkShowPassword = new CheckBox
            {
                Text = "Show Password",
                ForeColor = Color.LightGray,
                Location = new Point(50, 360),
                AutoSize = true
            };

            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(50, 415),
                Size = new Size(340, 50),
                BackColor = Color.FromArgb(0, 130, 220),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            Label lblFooter = new Label
            {
                Text = "SMS-Based Remote Server Monitoring System",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 480),
                Size = new Size(400, 25)
            };

            loginPanel.Controls.Add(lblTitle);
            loginPanel.Controls.Add(lblSubtitle);
            loginPanel.Controls.Add(lblUser);
            loginPanel.Controls.Add(txtUsername);
            loginPanel.Controls.Add(lblPass);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(chkShowPassword);
            loginPanel.Controls.Add(btnLogin);
            loginPanel.Controls.Add(lblFooter);

            Controls.Add(loginPanel);
            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter username and password.",
                    "Login Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;

            try
            {
                using SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();

                string query = @"
                    SELECT PasswordHash, PasswordSalt
                    FROM dbo.AdminUsers
                    WHERE Username = @Username AND IsActive = 1";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    byte[] storedHash = (byte[])reader["PasswordHash"];
                    byte[] salt = (byte[])reader["PasswordSalt"];

                    byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                        password,
                        salt,
                        210000,
                        HashAlgorithmName.SHA256,
                        32);

                    if (CryptographicOperations.FixedTimeEquals(
                        enteredHash, storedHash))
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }
                }

                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection error:\n" + ex.Message,
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    btnLogin.Enabled = true;
            }
        }
    }
}
