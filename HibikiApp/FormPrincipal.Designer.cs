namespace HibikiApp
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            generoToolStripMenuItem = new ToolStripMenuItem();
            artistaToolStripMenuItem = new ToolStripMenuItem();
            albumToolStripMenuItem = new ToolStripMenuItem();
            musicaToolStripMenuItem = new ToolStripMenuItem();
            usuarioToolStripMenuItem = new ToolStripMenuItem();
            playlistToolStripMenuItem = new ToolStripMenuItem();
            playerToolStripMenuItem = new ToolStripMenuItem();
            abrirPlayerToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, playerToolStripMenuItem });
            menuStrip1.Location = new Point(3, 78);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1194, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { generoToolStripMenuItem, artistaToolStripMenuItem, albumToolStripMenuItem, musicaToolStripMenuItem, usuarioToolStripMenuItem, playlistToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(88, 24);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // generoToolStripMenuItem
            // 
            generoToolStripMenuItem.Name = "generoToolStripMenuItem";
            generoToolStripMenuItem.Size = new Size(142, 26);
            generoToolStripMenuItem.Text = "Gênero";
            generoToolStripMenuItem.Click += generoToolStripMenuItem_Click;
            // 
            // artistaToolStripMenuItem
            // 
            artistaToolStripMenuItem.Name = "artistaToolStripMenuItem";
            artistaToolStripMenuItem.Size = new Size(142, 26);
            artistaToolStripMenuItem.Text = "Artista";
            artistaToolStripMenuItem.Click += artistaToolStripMenuItem_Click;
            // 
            // albumToolStripMenuItem
            // 
            albumToolStripMenuItem.Name = "albumToolStripMenuItem";
            albumToolStripMenuItem.Size = new Size(142, 26);
            albumToolStripMenuItem.Text = "Álbum";
            albumToolStripMenuItem.Click += albumToolStripMenuItem_Click;
            // 
            // musicaToolStripMenuItem
            // 
            musicaToolStripMenuItem.Name = "musicaToolStripMenuItem";
            musicaToolStripMenuItem.Size = new Size(142, 26);
            musicaToolStripMenuItem.Text = "Música";
            musicaToolStripMenuItem.Click += musicaToolStripMenuItem_Click;
            // 
            // usuarioToolStripMenuItem
            // 
            usuarioToolStripMenuItem.Name = "usuarioToolStripMenuItem";
            usuarioToolStripMenuItem.Size = new Size(142, 26);
            usuarioToolStripMenuItem.Text = "Usuário";
            usuarioToolStripMenuItem.Click += usuarioToolStripMenuItem_Click;
            // 
            // playlistToolStripMenuItem
            // 
            playlistToolStripMenuItem.Name = "playlistToolStripMenuItem";
            playlistToolStripMenuItem.Size = new Size(142, 26);
            playlistToolStripMenuItem.Text = "Playlist";
            playlistToolStripMenuItem.Click += playlistToolStripMenuItem_Click;
            // 
            // playerToolStripMenuItem
            // 
            playerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { abrirPlayerToolStripMenuItem });
            playerToolStripMenuItem.Name = "playerToolStripMenuItem";
            playerToolStripMenuItem.Size = new Size(63, 24);
            playerToolStripMenuItem.Text = "Player";
            // 
            // abrirPlayerToolStripMenuItem
            // 
            abrirPlayerToolStripMenuItem.Name = "abrirPlayerToolStripMenuItem";
            abrirPlayerToolStripMenuItem.Size = new Size(170, 26);
            abrirPlayerToolStripMenuItem.Text = "Abrir player";
            abrirPlayerToolStripMenuItem.Click += abrirPlayerToolStripMenuItem_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = Properties.Resources.splash_mark;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1200, 750);
            Controls.Add(menuStrip1);
            DrawerUsePreProcessIcons = false;
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hibiki";
            FormClosing += FormPrincipal_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem playerToolStripMenuItem;
        private ToolStripMenuItem generoToolStripMenuItem;
        private ToolStripMenuItem artistaToolStripMenuItem;
        private ToolStripMenuItem albumToolStripMenuItem;
        private ToolStripMenuItem musicaToolStripMenuItem;
        private ToolStripMenuItem usuarioToolStripMenuItem;
        private ToolStripMenuItem playlistToolStripMenuItem;
        private ToolStripMenuItem abrirPlayerToolStripMenuItem;
    }
}
