namespace FinalProject
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tsrMenu = new System.Windows.Forms.ToolStrip();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnHome = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnStore = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnAccount = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSettings = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnLogout = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.gameContextBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tsrMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gameContextBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // tsrMenu
            // 
            this.tsrMenu.AutoSize = false;
            this.tsrMenu.BackColor = System.Drawing.Color.Teal;
            this.tsrMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.tsrMenu.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsrMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.tsrMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator2,
            this.tsbtnHome,
            this.toolStripSeparator3,
            this.tsbtnSearch,
            this.toolStripSeparator4,
            this.tsbtnStore,
            this.toolStripSeparator1,
            this.tsbtnAccount,
            this.toolStripSeparator5,
            this.tsbtnSettings,
            this.toolStripSeparator7,
            this.tsbtnLogout,
            this.toolStripSeparator6});
            this.tsrMenu.Location = new System.Drawing.Point(0, 0);
            this.tsrMenu.Name = "tsrMenu";
            this.tsrMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.tsrMenu.Size = new System.Drawing.Size(112, 466);
            this.tsrMenu.TabIndex = 0;
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.AutoSize = false;
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(109, 20);
            // 
            // tsbtnHome
            // 
            this.tsbtnHome.Font = new System.Drawing.Font("Liberation Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnHome.Image = global::FinalProject.Properties.Resources.home;
            this.tsbtnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsbtnHome.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnHome.ImageTransparentColor = System.Drawing.Color.SlateBlue;
            this.tsbtnHome.Name = "tsbtnHome";
            this.tsbtnHome.Size = new System.Drawing.Size(109, 38);
            this.tsbtnHome.Text = "Home";
            this.tsbtnHome.Click += new System.EventHandler(this.tsbtnHome_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.AutoSize = false;
            this.toolStripSeparator3.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(120, 20);
            // 
            // tsbtnSearch
            // 
            this.tsbtnSearch.Font = new System.Drawing.Font("Liberation Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnSearch.Image = global::FinalProject.Properties.Resources.search;
            this.tsbtnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsbtnSearch.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnSearch.ImageTransparentColor = System.Drawing.Color.SlateBlue;
            this.tsbtnSearch.Name = "tsbtnSearch";
            this.tsbtnSearch.Size = new System.Drawing.Size(109, 38);
            this.tsbtnSearch.Text = "Search";
            this.tsbtnSearch.Click += new System.EventHandler(this.tsbtnSearch_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.AutoSize = false;
            this.toolStripSeparator4.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(120, 20);
            // 
            // tsbtnStore
            // 
            this.tsbtnStore.Font = new System.Drawing.Font("Liberation Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnStore.Image = global::FinalProject.Properties.Resources.store;
            this.tsbtnStore.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsbtnStore.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnStore.ImageTransparentColor = System.Drawing.Color.SlateBlue;
            this.tsbtnStore.Name = "tsbtnStore";
            this.tsbtnStore.Size = new System.Drawing.Size(109, 38);
            this.tsbtnStore.Text = "Store";
            this.tsbtnStore.Click += new System.EventHandler(this.tsbtnStore_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.AutoSize = false;
            this.toolStripSeparator1.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(120, 20);
            // 
            // tsbtnAccount
            // 
            this.tsbtnAccount.Font = new System.Drawing.Font("Liberation Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnAccount.Image = global::FinalProject.Properties.Resources.account;
            this.tsbtnAccount.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsbtnAccount.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnAccount.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAccount.Name = "tsbtnAccount";
            this.tsbtnAccount.Size = new System.Drawing.Size(109, 38);
            this.tsbtnAccount.Text = "Account";
            this.tsbtnAccount.Click += new System.EventHandler(this.tsbtnAccount_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.AutoSize = false;
            this.toolStripSeparator5.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(120, 20);
            // 
            // tsbtnSettings
            // 
            this.tsbtnSettings.Font = new System.Drawing.Font("Liberation Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnSettings.Image = global::FinalProject.Properties.Resources.settings;
            this.tsbtnSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsbtnSettings.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSettings.Name = "tsbtnSettings";
            this.tsbtnSettings.Size = new System.Drawing.Size(109, 38);
            this.tsbtnSettings.Text = "Settings";
            this.tsbtnSettings.Click += new System.EventHandler(this.tsbtnSettings_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.AutoSize = false;
            this.toolStripSeparator7.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(120, 20);
            // 
            // tsbtnLogout
            // 
            this.tsbtnLogout.Font = new System.Drawing.Font("Liberation Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsbtnLogout.Image = global::FinalProject.Properties.Resources.logout;
            this.tsbtnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsbtnLogout.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnLogout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnLogout.Name = "tsbtnLogout";
            this.tsbtnLogout.Size = new System.Drawing.Size(100, 38);
            this.tsbtnLogout.Text = "Exit";
            this.tsbtnLogout.Click += new System.EventHandler(this.tsbtnLogout_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.AutoSize = false;
            this.toolStripSeparator6.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(120, 15);
            // 
            // gameContextBindingSource
            // 
            this.gameContextBindingSource.DataSource = typeof(FinalProject.GameContext);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(974, 466);
            this.Controls.Add(this.tsrMenu);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "MainForm";
            this.Text = "Home | Redd\'s Palace";
            this.Load += new System.EventHandler(this.GameDatabase_Load);
            this.tsrMenu.ResumeLayout(false);
            this.tsrMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gameContextBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsrMenu;
        private System.Windows.Forms.ToolStripButton tsbtnHome;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton tsbtnStore;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tsbtnSettings;
        private System.Windows.Forms.ToolStripButton tsbtnAccount;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.BindingSource gameContextBindingSource;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton tsbtnLogout;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
    }
}