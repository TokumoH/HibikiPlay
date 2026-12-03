using HibikiApp.Base;
using HibikiApp.Models;
using HibikiDomain;
using HibikiServices.Base;
using HibikiServices.Validators;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HibikiApp.Cadastros
{
    public partial class CadastroPlaylist : CadastroBase
    {
        private readonly IBaseService<Playlist> _playlistService;
        private readonly IBaseService<Usuario> _usuarioService;
        private readonly IBaseService<Musica> _musicaService;
        private List<PlaylistViewModel> _playlists = new List<PlaylistViewModel>();
        private List<UsuarioViewModel> _usuarios = new List<UsuarioViewModel>();
        private List<MusicaViewModel> _musicas = new List<MusicaViewModel>();

        public CadastroPlaylist(IBaseService<Playlist> playlistService, IBaseService<Usuario> usuarioService, IBaseService<Musica> musicaService)
        {
            _playlistService = playlistService;
            _usuarioService = usuarioService;
            _musicaService = musicaService;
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
            _musicas = _musicaService.ReadAll<MusicaViewModel>().ToList();
            clbMusicas.DataSource = _musicas;
            clbMusicas.DisplayMember = nameof(MusicaViewModel.Nome);
            clbMusicas.ValueMember = nameof(MusicaViewModel.Id);
        }

        private List<int> MusicasMarcados()
        {
            return clbMusicas.CheckedItems.Cast<MusicaViewModel>().Select(i => i.Id).ToList();
        }

        private void MarcaMusicas(List<int> ids)
        {
            for (int i = 0; i < clbMusicas.Items.Count; i++)
            {
                clbMusicas.SetItemChecked(i, ids.Contains(((MusicaViewModel)clbMusicas.Items[i]).Id));
            }
        }

        private void materialBtnProcurarCover_Click(object sender, EventArgs e)
        {
            var caminho = ProcurarArquivo("Imagens|*.png;*.jpg;*.jpeg");
            if (caminho != string.Empty)
            {
                txtBoxCover.Text = caminho;
            }
        }

        private void PreencheObjeto(Playlist playlist)
        {
            playlist.nome = txtBoxNome.Text;
            playlist.Users = cbUsuario.SelectedValue is int usuarioId ? _usuarioService.ReadById<Usuario>(usuarioId) : null!;
            playlist.cover = CaminhoParaUri(txtBoxCover.Text)!;
            var musicas = MusicasMarcados();
            playlist.MusicaPlaylists ??= new List<MusicaPlaylist>();
            foreach (var item in playlist.MusicaPlaylists.Where(x => !musicas.Contains(x.MusicaId)).ToList())
            {
                playlist.MusicaPlaylists.Remove(item);
            }
            foreach (var id in musicas.Where(n => !playlist.MusicaPlaylists.Any(x => x.MusicaId == n)))
            {
                playlist.MusicaPlaylists.Add(new MusicaPlaylist { MusicaId = id, Posicao = playlist.MusicaPlaylists.Count + 1, data_adicao = DateTime.UtcNow });
            }
        }

        private void PreencheTela(Playlist playlist)
        {
            txtBoxId.Text = playlist.id.ToString();
            txtBoxNome.Text = playlist.nome;
            cbUsuario.SelectedValue = playlist.Users?.id ?? 0;
            txtBoxCover.Text = UriParaCaminho(playlist.cover);
            MarcaMusicas(playlist.MusicaPlaylists?.Select(mp => mp.MusicaId).ToList() ?? new List<int>());
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var playlist = _playlistService.ReadById<Playlist>(Convert.ToInt32(txtBoxId.Text));
                    PreencheObjeto(playlist);
                    _playlistService.Update<Playlist, Playlist, PlaylistValidator>(playlist);
                }
                else
                {
                    var playlist = new Playlist();
                    PreencheObjeto(playlist);
                    _playlistService.Create<Playlist, Playlist, PlaylistValidator>(playlist);
                }
                IsEditMode = false;
                tabControlBase.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _playlistService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var playlist = _playlistService.ReadById<Playlist>(Convert.ToInt32(row.Cells["Id"].Value));
            PreencheTela(playlist);
        }

        protected override void CarregarGrid()
        {
            _playlists = _playlistService.ReadAll<PlaylistViewModel>().ToList();
            dataGridView1.DataSource = _playlists;
            if (dataGridView1.Columns["UsuarioId"] is not null)
            {
                dataGridView1.Columns["UsuarioId"].Visible = false;
            }
        }
    }
}
