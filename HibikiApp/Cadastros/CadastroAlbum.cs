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
    public partial class CadastroAlbum : CadastroBase
    {
        private readonly IBaseService<Album> _albumService;
        private readonly IBaseService<Artista> _artistaService;
        private readonly IBaseService<Genero> _generoService;
        private List<AlbumViewModel> _albuns = new List<AlbumViewModel>();
        private List<ArtistaViewModel> _artistas = new List<ArtistaViewModel>();
        private List<GeneroViewModel> _generos = new List<GeneroViewModel>();

        public CadastroAlbum(IBaseService<Album> albumService, IBaseService<Artista> artistaService, IBaseService<Genero> generoService)
        {
            _albumService = albumService;
            _artistaService = artistaService;
            _generoService = generoService;
            InitializeComponent();
            CarregaArtistas();
            CarregaGeneros();
        }

        private void CarregaArtistas()
        {
            _artistas = _artistaService.ReadAll<ArtistaViewModel>().ToList();
            cbArtista.DisplayMember = nameof(ArtistaViewModel.Nome);
            cbArtista.ValueMember = nameof(ArtistaViewModel.Id);
            cbArtista.DataSource = _artistas;
            cbArtista.SelectedIndex = -1;
        }

        private void CarregaGeneros()
        {
            _generos = _generoService.ReadAll<GeneroViewModel>().ToList();
            clbGeneros.DataSource = _generos;
            clbGeneros.DisplayMember = nameof(GeneroViewModel.Nome);
            clbGeneros.ValueMember = nameof(GeneroViewModel.Id);
        }

        private List<int> GenerosMarcados()
        {
            return clbGeneros.CheckedItems.Cast<GeneroViewModel>().Select(i => i.Id).ToList();
        }

        private void MarcaGeneros(List<int> ids)
        {
            for (int i = 0; i < clbGeneros.Items.Count; i++)
            {
                clbGeneros.SetItemChecked(i, ids.Contains(((GeneroViewModel)clbGeneros.Items[i]).Id));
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

        private void PreencheObjeto(Album album)
        {
            album.nome = txtBoxNome.Text;
            album.Artista = cbArtista.SelectedValue is int artistaId ? _artistaService.ReadById<Artista>(artistaId) : null!;
            album.cover = CaminhoParaUri(txtBoxCover.Text)!;
            var generos = GenerosMarcados();
            album.AlbumGeneros ??= new List<AlbumGenero>();
            foreach (var item in album.AlbumGeneros.Where(x => !generos.Contains(x.GeneroId)).ToList())
            {
                album.AlbumGeneros.Remove(item);
            }
            foreach (var id in generos.Where(n => !album.AlbumGeneros.Any(x => x.GeneroId == n)))
            {
                album.AlbumGeneros.Add(new AlbumGenero { GeneroId = id });
            }
        }

        private void PreencheTela(Album album)
        {
            txtBoxId.Text = album.id.ToString();
            txtBoxNome.Text = album.nome;
            cbArtista.SelectedValue = album.Artista?.id ?? 0;
            txtBoxCover.Text = UriParaCaminho(album.cover);
            MarcaGeneros(album.AlbumGeneros?.Select(ag => ag.GeneroId).ToList() ?? new List<int>());
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var album = _albumService.ReadById<Album>(Convert.ToInt32(txtBoxId.Text));
                    PreencheObjeto(album);
                    _albumService.Update<Album, Album, AlbumValidator>(album);
                }
                else
                {
                    var album = new Album();
                    PreencheObjeto(album);
                    _albumService.Create<Album, Album, AlbumValidator>(album);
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
                _albumService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var album = _albumService.ReadById<Album>(Convert.ToInt32(row.Cells["Id"].Value));
            PreencheTela(album);
        }

        protected override void CarregarGrid()
        {
            _albuns = _albumService.ReadAll<AlbumViewModel>().ToList();
            dataGridView1.DataSource = _albuns;
            if (dataGridView1.Columns["ArtistaId"] is not null)
            {
                dataGridView1.Columns["ArtistaId"].Visible = false;
            }
        }
    }
}
