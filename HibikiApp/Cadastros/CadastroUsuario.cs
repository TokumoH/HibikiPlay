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
    public partial class CadastroUsuario : CadastroBase
    {
        private readonly IBaseService<Usuario> _usuarioService;
        private List<UsuarioViewModel> _usuarios = new List<UsuarioViewModel>();

        public CadastroUsuario(IBaseService<Usuario> usuarioService)
        {
            _usuarioService = usuarioService;
            InitializeComponent();
        }

        private void PreencheObjeto(Usuario usuario)
        {
            usuario.nome = txtBoxNome.Text;
            usuario.email = txtBoxEmail.Text;
            usuario.senha = txtBoxSenha.Text;
        }

        private void PreencheTela(Usuario usuario)
        {
            txtBoxId.Text = usuario.id.ToString();
            txtBoxNome.Text = usuario.nome;
            txtBoxEmail.Text = usuario.email;
            txtBoxSenha.Text = usuario.senha;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var usuario = _usuarioService.ReadById<Usuario>(Convert.ToInt32(txtBoxId.Text));
                    PreencheObjeto(usuario);
                    _usuarioService.Update<Usuario, Usuario, UsuarioValidator>(usuario);
                }
                else
                {
                    var usuario = new Usuario();
                    PreencheObjeto(usuario);
                    _usuarioService.Create<Usuario, Usuario, UsuarioValidator>(usuario);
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
                _usuarioService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var usuario = _usuarioService.ReadById<Usuario>(Convert.ToInt32(row.Cells["Id"].Value));
            PreencheTela(usuario);
        }

        protected override void CarregarGrid()
        {
            _usuarios = _usuarioService.ReadAll<UsuarioViewModel>().ToList();
            dataGridView1.DataSource = _usuarios;
        }
    }
}
