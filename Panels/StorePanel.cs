using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace FinalProject
{
    public partial class StorePanel : UserControl
    {
        private Panel _pnlContent;
        private WebView2 _wbvGames;

        private const string STORE_URL = "https://minerva-archive.org/browse/No-Intro/Nintendo%20-%20Nintendo%20Entertainment%20System%20(Headered)/";
        private const double ZOOM_FACTOR = 0.75;

        public StorePanel()
        {
            InitializeControls();
        }
        private void InitializeControls()
        {
            _pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                Name = "pnlContent",
                AutoScroll = true,
                Padding = new Padding(115, 0, 0, 0)
            };
            this.Controls.Add(_pnlContent);

            _wbvGames = new WebView2
            {
                Dock = DockStyle.Fill,
                Source = new Uri(STORE_URL),
                ZoomFactor = ZOOM_FACTOR
            };
            _pnlContent.Controls.Add(_wbvGames);
        }
    }
}