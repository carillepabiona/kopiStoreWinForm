
using kopiStore.Service;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace kopiStore
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        // ==========================================
        // FORM LOAD
        // ==========================================
        private void Login_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            txtUsername.Focus();
        }

        // ==========================================
        // LOGIN BUTTON
        // ==========================================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // CHECK USERNAME
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(
                    "Please enter your username.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsername.Focus();
                return;
            }

            // CHECK PASSWORD
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();

                    // FIND USER ACCOUNT
                    string query = @"
                        SELECT
                            UserID,
                            Username,
                            FirstName,
                            LastName,
                            Email,
                            PasswordHash,
                            IsActive
                        FROM dbo.Users
                        WHERE Username = @Username";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Username", username);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // ACCOUNT DOES NOT EXIST
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Invalid username or password.",
                                    "KopiStore",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                txtPassword.Clear();
                                txtUsername.Focus();
                                return;
                            }

                            // GET ACCOUNT INFORMATION
                            int userId = Convert.ToInt32(
                                reader["UserID"]);

                            string storedUsername =
                                reader["Username"].ToString();

                            string firstName =
                                reader["FirstName"].ToString();

                            string lastName =
                                reader["LastName"].ToString();

                            string email =
                                reader["Email"].ToString();

                            string passwordHash =
                                reader["PasswordHash"].ToString();

                            bool isActive =
                                Convert.ToBoolean(reader["IsActive"]);

                            // CHECK ACCOUNT STATUS
                            if (!isActive)
                            {
                                MessageBox.Show(
                                    "Your account is currently inactive. Please contact the administrator.",
                                    "KopiStore",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            // VERIFY PASSWORD
                            bool isPasswordValid =
                                PasswordHasher.VerifyPassword(
                                    password,
                                    passwordHash);

                            if (!isPasswordValid)
                            {
                                MessageBox.Show(
                                    "Invalid username or password.",
                                    "KopiStore",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                txtPassword.Clear();
                                txtPassword.Focus();
                                return;
                            }

                            // LOGIN SUCCESSFUL
                            MessageBox.Show(
                                "Welcome, " + firstName + "!",
                                "KopiStore",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // OPEN MENU FORM
                            MenuForm menuForm = new MenuForm();

                            this.Hide();

                            menuForm.ShowDialog();

                            this.Close();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Unable to connect to the database.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred.\n\n" + ex.Message,
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // FORGOT PASSWORD
        // ==========================================
        private void linkForgotPassword_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            ForgotPassword forgotPassword = new ForgotPassword();

            this.Hide();

            forgotPassword.ShowDialog();

            this.Show();
        }

        // ==========================================
        // SIGN UP
        // ==========================================
        private void linkSignUp_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            CreateAccount createAccount = new CreateAccount();

            this.Hide();

            createAccount.ShowDialog();

            this.Show();
        }

        // ==========================================
        // PRESS ENTER TO LOGIN
        // ==========================================
        private void txtPassword_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();

                e.SuppressKeyPress = true;
            }
        }
    }
}
