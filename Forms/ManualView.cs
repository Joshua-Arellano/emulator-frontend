using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;

namespace FinalProject
{
    public partial class ManualView : Form
    {
        private Game currentGame;
        private WebView2 wbvManual;
        private Account currentAccount;
        public ManualView(Game selectedGame, Account selectedAccount)
        {
            currentGame = selectedGame;
            currentAccount = selectedAccount;
            InitializeComponent();
        }
        private void InitializeComponent()
        {
            this.wbvManual = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.SuspendLayout();

            this.wbvManual.AllowExternalDrop = true;
            this.wbvManual.CreationProperties = null;
            this.wbvManual.DefaultBackgroundColor = System.Drawing.Color.White;
            this.wbvManual.Dock = DockStyle.Fill;
            this.wbvManual.Name = "wbvManual";
            this.wbvManual.TabIndex = 0;
            this.wbvManual.ZoomFactor = 1D;
            this.wbvManual.Source = new Uri(currentAccount.AccountSystemManualPath + "\\" + currentGame.GameRom + ".pdf");

            this.AccessibleName = "ManualForm";
            this.ClientSize = new System.Drawing.Size(625, 445);
            this.Controls.Add(this.wbvManual);
            this.Name = "ManualView";
            this.ResumeLayout(false);

        }
    }
}
