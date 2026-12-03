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
using System.Windows.Media;

namespace HibikiApp.Cadastros
{
    public partial class CadastroMusica : CadastroBase
    {
        private readonly IBaseService<Musica> _musicaService;
        private readonly IBaseService<Artista> _artistaService;
        private readonly IBaseService<Album> _albumService;
        private readonly IBaseService<Genero> _generoService;
        private List<MusicaViewModel> _musicas = new List<MusicaViewModel>();
        private List<ArtistaViewModel> _artistas = new List<ArtistaViewModel>();
        private List<ArtistaViewModel> _featureds = new List<ArtistaViewModel>();
        private List<AlbumViewModel> _albuns = new List<AlbumViewModel>();
        private List<GeneroViewModel> _generos = new List<GeneroViewModel>();
        private readonly MediaPlayer _leitorDuracao = new MediaPlayer();
        public CadastroMusica(IBaseService<Musica> musicaService, IBaseService<Artista> artistaService, IBaseService<Album> albumService, IBaseService<Genero> generoService)
        {
            _musicaService = musicaService;
            _artistaService = artistaService;
            _albumService = albumService;
            _generoService = generoService;
            _leitorDuracao.MediaOpened += LeitorDuracao_MediaOpened;
            InitializeComponent();
            CarregaArtistas();
            CarregaAlbuns();
            CarregaGeneros();
            CarregaFeatureds();
        }

        private void CarregaArtistas()
        {
            _artistas = _artistaService.ReadAll<ArtistaViewModel>().ToList();
            cbArtista.DisplayMember = nameof(ArtistaViewModel.Nome);
            cbArtista.ValueMember = nameof(ArtistaViewModel.Id);
            cbArtista.DataSource = _artistas;
            cbArtista.SelectedIndex = -1;
        }

        private void CarregaAlbuns()
        {
            _albuns = _albumService.ReadAll<AlbumViewModel>().ToList();
            cbAlbum.DisplayMember = nameof(AlbumViewModel.Nome);
            cbAlbum.ValueMember = nameof(AlbumViewModel.Id);
            cbAlbum.DataSource = _albuns;
            cbAlbum.SelectedIndex = -1;
        }

        private void CarregaGeneros()
        {
            _generos = _generoService.ReadAll<GeneroViewModel>().ToList();
            clbGeneros.DataSource = _generos;
            clbGeneros.DisplayMember = nameof(GeneroViewModel.Nome);
            clbGeneros.ValueMember = nameof(GeneroViewModel.Id);
        }

        private void CarregaFeatureds()
        {
            _featureds = _artistaService.ReadAll<ArtistaViewModel>().ToList();
            clbFeatured.DataSource = _featureds;
            clbFeatured.DisplayMember = nameof(ArtistaViewModel.Nome);
            clbFeatured.ValueMember = nameof(ArtistaViewModel.Id);
        }
        private void LeitorDuracao_MediaOpened(object? sender, EventArgs e)
        {
            if (_leitorDuracao.NaturalDuration.HasTimeSpan)
            {
                txtBoxDuracao.Text = _leitorDuracao.NaturalDuration.TimeSpan.ToString(@"mm\:ss");
            }
            _leitorDuracao.Close();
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

        private List<int> FeaturedsMarcados()
        {
            return clbFeatured.CheckedItems.Cast<ArtistaViewModel>().Select(i => i.Id).ToList();
        }

        private void MarcaFeatureds(List<int> ids)
        {
            for (int i = 0; i < clbFeatured.Items.Count; i++)
            {
                clbFeatured.SetItemChecked(i, ids.Contains(((ArtistaViewModel)clbFeatured.Items[i]).Id));
            }
        }

        private void materialBtnProcurarArquivo_Click(object sender, EventArgs e)
        {
            var caminho = ProcurarArquivo("Áudio|*.mp3;*.wav");
            if (caminho != string.Empty)
            {
                txtBoxArquivo.Text = caminho;
                _leitorDuracao.Open(new Uri(caminho));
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

        private void PreencheObjeto(Musica musica)
        {
            musica.nome = txtBoxNome.Text;
            musica.duracao = TimeSpan.TryParse("00:" + txtBoxDuracao.Text, out var duracao) ? duracao : TimeSpan.Zero;
            musica.data_lancamento = DateTime.SpecifyKind(dtpLancamento.Value.Date, DateTimeKind.Local).ToUniversalTime();
            musica.Artista = cbArtista.SelectedValue is int artistaId ? _artistaService.ReadById<Artista>(artistaId) : null!;
            musica.Album = cbAlbum.SelectedValue is int albumId ? _albumService.ReadById<Album>(albumId) : null!;
            musica.arquivo = CaminhoParaUri(txtBoxArquivo.Text)!;
            musica.cover = CaminhoParaUri(txtBoxCover.Text);
            var generos = GenerosMarcados();
            musica.MusicaGeneros ??= new List<MusicaGenero>();
            foreach (var item in musica.MusicaGeneros.Where(x => !generos.Contains(x.GeneroId)).ToList())
            {
                musica.MusicaGeneros.Remove(item);
            }
            foreach (var id in generos.Where(n => !musica.MusicaGeneros.Any(x => x.GeneroId == n)))
            {
                musica.MusicaGeneros.Add(new MusicaGenero { GeneroId = id });
            }
            var featureds = FeaturedsMarcados();
            musica.MusicaFeatureds ??= new List<MusicaFeatured>();
            foreach (var item in musica.MusicaFeatureds.Where(x => !featureds.Contains(x.ArtistaId)).ToList())
            {
                musica.MusicaFeatureds.Remove(item);
            }
            foreach (var id in featureds.Where(n => !musica.MusicaFeatureds.Any(x => x.ArtistaId == n)))
            {
                musica.MusicaFeatureds.Add(new MusicaFeatured { ArtistaId = id });
            }
        }

        private void PreencheTela(Musica musica)
        {
            txtBoxId.Text = musica.id.ToString();
            txtBoxNome.Text = musica.nome;
            txtBoxDuracao.Text = musica.duracao.ToString(@"mm\:ss");
            dtpLancamento.Value = musica.data_lancamento.ToLocalTime();
            cbArtista.SelectedValue = musica.Artista?.id ?? 0;
            cbAlbum.SelectedValue = musica.Album?.id ?? 0;
            txtBoxArquivo.Text = UriParaCaminho(musica.arquivo);
            txtBoxCover.Text = UriParaCaminho(musica.cover);
            MarcaGeneros(musica.MusicaGeneros?.Select(mg => mg.GeneroId).ToList() ?? new List<int>());
            MarcaFeatureds(musica.MusicaFeatureds?.Select(mf => mf.ArtistaId).ToList() ?? new List<int>());
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var musica = _musicaService.ReadById<Musica>(Convert.ToInt32(txtBoxId.Text));
                    PreencheObjeto(musica);
                    _musicaService.Update<Musica, Musica, MusicaValidator>(musica);
                }
                else
                {
                    var musica = new Musica();
                    PreencheObjeto(musica);
                    _musicaService.Create<Musica, Musica, MusicaValidator>(musica);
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
                _musicaService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var musica = _musicaService.ReadById<Musica>(Convert.ToInt32(row.Cells["Id"].Value));
            PreencheTela(musica);
        }

        protected override void CarregarGrid()
        {
            _musicas = _musicaService.ReadAll<MusicaViewModel>().ToList();
            dataGridView1.DataSource = _musicas;
            if (dataGridView1.Columns["ArtistaId"] is not null)
            {
                dataGridView1.Columns["ArtistaId"].Visible = false;
            }
            if (dataGridView1.Columns["AlbumId"] is not null)
            {
                dataGridView1.Columns["AlbumId"].Visible = false;
            }
        }
    }
}
