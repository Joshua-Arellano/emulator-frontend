using System;
using System.Windows.Forms;
using System.Drawing;
using FinalProject.Services;
using BCrypt.Net;

namespace FinalProject
{
    public partial class AccountPanel : UserControl
    {
        private readonly Account _currentUser;
        private readonly IAccountService _accountService;
        private Account _updateAccount;

        private TableLayoutPanel tlpContent;
        private Label lblUsername;
        private Label lblAccountHeader;
        private TextBox txtEmailChange;
        private TextBox txtUsernameChange;
        private TextBox txtPasswordChange;
        private TextBox txtPasswordConfirm;

        public AccountPanel(Account user)
        {
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _updateAccount = new Account { AccountID = _currentUser.AccountID };
            _accountService = new AccountService();
            InitializeControls();
        }

        private void InitializeControls()
        {
            tlpContent = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Name = "pnlContent",
                ColumnCount = 2,
                RowCount = 5,
                AutoScroll = true,
                Padding = new Padding(115, 10, 10, 10)
            };
    
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.Controls.Add(tlpContent);

            lblUsername = CreateLabel($"Hello {_currentUser.AccountUsername}\n", 20, true);
            lblAccountHeader = CreateLabel("\nAccount Information:", 18, true);

            CreateTextBoxes();
            AddControlsToLayout();
        }

        private Label CreateLabel(string text, int fontSize, bool isBold)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Liberation Serif", fontSize, isBold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true
            };
        }

        private TextBox CreateTextBox(string initialText, bool isPassword = false)
        {
            return new TextBox
            {
                Text = initialText,
                Font = new Font("Liberation Serif", 14, FontStyle.Regular),
                Size = new Size(250, 20),
                Margin = new Padding(20, 20, 0, 0),
                PasswordChar = isPassword ? '*' : '\0'
            };
        }

        private void CreateTextBoxes()
        {
            txtEmailChange = CreateTextBox(_currentUser.AccountEmail);
            txtUsernameChange = CreateTextBox(_currentUser.AccountUsername);
            txtPasswordChange = CreateTextBox("", isPassword: true);
            txtPasswordConfirm = CreateTextBox("", isPassword: true);
        }

        private void AddControlsToLayout()
        {
            AddLabelAndControl(lblUsername, null, 0, 0, 2);
            AddLabelAndControl(lblAccountHeader, null, 1, 0, 2);
            AddLabelAndControl(CreateLabel("\n- Change Email:", 14, false), txtEmailChange, 2, 0);
            AddLabelAndControl(CreateLabel("\n- Change Username:", 14, false), txtUsernameChange, 3, 0);
            AddLabelAndControl(CreateLabel("\n- Change Password:", 14, false), txtPasswordChange, 4, 0);
            AddLabelAndControl(CreateLabel("\n- Confirm New Password:", 14, false), txtPasswordConfirm, 5, 0);
            
            Button btnChangeAccount = new Button
            {
                Text = "Save Changes",
                Font = new Font("Liberation Serif", 14, FontStyle.Regular),
                Size = new Size(150, 40),
                Margin = new Padding(20, 20, 0, 0)
            };
            btnChangeAccount.Click += BtnChangeAccount_Click;
            tlpContent.Controls.Add(btnChangeAccount, 1, 6);
        }

        private void AddLabelAndControl(Label label, TextBox textBox, int row, int startCol = 0, int colSpan = 1)
        {
            if (colSpan > 1)
            {
                tlpContent.Controls.Add(label, startCol, row);
                tlpContent.SetColumnSpan(label, colSpan);
            }
            else
            {
                tlpContent.Controls.Add(label, startCol, row);
                if (textBox != null)
                {
                    tlpContent.Controls.Add(textBox, startCol + 1, row);
                }
            }
        }

        private void BtnChangeAccount_Click(object sender, EventArgs e)
        {
            try
            {
                ValidatePasswordsMatch();
                
                _updateAccount.AccountEmail = txtEmailChange.Text != _currentUser.AccountEmail 
                    ? txtEmailChange.Text 
                    : _currentUser.AccountEmail;
                
                _updateAccount.AccountUsername = txtUsernameChange.Text != _currentUser.AccountUsername 
                    ? txtUsernameChange.Text 
                    : _currentUser.AccountUsername;
                
                _updateAccount.AccountPassword = !string.IsNullOrEmpty(txtPasswordChange.Text) 
                    ? BCrypt.Net.BCrypt.HashPassword(txtPasswordChange.Text) 
                    : _currentUser.AccountPassword;

                _accountService.UpdateAccount(_updateAccount);

                txtPasswordChange.Clear();
                txtPasswordConfirm.Clear();
                MessageBox.Show("Account information updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ValidatePasswordsMatch()
        {
            if (!string.IsNullOrEmpty(txtPasswordChange.Text) && txtPasswordChange.Text != txtPasswordConfirm.Text)
            {
                throw new Exception("Passwords do not match. Please confirm your new password.");
            }
        }
    }
}