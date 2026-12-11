using System;
using System.Windows.Forms;
using FinalProject.Services;

namespace FinalProject
{
    public partial class MainForm : Form
    {
        private Account _currentAccount;
        private UserControl _currentView;
        private readonly IGameService _gameService;
        private readonly IAccountService _accountService;
        public MainForm(Account account)
        {
            InitializeComponent();
            _currentAccount = account;
            _gameService = new GameService();
            _accountService = new AccountService();
        }

        private void GameDatabase_Load(object sender, EventArgs e)
        {
            //Show login on startup
            if (_currentAccount == null)
            {
                using (LoginForm loginForm = new LoginForm(this))
                {
                    loginForm.ShowDialog();
                }

                if (_currentAccount == null)
                {
                    this.Close();
                    return;
                }
            }

            SwitchView(new HomePanel(_currentAccount, _gameService));
        }
        public void SetAccount(Account account)
        {
            _currentAccount = account;
        }

        // Method to switch menu of form
        private void SwitchView(UserControl newView)
        {
            if (_currentView != null)
            {
                this.Controls.Remove(_currentView);
                _currentView.Dispose();
            }

            if (newView != null)
            {
                _currentView = newView;
                _currentView.Dock = DockStyle.Fill;
                this.Controls.Add(_currentView);
            }
        }

        // If admin then search view can CRUD
        private void NavigateToSearchView(bool isAdmin)
        {
            if (isAdmin)
            {
                SwitchView(new AdminPanel(_gameService));
            }
            else
            {
                SwitchView(new SearchPanel(_gameService));
            }
        }

        // Event handlers for toolstrip buttons
        private void tsbtnHome_Click(object sender, EventArgs e)
        {
            SwitchView(new HomePanel(_currentAccount, _gameService));
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            NavigateToSearchView(_currentAccount.AccountIsAdmin);
        }

        private void tsbtnStore_Click(object sender, EventArgs e)
        {
            SwitchView(new StorePanel());
        }

        private void tsbtnAccount_Click(object sender, EventArgs e)
        {
            SwitchView(new AccountPanel(_currentAccount));
        }
        private void tsbtnSettings_Click(object sender, EventArgs e)
        {
            SwitchView(new SettingsPanel(_currentAccount, _accountService));
        }

        private void tsbtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
