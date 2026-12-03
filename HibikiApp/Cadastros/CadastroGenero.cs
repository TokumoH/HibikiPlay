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
    public partial class CadastroGenero : CadastroBase
    {
        private readonly IBaseService<Genero> _generoService;
        private List<GeneroViewModel> _generos = new List<GeneroViewModel>();

        public CadastroGenero(IBaseService<Genero> generoService)
        {
            _generoService = generoService;
            InitializeComponent();
        }

        private void PreencheObjeto(Genero genero)
        {
            genero.nome = txtBoxNome.Text;
        }

        private void PreencheTela(Genero genero)
        {
            txtBoxId.Text = genero.id.ToString();
            txtBoxNome.Text = genero.nome;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var genero = _generoService.ReadById<Genero>(Convert.ToInt32(txtBoxId.Text));
                    PreencheObjeto(genero);
                    _generoService.Update<Genero, Genero, GeneroValidator>(genero);
                }
                else
                {
                    var genero = new Genero();
                    PreencheObjeto(genero);
                    _generoService.Create<Genero, Genero, GeneroValidator>(genero);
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
                _generoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var genero = _generoService.ReadById<Genero>(Convert.ToInt32(row.Cells["Id"].Value));
            PreencheTela(genero);
        }

        protected override void CarregarGrid()
        {
            _generos = _generoService.ReadAll<GeneroViewModel>().ToList();
            dataGridView1.DataSource = _generos;
        }
    }
}
