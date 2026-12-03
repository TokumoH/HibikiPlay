using HibikiApp.Models;
using HibikiDomain;
using HibikiDomain.Regras;
using HibikiServices.Base;
using HibikiServices.Validators;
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
    public partial class FormPlayer : MaterialForm
    {
        private readonly IBaseService<Musica> _musicaService;
        private readonly IBaseService<Usuario> _usuarioService;
        private readonly IBaseService<Reproducao> _reproducaoService;
        private readonly System.Windows.Media.MediaPlayer _player = new System.Windows.Media.MediaPlayer();
        private List<Musica> _musicas = new List<Musica>();
        private List<UsuarioViewModel> _usuarios = new List<UsuarioViewModel>();
        private Musica? _musicaAtual;
        private bool _pausado = false;

        public FormPlayer(IBaseService<Musica> musicaService, IBaseService<Usuario> usuarioService, IBaseService<Reproducao> reproducaoService)
        {
            _musicaService = musicaService;
            _usuarioService = usuarioService;
            _reproducaoService = reproducaoService;
            InitializeComponent();
            CarregaUsuarios();
            CarregaMusicas();
        }

        private void CarregaUsuarios()
        {
            _usuarios = _usuarioService.ReadAll<UsuarioViewModel>().ToList();
            cbUsuario.DisplayMember = nameof(UsuarioViewModel.Nome);
            cbUsuario.ValueMember = nameof(UsuarioViewModel.Id);
            cbUsuario.DataSource = _usuarios;
            cbUsuario.SelectedIndex = -1;
        }

        private void CarregaMusicas()
        {
            _musicas = _musicaService.ReadAll<Musica>().Where(MusicaLancamento.EstaLancada).ToList();
            var ids = _musicas.Select(m => m.id).ToList();
            dataGridView1.DataSource = _musicaService.ReadAll<MusicaViewModel>().Where(m => ids.Contains(m.Id)).ToList();
            if (dataGridView1.Columns["ArtistaId"] is not null)
            {
                dataGridView1.Columns["ArtistaId"].Visible = false;
            }
            if (dataGridView1.Columns["AlbumId"] is not null)
            {
                dataGridView1.Columns["AlbumId"].Visible = false;
            }
        }

        private void materialBtnTocar_Click(object sender, EventArgs e)
        {
            Tocar();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Tocar();
        }

        private void materialBtnPausar_Click(object sender, EventArgs e)
        {
            if (_musicaAtual != null)
            {
                _player.Pause();
                _pausado = true;
                lblTocando.Text = $"Pausado: {_musicaAtual.nome}";
            }
        }

        private void materialBtnParar_Click(object sender, EventArgs e)
        {
            _player.Stop();
            _pausado = false;
            _musicaAtual = null;
            lblTocando.Text = "Nada tocando";
        }

        private void FormPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            _player.Stop();
            _player.Close();
        }

        private void Tocar()
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma música para tocar.", "Player", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cbUsuario.SelectedValue is not int usuarioId)
            {
                MessageBox.Show("Escolha quem está ouvindo.", "Player", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            var musica = _musicas.First(m => m.id == id);

            if (_pausado && _musicaAtual == musica)
            {
                _player.Play();
                _pausado = false;
                lblTocando.Text = $"Tocando: {musica.nome} - {musica.Artista?.nome}";
                return;
            }

            _player.Open(musica.arquivo);
            _player.Play();
            _musicaAtual = musica;
            _pausado = false;
            pictureBoxMusica.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxMusica.ImageLocation = UriParaCaminho(_musicaAtual.cover);
            lblTocando.Text = $"Tocando: {musica.nome} - {musica.Artista?.nome}";
            RegistrarReproducao(usuarioId, musica);
        }

        private void RegistrarReproducao(int usuarioId, Musica musica)
        {
            try
            {
                var reproducao = new Reproducao
                {
                    UsuarioId = usuarioId,
                    MusicaId = musica.id,
                    Musica = musica
                };
                _reproducaoService.Create<Reproducao, Reproducao, ReproducaoValidator>(reproducao);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        protected string UriParaCaminho(Uri? uri)
        {
            if (uri == null)
            {
                return string.Empty;
            }
            return uri.IsFile ? uri.LocalPath : uri.ToString();
        }
    }
}
