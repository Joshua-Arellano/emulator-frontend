using System;
using System.Drawing;
using System.Windows.Forms;
using FinalProject.Services;

namespace FinalProject
{
    public partial class SettingsPanel : UserControl
    {
        private readonly Account _currentUser;
        private readonly IAccountService _accountService;

        private Label _lblFilePathHeader;
        private Label _lblFilePathMesen;
        private Label _lblFilePathMesenDoc;
        private Label _lblFilePathRom;
        private Label _lblFilePathManual;
        private TextBox _txtEmuFilePath;
        private TextBox _txtEmuDocumentsPath;
        private TextBox _txtRomFilePath;
        private TextBox _txtManualFilePath;
        private TableLayoutPanel _tlpContent;
        private Button _btnChangePath;

        private const int TEXTBOX_WIDTH = 250;
        private const int TEXTBOX_HEIGHT = 20;
        private const int BUTTON_WIDTH = 125;
        private const int BUTTON_HEIGHT = 45;
        private const int FONT_SIZE_HEADER = 18;
        private const int FONT_SIZE_LABEL = 14;
        private const string FONT = "Liberation Serif";
        private const string MSG_PATH_UPDATED = "File paths updated successfully.";
        private const string MSG_INVALID_PATH = "Please enter valid file paths.";

        public SettingsPanel(Account user, IAccountService accountService)
        {
            _currentUser = user;
            _accountService = accountService;
            InitializeControls();
        }

        private void InitializeControls()
        {
            _tlpContent = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Name = "tlpContent",
                ColumnCount = 2,
                RowCount = 5,
                AutoScroll = true,
                Padding = new Padding(115, 10, 10, 10)
            };

            _tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            _tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            this.Controls.Add(_tlpContent);

            CreateHeaderLabel();
            CreateFilePathLabels();
            CreateFilePathTextBoxes();
            CreateChangePathButton();
            AddControlsToLayout();
        }

        private void CreateHeaderLabel()
        {
            _lblFilePathHeader = new Label
            {
                Text = "\nFile Paths:",
                Font = new Font(FONT, FONT_SIZE_HEADER, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true
            };
        }

        private void CreateFilePathLabels()
        {
            _lblFilePathMesen = new Label
            {
                Text = "\n- Emulator File Path:",
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true
            };

            _lblFilePathMesenDoc = new Label
            {
                Text = "\n- Emulator Documents Path:",
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true
            };

            _lblFilePathRom = new Label
            {
                Text = "\n- ROM File Path:",
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true
            };
            _lblFilePathManual = new Label
            {
                Text = "\n- Manual File Path:",
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true
            };
        }

        private void CreateFilePathTextBoxes()
        {
            _txtEmuFilePath = new TextBox
            {
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                Size = new System.Drawing.Size(TEXTBOX_WIDTH, TEXTBOX_HEIGHT),
                Text = _currentUser.AccountEmuFolderPath ?? string.Empty,
                Margin = new Padding(20, 20, 0, 0)
            };

            _txtEmuDocumentsPath = new TextBox
            {
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                Size = new System.Drawing.Size(TEXTBOX_WIDTH, TEXTBOX_HEIGHT),
                Text = _currentUser.AccountSystemManualPath ?? string.Empty,
                Margin = new Padding(20, 20, 0, 0)
            };

            _txtRomFilePath = new TextBox
            {
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                Size = new System.Drawing.Size(TEXTBOX_WIDTH, TEXTBOX_HEIGHT),
                Text = _currentUser.AccountSystemRomPath ?? string.Empty,
                Margin = new Padding(20, 20, 0, 0)
            };

            _txtManualFilePath = new TextBox
            {
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                Size = new System.Drawing.Size(TEXTBOX_WIDTH, TEXTBOX_HEIGHT),
                Text = _currentUser.AccountSystemManualPath ?? string.Empty,
                Margin = new Padding(20, 20, 0, 0)
            };
        }

        private void CreateChangePathButton()
        {
            _btnChangePath = new Button
            {
                Font = new Font(FONT, FONT_SIZE_LABEL, FontStyle.Regular),
                Size = new System.Drawing.Size(BUTTON_WIDTH, BUTTON_HEIGHT),
                Text = "Change Path",
                Margin = new Padding(20, 20, 0, 0)
            };
            _btnChangePath.Click += BtnChangePath_Click;
        }

        private void AddControlsToLayout()
        {
            _tlpContent.Controls.Add(_lblFilePathHeader, 0, 0);
            _tlpContent.SetColumnSpan(_lblFilePathHeader, 2);
            _tlpContent.Controls.Add(_lblFilePathMesen, 0, 1);
            _tlpContent.Controls.Add(_txtEmuFilePath, 1, 1);
            _tlpContent.Controls.Add(_lblFilePathMesenDoc, 0, 2);
            _tlpContent.Controls.Add(_txtEmuDocumentsPath, 1, 2);
            _tlpContent.Controls.Add(_lblFilePathRom, 0, 3);
            _tlpContent.Controls.Add(_txtRomFilePath, 1, 3);
            _tlpContent.Controls.Add(_lblFilePathManual, 0, 4);
            _tlpContent.Controls.Add(_txtManualFilePath, 1, 4);
            _tlpContent.Controls.Add(_btnChangePath, 1, 5);
        }

        private void BtnChangePath_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidatePaths())
                {
                    _currentUser.AccountEmuFolderPath = _txtEmuFilePath.Text;
                    _currentUser.AccountSystemManualPath = _txtEmuDocumentsPath.Text;
                    _currentUser.AccountSystemRomPath = _txtRomFilePath.Text;
                    _currentUser.AccountSystemManualPath = _txtManualFilePath.Text;

                    _accountService.UpdateAccount(_currentUser);
                    MessageBox.Show(MSG_PATH_UPDATED, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating paths: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidatePaths()
        {
            if (string.IsNullOrWhiteSpace(_txtEmuFilePath.Text) ||
                string.IsNullOrWhiteSpace(_txtEmuDocumentsPath.Text) ||
                string.IsNullOrWhiteSpace(_txtRomFilePath.Text) ||
                string.IsNullOrWhiteSpace(_txtManualFilePath.Text))
            {
                MessageBox.Show(MSG_INVALID_PATH, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}