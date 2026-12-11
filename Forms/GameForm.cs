using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;
using FinalProject.Properties;
using Newtonsoft.Json.Linq;

namespace FinalProject
{
    public partial class GameForm : Form
    {
        private Game _currentGame;
        private bool _isEditMode;

        private TableLayoutPanel _tlpContent;
        private TextBox _txtGameTitle;
        private TextBox _txtGameYear;
        private TextBox _txtGameSystem;
        private TextBox _txtGamePublisher;
        private TextBox _txtGameGenre;
        private TextBox _txtGameDescription;
        private TextBox _txtGameRomFile;
        private TextBox _txtGameEmulator;
        private TextBox _txtGamePlayers;
        private Button _btnSave;
        private Button _btnCancel;
        private Button _btnScrape;
        private Label _lblStatus;
        private PictureBox _picGame;

        public GameForm()
        {
            _isEditMode = false;
            _currentGame = new Game();
            InitializeForm();
        }

        public GameForm(Game game)
        {
            _isEditMode = true;
            _currentGame = game ?? throw new ArgumentNullException(nameof(game));
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = _isEditMode ? "Edit Game" : "Add New Game";
            this.Width = 450;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            InitializeControls();
            PopulateControls();
        }

        private void InitializeControls()
        {
            _tlpContent = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 9,
                Padding = new Padding(10)
            };

            _picGame = new PictureBox
            {
                Size = new Size(139, 190),
                SizeMode = PictureBoxSizeMode.Zoom,
                Margin = new Padding(5),
                BorderStyle = BorderStyle.FixedSingle,
            };

            CreateTextBoxControls();
            CreateButtonControls();
            CreateStatusLabel();
            AddControlsToTable();

            this.Controls.Add(_tlpContent);
        }

        private void CreateTextBoxControls()
        {
            _tlpContent.Controls.Add(CreateLabel("Game Title:"), 0, 0);
            _txtGameTitle = new TextBox { Dock = DockStyle.Fill };
            _tlpContent.Controls.Add(_txtGameTitle, 1, 0);
            _tlpContent.SetColumnSpan(_txtGameTitle, 2);

            _tlpContent.Controls.Add(CreateLabel("Release Year:"), 0, 1);
            _txtGameYear = new TextBox { Dock = DockStyle.Fill };
            _tlpContent.Controls.Add(_txtGameYear, 1, 1);
            _tlpContent.SetColumnSpan(_txtGameYear, 2);

            _tlpContent.Controls.Add(CreateLabel("System:"), 0, 2);
            _txtGameSystem = new TextBox { Dock = DockStyle.Fill };
            _tlpContent.Controls.Add(_txtGameSystem, 1, 2);
            _tlpContent.SetColumnSpan(_txtGameSystem, 2);

            _tlpContent.Controls.Add(CreateLabel("Publisher:"), 0, 3);
            _txtGamePublisher = new TextBox { Dock = DockStyle.Fill };
            _tlpContent.Controls.Add(_txtGamePublisher, 1, 3);
            _tlpContent.SetColumnSpan(_txtGamePublisher, 2);

            _tlpContent.Controls.Add(CreateLabel("Genre:"), 0, 4);
            _txtGameGenre = new TextBox { Dock = DockStyle.Fill };
            _tlpContent.Controls.Add(_txtGameGenre, 1, 4);
            _tlpContent.SetColumnSpan(_txtGameGenre, 2);

            _tlpContent.Controls.Add(CreateLabel("Players:"), 0, 5);
            _txtGamePlayers = new TextBox { Dock = DockStyle.Fill };
            _tlpContent.Controls.Add(_txtGamePlayers, 1, 5);
            _tlpContent.SetColumnSpan(_txtGamePlayers, 2);

            _tlpContent.Controls.Add(CreateLabel("ROM/Manual Name:"), 0, 7);
            _txtGameRomFile = new TextBox { Dock = DockStyle.Fill };
            _tlpContent.Controls.Add(_txtGameRomFile, 1, 7);
            _tlpContent.SetColumnSpan(_txtGameRomFile, 2);

            _tlpContent.Controls.Add(CreateLabel("Description:"), 0, 6);
            _txtGameDescription = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                Height = 60
            };
            _tlpContent.Controls.Add(_txtGameDescription, 1, 6);
            _tlpContent.SetColumnSpan(_txtGameDescription, 2);

            _tlpContent.Controls.Add(CreateLabel("Emulator Exe:"), 0, 8);
            _txtGameEmulator = new TextBox { Dock = DockStyle.Fill };
            _tlpContent.Controls.Add(_txtGameEmulator, 1, 8);
            _tlpContent.SetColumnSpan(_txtGameEmulator, 2);
        }

        private void CreateButtonControls()
        {
            _btnSave = new Button
            {
                Text = "Save",
                Size = new Size(80, 30),
                Margin = new Padding(5)
            };
            _btnSave.Click += BtnSave_Click;

            _btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel,
                Margin = new Padding(5)
            };

            _btnScrape = new Button
            {
                Text = "Select Image",
                Size = new Size(139, 30),
                Margin = new Padding(5)
            };
            _btnScrape.Click += BtnScrape_Click;
        }

        private void CreateStatusLabel()
        {
            _lblStatus = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.Red,
                AutoSize = true,
                Margin = new Padding(5)
            };
        }

        private void AddControlsToTable()
        {
            _tlpContent.Controls.Add(_picGame, 0, 9);
            _tlpContent.Controls.Add(_btnSave, 1, 9);
            _tlpContent.Controls.Add(_btnCancel, 2, 9);
            _tlpContent.Controls.Add(_btnScrape, 3, 9);
            _tlpContent.Controls.Add(_lblStatus, 0, 10);
            _tlpContent.SetColumnSpan(_lblStatus, 3);
        }

        private Label CreateLabel(string text)
        {
            return new Label { Text = text, Dock = DockStyle.Fill, AutoSize = false };
        }

        private void PopulateControls()
        {
            if (!_isEditMode)
                return;

            if (!string.IsNullOrEmpty(_currentGame.GameImage))
            {
                try
                {
                    if (System.IO.File.Exists(_currentGame.GameImage))
                    {
                        _picGame.Image = Image.FromFile(_currentGame.GameImage);
                    }
                    else
                    {
                        // Fallback: try to load from resources (for backward compatibility)
                        Image gameImage = Properties.Resources.ResourceManager.GetObject(_currentGame.GameImage) as Image;
                        if (gameImage != null)
                        {
                            _picGame.Image = gameImage;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _lblStatus.Text = $"Failed to load game image: {ex.Message}";
                    _lblStatus.ForeColor = System.Drawing.Color.Red;
                }
            }

            _txtGameTitle.Text = _currentGame.GameTitle ?? string.Empty;
            _txtGameYear.Text = _currentGame.GameReleaseDate > 0 ? _currentGame.GameReleaseDate.ToString() : string.Empty;
            _txtGameSystem.Text = _currentGame.GameSystem ?? string.Empty;
            _txtGamePublisher.Text = _currentGame.GamePublisher ?? string.Empty;
            _txtGameGenre.Text = _currentGame.GameGenre ?? string.Empty;
            _txtGamePlayers.Text = _currentGame.GamePlayers > 0 ? _currentGame.GamePlayers.ToString() : string.Empty;
            _txtGameDescription.Text = _currentGame.GameDescription ?? string.Empty;
            _txtGameRomFile.Text = _currentGame.GameRom ?? string.Empty;
            _txtGameEmulator.Text = _currentGame.GameEmulator ?? string.Empty;
        }

        private void UpdateGameFromForm()
        {
            _currentGame.GameTitle = _txtGameTitle.Text;
            _currentGame.GameReleaseDate = int.TryParse(_txtGameYear.Text, out int year) ? year : 0;
            _currentGame.GameSystem = _txtGameSystem.Text;
            _currentGame.GamePublisher = _txtGamePublisher.Text;
            _currentGame.GamePlayers = int.TryParse(_txtGamePlayers.Text, out int players) ? players : 0;
            _currentGame.GameGenre = _txtGameGenre.Text;
            _currentGame.GameDescription = _txtGameDescription.Text;
            _currentGame.GameRom = _txtGameRomFile.Text;
            _currentGame.GameEmulator = _txtGameEmulator.Text;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            UpdateGameFromForm();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnScrape_Click(object sender, EventArgs e)
        {
            FileDialog fileDialog = new OpenFileDialog
            {
                Title = "Select Game Image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Image selectedImage = Image.FromFile(fileDialog.FileName);
                    _picGame.Image = selectedImage;
                    
                    // Save to GameResources folder
                    string resourcesPath = System.IO.Path.Combine(
                        Application.StartupPath,
                        "GameResources"
                    );
                    System.IO.Directory.CreateDirectory(resourcesPath);

                    string safeFileName = System.IO.Path.GetInvalidFileNameChars()
                        .Aggregate(_txtGameTitle.Text, (current, c) => current.Replace(c.ToString(), ""));
                    
                    string imagePath = System.IO.Path.Combine(
                        resourcesPath,
                        $"{safeFileName}.jpg"
                    );

                    System.IO.File.Copy(fileDialog.FileName, imagePath, true);
                    _currentGame.GameImage = imagePath;
                    
                    _lblStatus.Text = "Image selected successfully!";
                    _lblStatus.ForeColor = Color.Green;
                }
                catch (Exception ex)
                {
                    _lblStatus.Text = $"Error loading image: {ex.Message}";
                    _lblStatus.ForeColor = Color.Red;
                    MessageBox.Show($"Error: {ex.Message}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public Game GetGame()
        {
            return _currentGame;
        }
    }
}