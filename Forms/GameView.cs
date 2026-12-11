using FinalProject.Properties;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class GameView : Form
    {
        private readonly Game _currentGame;
        private readonly Account _currentAccount;

        private const string ROM_EXTENSION = ".zip";
        private const string MSG_LAUNCH_ERROR = "Error launching game. Please check your emulator and ROM paths.";
        private const string MSG_MANUAL_ERROR = "Error viewing manual.";

        public GameView(Game selectedGame, Account selectedAccount)
        {
            _currentGame = selectedGame;
            _currentAccount = selectedAccount;
            InitializeComponent();
            PopulateGameDetails();
        }

        private void PopulateGameDetails()
        {
            lblTitle.Text = _currentGame.GameTitle;
            lblYear.Text = "Release Year: " + _currentGame.GameReleaseDate.ToString();
            lblDescription.Text = _currentGame.GameDescription;
            lblPublisher.Text = "Publisher: " + _currentGame.GamePublisher;
            lblSystem.Text = "System: " + _currentGame.GameSystem;
            lblGenre.Text = "Genre: " + _currentGame.GameGenre;
            lblPlayers.Text = "Players: " + _currentGame.GamePlayers;

            txtRomFile.Text = _currentGame.GameRom;
            txtRomFile.Enabled = false;
            txtRomPath.Text = _currentAccount.AccountSystemRomPath + "\\" + _currentGame.GameRom + ROM_EXTENSION;
            txtRomPath.Enabled = false;
            txtEmuPath.Text = _currentAccount.AccountEmuFolderPath + "\\" + _currentGame.GameEmulator;
            txtEmuPath.Enabled = false;

            picGame.Image = LoadGameImage(_currentGame.GameImage);
        }

        private Image LoadGameImage(string imagePath)
        {
            try
            {
                if (string.IsNullOrEmpty(imagePath))
                    return null;

                if (imagePath.Contains("\\") || imagePath.Contains("/") || System.IO.File.Exists(imagePath))
                {
                    if (System.IO.File.Exists(imagePath))
                    {
                        return Image.FromFile(imagePath);
                    }
                }

                return Resources.ResourceManager.GetObject(imagePath) as Image;
            }
            catch
            {
                return null;
            }
        }

        private void btnLaunchGame_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_currentAccount.AccountEmuFolderPath) ||
                    string.IsNullOrEmpty(_currentAccount.AccountSystemRomPath))
                {
                    throw new InvalidOperationException("Emulator or ROM paths not configured. Please update settings.");
                }

                ProcessStartInfo launchGame = new ProcessStartInfo
                {
                    FileName = _currentAccount.AccountEmuFolderPath + "\\" + _currentGame.GameEmulator,
                    Arguments = $"\"{_currentAccount.AccountSystemRomPath}\\{_currentGame.GameRom}{ROM_EXTENSION}\"",
                    UseShellExecute = true
                };

                Process.Start(launchGame);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{MSG_LAUNCH_ERROR}\n\nDetails: {ex.Message}", "Launch Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnViewManual_Click(object sender, EventArgs e)
        {
            try
            {
                using (ManualView manualView = new ManualView(_currentGame, _currentAccount))
                {
                    manualView.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{MSG_MANUAL_ERROR}\n\nDetails: {ex.Message}", "Manual Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}