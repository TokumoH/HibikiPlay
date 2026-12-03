using HibikiApp.Cadastros;
using HibikiApp.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HibikiApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                e.Cancel = true;
            }
        }

        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var cad = ConfigureDI.ServiceProvider.GetService<TFormulario>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
            else
            {
                MessageBox.Show($"Não foi possível abrir o {typeof(TFormulario).Name}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void generoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroGenero>();
        }

        private void artistaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroArtista>();
        }

        private void albumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroAlbum>();
        }

        private void musicaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroMusica>();
        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroUsuario>();
        }

        private void playlistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroPlaylist>();
        }

        private void abrirPlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<FormPlayer>();
        }
    }
}
