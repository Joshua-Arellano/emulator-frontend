using FinalProject.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class SearchPanel : UserControl
    {
        private readonly IGameService _gameService;
        private readonly TableLayoutPanel _tlpContent;
        private readonly TextBox _txtSearch;
        private readonly Button _btnSearch;
        private readonly DataGridView _dgvSearchResults;
        private List<Game> _gameList;

        private const int BUTTON_WIDTH = 80;
        private const int TEXTBOX_WIDTH = 200;
        private const int TABLE_COLUMNS = 2;
        private const int TABLE_ROWS = 2;

        public SearchPanel(IGameService gameService)
        {
            _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
            _gameList = new List<Game>();
            _tlpContent = new TableLayoutPanel();
            _txtSearch = new TextBox();
            _btnSearch = new Button();
            _dgvSearchResults = new DataGridView();

            InitializeControls();
        }

        private void InitializeControls()
        {
            ConfigureTableLayout();
            ConfigureSearchBox();
            ConfigureSearchButton();
            ConfigureDataGrid();
            LoadAllGames();
            AddControlsToLayout();
        }

        private void ConfigureTableLayout()
        {
            _tlpContent.Dock = DockStyle.Fill;
            _tlpContent.Name = "tlpContent";
            _tlpContent.ColumnCount = TABLE_COLUMNS;
            _tlpContent.RowCount = TABLE_ROWS;
            _tlpContent.AutoScroll = true;
            _tlpContent.Padding = new Padding(115, 0, 0, 0);
            this.Controls.Add(_tlpContent);
        }

        private void ConfigureSearchBox()
        {
            _txtSearch.Width = TEXTBOX_WIDTH;
            _txtSearch.Margin = new Padding(5);
        }

        private void ConfigureSearchButton()
        {
            _btnSearch.Text = "Search";
            _btnSearch.Width = BUTTON_WIDTH;
            _btnSearch.ForeColor = Color.White;
            _btnSearch.Margin = new Padding(5);
            _btnSearch.Click += BtnSearch_Click;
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

        private void LoadAllGames()
        {
            try
            {
                _gameList = _gameService.GetAllGames();
                _dgvSearchResults.DataSource = _gameList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading games: {ex.Message}", "Error");
            }
        }

        private void AddControlsToLayout()
        {
            _tlpContent.Controls.Add(_txtSearch, 0, 0);
            _tlpContent.Controls.Add(_btnSearch, 1, 0);
            _tlpContent.Controls.Add(_dgvSearchResults, 0, 1);
            _tlpContent.SetColumnSpan(_dgvSearchResults, 2);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = _txtSearch.Text;

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadAllGames();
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
    }
}