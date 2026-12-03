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
    public partial class CadastroArtista : CadastroBase
    {
        private readonly IBaseService<Artista> _artistaService;
        private readonly IBaseService<Genero> _generoService;
        private List<ArtistaViewModel> _artistas = new List<ArtistaViewModel>();
        private List<GeneroViewModel> _generos = new List<GeneroViewModel>();

        public CadastroArtista(IBaseService<Artista> artistaService, IBaseService<Genero> generoService)
        {
            _artistaService = artistaService;
            _generoService = generoService;
            InitializeComponent();
            CarregaGeneros();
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

        private void PreencheObjeto(Artista artista)
        {
            artista.nome = txtBoxNome.Text;
            var generos = GenerosMarcados();
            artista.ArtistaGeneros ??= new List<ArtistaGenero>();
            foreach (var item in artista.ArtistaGeneros.Where(x => !generos.Contains(x.GeneroId)).ToList())
            {
                artista.ArtistaGeneros.Remove(item);
            }
            foreach (var id in generos.Where(n => !artista.ArtistaGeneros.Any(x => x.GeneroId == n)))
            {
                artista.ArtistaGeneros.Add(new ArtistaGenero { GeneroId = id });
            }
        }

        private void PreencheTela(Artista artista)
        {
            txtBoxId.Text = artista.id.ToString();
            txtBoxNome.Text = artista.nome;
            MarcaGeneros(artista.ArtistaGeneros?.Select(ag => ag.GeneroId).ToList() ?? new List<int>());
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var artista = _artistaService.ReadById<Artista>(Convert.ToInt32(txtBoxId.Text));
                    PreencheObjeto(artista);
                    _artistaService.Update<Artista, Artista, ArtistaValidator>(artista);
                }
                else
                {
                    var artista = new Artista();
                    PreencheObjeto(artista);
                    _artistaService.Create<Artista, Artista, ArtistaValidator>(artista);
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
                _artistaService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var artista = _artistaService.ReadById<Artista>(Convert.ToInt32(row.Cells["Id"].Value));
            PreencheTela(artista);
        }

        protected override void CarregarGrid()
        {
            _artistas = _artistaService.ReadAll<ArtistaViewModel>().ToList();
            dataGridView1.DataSource = _artistas;
        }
    }
}
