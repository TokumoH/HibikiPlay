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
            playerToolStripMenuItem = new ToolStripMenuItem();
            generoToolStripMenuItem = new ToolStripMenuItem();
            artistaToolStripMenuItem = new ToolStripMenuItem();
            albumToolStripMenuItem = new ToolStripMenuItem();
            musicaToolStripMenuItem = new ToolStripMenuItem();
            usuarioToolStripMenuItem = new ToolStripMenuItem();
            playlistToolStripMenuItem = new ToolStripMenuItem();
            abrirPlayerToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, playerToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1194, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { generoToolStripMenuItem, artistaToolStripMenuItem, albumToolStripMenuItem, musicaToolStripMenuItem, usuarioToolStripMenuItem, playlistToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(88, 24);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            playerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { abrirPlayerToolStripMenuItem });
            playerToolStripMenuItem.Name = "playerToolStripMenuItem";
            playerToolStripMenuItem.Size = new Size(64, 24);
            playerToolStripMenuItem.Text = "Player";
            generoToolStripMenuItem.Name = "generoToolStripMenuItem";
            generoToolStripMenuItem.Size = new Size(180, 26);
            generoToolStripMenuItem.Text = "Gênero";
            generoToolStripMenuItem.Click += generoToolStripMenuItem_Click;
            artistaToolStripMenuItem.Name = "artistaToolStripMenuItem";
            artistaToolStripMenuItem.Size = new Size(180, 26);
            artistaToolStripMenuItem.Text = "Artista";
            artistaToolStripMenuItem.Click += artistaToolStripMenuItem_Click;
            albumToolStripMenuItem.Name = "albumToolStripMenuItem";
            albumToolStripMenuItem.Size = new Size(180, 26);
            albumToolStripMenuItem.Text = "Álbum";
            albumToolStripMenuItem.Click += albumToolStripMenuItem_Click;
            musicaToolStripMenuItem.Name = "musicaToolStripMenuItem";
            musicaToolStripMenuItem.Size = new Size(180, 26);
            musicaToolStripMenuItem.Text = "Música";
            musicaToolStripMenuItem.Click += musicaToolStripMenuItem_Click;
            usuarioToolStripMenuItem.Name = "usuarioToolStripMenuItem";
            usuarioToolStripMenuItem.Size = new Size(180, 26);
            usuarioToolStripMenuItem.Text = "Usuário";
            usuarioToolStripMenuItem.Click += usuarioToolStripMenuItem_Click;
            playlistToolStripMenuItem.Name = "playlistToolStripMenuItem";
            playlistToolStripMenuItem.Size = new Size(180, 26);
            playlistToolStripMenuItem.Text = "Playlist";
            playlistToolStripMenuItem.Click += playlistToolStripMenuItem_Click;
            abrirPlayerToolStripMenuItem.Name = "abrirPlayerToolStripMenuItem";
            abrirPlayerToolStripMenuItem.Size = new Size(180, 26);
            abrirPlayerToolStripMenuItem.Text = "Abrir player";
            abrirPlayerToolStripMenuItem.Click += abrirPlayerToolStripMenuItem_Click;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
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
