namespace FinalProject
{
    partial class GameView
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtRomFile = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtEmuPath = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRomPath = new System.Windows.Forms.TextBox();
            this.lblRomPath = new System.Windows.Forms.Label();
            this.btnViewManual = new System.Windows.Forms.Button();
            this.btnLaunchGame = new System.Windows.Forms.Button();
            this.lblYear = new System.Windows.Forms.Label();
            this.lblGenre = new System.Windows.Forms.Label();
            this.lblSystem = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblPublisher = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.picGame = new System.Windows.Forms.PictureBox();
            this.lblPlayers = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGame)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblPublisher);
            this.panel1.Controls.Add(this.txtRomFile);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtEmuPath);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtRomPath);
            this.panel1.Controls.Add(this.lblRomPath);
            this.panel1.Controls.Add(this.btnViewManual);
            this.panel1.Controls.Add(this.btnLaunchGame);
            this.panel1.Controls.Add(this.lblYear);
            this.panel1.Controls.Add(this.lblPlayers);
            this.panel1.Controls.Add(this.lblGenre);
            this.panel1.Controls.Add(this.lblSystem);
            this.panel1.Controls.Add(this.lblDescription);
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.picGame);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(511, 417);
            this.panel1.TabIndex = 0;
            // 
            // txtRomFile
            // 
            this.txtRomFile.Location = new System.Drawing.Point(303, 258);
            this.txtRomFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRomFile.Name = "txtRomFile";
            this.txtRomFile.Size = new System.Drawing.Size(199, 22);
            this.txtRomFile.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(211, 263);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Rom Name:";
            // 
            // txtEmuPath
            // 
            this.txtEmuPath.Location = new System.Drawing.Point(100, 364);
            this.txtEmuPath.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEmuPath.Name = "txtEmuPath";
            this.txtEmuPath.Size = new System.Drawing.Size(399, 22);
            this.txtEmuPath.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 368);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Emu Path:";
            // 
            // txtRomPath
            // 
            this.txtRomPath.Location = new System.Drawing.Point(100, 332);
            this.txtRomPath.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRomPath.Name = "txtRomPath";
            this.txtRomPath.Size = new System.Drawing.Size(399, 22);
            this.txtRomPath.TabIndex = 11;
            // 
            // lblRomPath
            // 
            this.lblRomPath.AutoSize = true;
            this.lblRomPath.Location = new System.Drawing.Point(16, 336);
            this.lblRomPath.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRomPath.Name = "lblRomPath";
            this.lblRomPath.Size = new System.Drawing.Size(69, 16);
            this.lblRomPath.TabIndex = 10;
            this.lblRomPath.Text = "Rom Path:";
            // 
            // btnViewManual
            // 
            this.btnViewManual.Location = new System.Drawing.Point(16, 256);
            this.btnViewManual.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnViewManual.Name = "btnViewManual";
            this.btnViewManual.Size = new System.Drawing.Size(185, 28);
            this.btnViewManual.TabIndex = 9;
            this.btnViewManual.Text = "View Manual";
            this.btnViewManual.UseVisualStyleBackColor = true;
            this.btnViewManual.Click += new System.EventHandler(this.btnViewManual_Click);
            // 
            // btnLaunchGame
            // 
            this.btnLaunchGame.Location = new System.Drawing.Point(16, 292);
            this.btnLaunchGame.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLaunchGame.Name = "btnLaunchGame";
            this.btnLaunchGame.Size = new System.Drawing.Size(185, 28);
            this.btnLaunchGame.TabIndex = 8;
            this.btnLaunchGame.Text = "Launch Game";
            this.btnLaunchGame.UseVisualStyleBackColor = true;
            this.btnLaunchGame.Click += new System.EventHandler(this.btnLaunchGame_Click);
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(211, 47);
            this.lblYear.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(36, 16);
            this.lblYear.TabIndex = 7;
            this.lblYear.Text = "Year";
            // 
            // lblGenre
            // 
            this.lblGenre.AutoSize = true;
            this.lblGenre.Location = new System.Drawing.Point(209, 203);
            this.lblGenre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGenre.Name = "lblGenre";
            this.lblGenre.Size = new System.Drawing.Size(47, 16);
            this.lblGenre.TabIndex = 5;
            this.lblGenre.Text = "Genre:";
            // 
            // lblSystem
            // 
            this.lblSystem.AutoSize = true;
            this.lblSystem.Location = new System.Drawing.Point(209, 174);
            this.lblSystem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(55, 16);
            this.lblSystem.TabIndex = 4;
            this.lblSystem.Text = "System:";
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(211, 74);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(285, 72);
            this.lblDescription.TabIndex = 3;
            this.lblDescription.Text = "Description";
            // 
            // lblPublisher
            // 
            this.lblPublisher.AutoSize = true;
            this.lblPublisher.Location = new System.Drawing.Point(209, 146);
            this.lblPublisher.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPublisher.Name = "lblPublisher";
            this.lblPublisher.Size = new System.Drawing.Size(66, 16);
            this.lblPublisher.TabIndex = 2;
            this.lblPublisher.Text = "Publisher:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(209, 15);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(49, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Title";
            // 
            // picGame
            // 
            this.picGame.Location = new System.Drawing.Point(16, 15);
            this.picGame.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picGame.Name = "picGame";
            this.picGame.Size = new System.Drawing.Size(185, 234);
            this.picGame.TabIndex = 0;
            this.picGame.TabStop = false;
            // 
            // lblPlayers
            // 
            this.lblPlayers.AutoSize = true;
            this.lblPlayers.Location = new System.Drawing.Point(209, 233);
            this.lblPlayers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPlayers.Name = "lblPlayers";
            this.lblPlayers.Size = new System.Drawing.Size(56, 16);
            this.lblPlayers.TabIndex = 6;
            this.lblPlayers.Text = "Players:";
            // 
            // GameView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 417);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "GameView";
            this.Text = "GameView";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGame)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox picGame;
        private System.Windows.Forms.Label lblPublisher;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblSystem;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.Button btnViewManual;
        private System.Windows.Forms.Button btnLaunchGame;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblRomPath;
        private System.Windows.Forms.TextBox txtEmuPath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRomPath;
        private System.Windows.Forms.TextBox txtRomFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPlayers;
    }
}