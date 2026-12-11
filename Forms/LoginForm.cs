using System;
using System.Linq;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class LoginForm : Form
    {
        private readonly AccountContext _accountContext;
        private readonly MainForm _mainForm;

        // Private strings
        private const string MSG_VALIDATION_ERROR = "Please enter both username and password.";
        private const string MSG_LOGIN_ERROR = "Invalid username or password.";
        private const string MSG_DB_ERROR = "Database error";
        private const string MSG_SUCCESS = "Login successful!";

        public LoginForm(MainForm parent = null)
        {
            InitializeComponent();
            _accountContext = new AccountContext();
            _mainForm = parent;
        }

        // Verifies the password with BCrypt which hashes the password
        private static bool VerifyPassword(string password, string hash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hash);
            }
            catch
            {
                return false;
            }
        }

        //Validates login with database 
        private Account ValidateLogin(string username, string password)
        {
            try
            {
                Account account = _accountContext.Accounts
                    .FirstOrDefault(a => a.AccountUsername == username);

                if (account == null)
                    return null;

                if (VerifyPassword(password, account.AccountPassword))
                {
                    return account;
                }
                return null;
            }
            catch (Exception ex)
            {
                lblLoginDisplay.Text = MSG_DB_ERROR + ex.Message;
                lblLoginDisplay.ForeColor = System.Drawing.Color.Red;
                return null;
            }
        }

        // Handles other errors and calls ValidateLogin to sign in
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    throw new Exception(MSG_VALIDATION_ERROR);
                }

                Account loggedInAccount = ValidateLogin(txtUsername.Text, txtPassword.Text);

                if (loggedInAccount != null)
                {
                    lblLoginDisplay.Text = MSG_SUCCESS;
                    lblLoginDisplay.ForeColor = System.Drawing.Color.Green;
                    _mainForm?.SetAccount(loggedInAccount);
                    this.Close();
                }
                else
                {
                    throw new Exception(MSG_LOGIN_ERROR);
                }
            }
            catch (Exception ex)
            {
                lblLoginDisplay.Text = ex.Message;
                lblLoginDisplay.ForeColor = System.Drawing.Color.Red;
            }
        }

        //Creates RegisterForm
        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                using (RegisterForm registerForm = new RegisterForm(txtUsername.Text, txtPassword.Text))
                {
                    registerForm.ShowDialog();
                    _accountContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                lblLoginDisplay.Text = ex.Message;
                lblLoginDisplay.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}