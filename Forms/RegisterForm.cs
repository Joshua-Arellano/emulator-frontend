using System;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FinalProject
{

    public partial class RegisterForm : Form
    {
        private readonly AccountContext _accountContext;

        // Private strings
        private const string EMAIL_REGEX = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
        private const string MSG_ALL_FIELDS = "Please enter all fields.";
        private const string MSG_INVALID_EMAIL = "Please enter a valid email address.";
        private const string MSG_USERNAME_EXISTS = "Username already exists.";
        private const string MSG_PASSWORD_MISMATCH = "Passwords do not match.";
        private const string MSG_ACCOUNT_CREATED = "Account created successfully!\n You can now close the window";

        public RegisterForm(string username = "", string password = "")
        {
            InitializeComponent();
            _accountContext = new AccountContext();

            // Pre-fill if user input was typed in login
            if (!string.IsNullOrWhiteSpace(username))
            {
                txtUsername.Text = username;
            }
            if (!string.IsNullOrWhiteSpace(password))
            {
                txtPassword.Text = password;
            }

            txtEmail.Focus();
        }

        // Validates email format
        private bool IsValidEmail(string email)
        {
            try
            {
                return Regex.IsMatch(email, EMAIL_REGEX);
            }
            catch
            {
                return false;
            }
        }

        // Checks if user already exists
        private bool UsernameExists(string username)
        {
            try
            {
                return _accountContext.Accounts.Any(a => a.AccountUsername == username);
            }
            catch
            {
                return false;
            }
        }

        // Creates account and hashes password with BCrypt
        private void CreateAccount(string email, string username, string password)
        {
            try
            {
                Account newAccount = new Account()
                {
                    AccountEmail = email,
                    AccountUsername = username,
                    AccountPassword = BCrypt.Net.BCrypt.HashPassword(password),
                    AccountIsAdmin = false,
                    AccountEmuFolderPath = string.Empty,
                    AccountSystemRomPath = string.Empty,
                    AccountSystemManualPath = string.Empty
                };

                _accountContext.Accounts.Add(newAccount);
                _accountContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating account: {ex.Message}");
            }
        }

        // Handles validation and creates user
        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtConfirmPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    throw new Exception(MSG_ALL_FIELDS);
                }

                if (!IsValidEmail(txtEmail.Text))
                {
                    throw new Exception(MSG_INVALID_EMAIL);
                }

                if (UsernameExists(txtUsername.Text))
                {
                    throw new Exception(MSG_USERNAME_EXISTS);
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    throw new Exception(MSG_PASSWORD_MISMATCH);
                }

                CreateAccount(txtEmail.Text, txtUsername.Text, txtPassword.Text);
                lblRegisterDisplay.Text = MSG_ACCOUNT_CREATED;
                lblRegisterDisplay.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                lblRegisterDisplay.Text = ex.Message;
                lblRegisterDisplay.ForeColor = Color.Red;
            }
        }
    }
}