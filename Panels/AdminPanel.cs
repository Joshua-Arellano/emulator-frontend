using FinalProject.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class AdminPanel : UserControl
    {
        private readonly IGameService _gameService;
        private readonly TableLayoutPanel _tlpContent;
        private readonly TextBox _txtSearch;
        private readonly Button _btnSearch;
        private readonly Button _btnAdd;
        private readonly Button _btnEdit;
        private readonly Button _btnDelete;
        private readonly Button _btnRefresh;
        private readonly DataGridView _dgvSearchResults;
        private List<Game> _gameList;

        public AdminPanel(IGameService gameService)
        {
            _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
            _gameList = new List<Game>();
            _tlpContent = new TableLayoutPanel();
            _txtSearch = new TextBox();
            _btnSearch = new Button();
            _btnAdd = new Button();
            _btnEdit = new Button();
            _btnDelete = new Button();
            _btnRefresh = new Button();
            _dgvSearchResults = new DataGridView();

            InitializeControls();
        }

        private void InitializeControls()
        {
            ConfigureTableLayout();
            ConfigureSearchBox();
            ConfigureButtons();
            ConfigureDataGrid();
            RefreshData();
            AddControlsToLayout();
        }

        private void ConfigureTableLayout()
        {
            _tlpContent.Dock = DockStyle.Fill;
            _tlpContent.Name = "tlpContent";
            _tlpContent.ColumnCount = 6;
            _tlpContent.RowCount = 2;
            _tlpContent.AutoScroll = true;
            _tlpContent.Padding = new Padding(115, 10, 10, 10);
            this.Controls.Add(_tlpContent);
        }

        private void ConfigureSearchBox()
        {
            _txtSearch.Width = 150;
            _txtSearch.Margin = new Padding(5);
        }

        private void ConfigureButtons()
        {
            ConfigureButton(_btnSearch, "Search", BtnSearch_Click);
            ConfigureButton(_btnAdd, "Add Game", BtnAdd_Click);
            ConfigureButton(_btnEdit, "Edit", BtnEdit_Click);
            ConfigureButton(_btnDelete, "Delete", BtnDelete_Click);
            ConfigureButton(_btnRefresh, "Refresh", BtnRefresh_Click);
        }

        private void ConfigureButton(Button button, string text, EventHandler clickHandler)
        {
            button.Text = text;
            button.Width = 80;
            button.ForeColor = Color.White;
            button.Margin = new Padding(5);
            button.Click += clickHandler;
        }

        private void ConfigureDataGrid()
        {
            _dgvSearchResults.Dock = DockStyle.Fill;
            _dgvSearchResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvSearchResults.ReadOnly = true;
            _dgvSearchResults.AllowUserToAddRows = false;
            _dgvSearchResults.AllowUserToDeleteRows = false;
            _dgvSearchResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void AddControlsToLayout()
        {
            _tlpContent.Controls.Add(_txtSearch, 0, 0);
            _tlpContent.Controls.Add(_btnSearch, 1, 0);
            _tlpContent.Controls.Add(_btnAdd, 2, 0);
            _tlpContent.Controls.Add(_btnEdit, 3, 0);
            _tlpContent.Controls.Add(_btnDelete, 4, 0);
            _tlpContent.Controls.Add(_btnRefresh, 5, 0);
            _tlpContent.Controls.Add(_dgvSearchResults, 0, 1);
            _tlpContent.SetColumnSpan(_dgvSearchResults, 6);
        }

        private void RefreshData()
        {
            try
            {
                _gameList = _gameService.GetAllGames();
                _dgvSearchResults.DataSource = _gameList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error");
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = _txtSearch.Text;

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    RefreshData();
                    return;
                }

                _gameList = _gameService.SearchGamesByTitle(searchTerm);
                _dgvSearchResults.DataSource = new BindingSource(_gameList, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Error");
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (GameForm gameForm = new GameForm())
            {
                if (gameForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _gameService.AddGame(gameForm.GetGame());
                        MessageBox.Show("Game added successfully!", "Success");
                        RefreshData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error adding game: {ex.Message}", "Error");
                    }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (_dgvSearchResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a game to edit.", "Warning");
                return;
            }

            Game selectedGame = (Game)_dgvSearchResults.SelectedRows[0].DataBoundItem;

            using (GameForm gameForm = new GameForm(selectedGame))
            {
                if (gameForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _gameService.UpdateGame(gameForm.GetGame());
                        MessageBox.Show("Game updated successfully!", "Success");
                        RefreshData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error updating game: {ex.Message}", "Error");
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_dgvSearchResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a game to delete.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this game?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Game selectedGame = (Game)_dgvSearchResults.SelectedRows[0].DataBoundItem;
                    _gameService.DeleteGame(selectedGame.GameID);
                    MessageBox.Show("Game deleted successfully!", "Success");
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting game: {ex.Message}", "Error");
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
            _txtSearch.Clear();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _tlpContent?.Dispose();
                _dgvSearchResults?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}