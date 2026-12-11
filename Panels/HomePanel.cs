using FinalProject.Properties;
using FinalProject.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class HomePanel : UserControl
    {
        private readonly FlowLayoutPanel _pnlContent;
        private readonly Account _currentUser;
        private readonly IGameService _gameService;
        private List<Game> _gameList;
        private Game _currentGame;

        public HomePanel(Account user, IGameService gameService)
        {
            _currentUser = user;
            _gameService = gameService;
            _gameList = new List<Game>();
            _pnlContent = new FlowLayoutPanel();
            InitializeControls();
        }

        private void InitializeControls()
        {
            LoadGames();
            ConfigurePanel();
            PopulateGameGrid();
        }

        private void LoadGames()
        {
            try
            {
                _gameList = _gameService.GetAllGames();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading games: {ex.Message}", "Error");
            }
        }

        private void ConfigurePanel()
        {
            _pnlContent.Dock = DockStyle.Fill;
            _pnlContent.Name = "pnlContent";
            _pnlContent.AutoScroll = true;
            _pnlContent.AutoSize = false;
            _pnlContent.WrapContents = true;
            _pnlContent.Padding = new Padding(115, 0, 0, 0);
            this.Controls.Add(_pnlContent);
        }

        private void PopulateGameGrid()
        {
            foreach (Game game in _gameList)
            {
                PictureBox pictureBox = CreateGamePictureBox(game);
                _pnlContent.Controls.Add(pictureBox);
            }
        }

        private PictureBox CreateGamePictureBox(Game game)
        {
            PictureBox pictureBox = new PictureBox
            {
                Image = LoadGameImage(game.GameImage),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(139, 190),
                TabStop = false,
                Margin = new Padding(5),
                Tag = game
            };

            pictureBox.Click += PictureBox_Click;
            return pictureBox;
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

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox clickedPictureBox = sender as PictureBox;
            if (clickedPictureBox?.Tag is Game selectedGame)
            {
                _currentGame = selectedGame;

                using (GameView gameView = new GameView(_currentGame, _currentUser))
                {
                    gameView.ShowDialog();
                }
            }
        }
    }
}