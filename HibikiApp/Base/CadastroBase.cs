using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HibikiApp.Base
{
    public partial class CadastroBase : MaterialForm
    {
        protected bool IsEditMode = false;

        public CadastroBase()
        {
            InitializeComponent();
        }

        private void materialBtnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }

        private void materialBtnCancelar_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Deseja realmente cancelar?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                LimpaCampos();
                IsEditMode = false;
                tabControlBase.SelectedIndex = 1;
            }
        }

        private void materialBtnNovo_Click(object sender, EventArgs e)
        {
            Novo();
        }

        private void materialBtnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void materialBtnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Deseja realmente excluir?", "Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    var id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
                    Deletar(id);
                    CarregarGrid();
                }
            }
            else
            {
                MessageBox.Show("Selecione um registro para excluir.", "Excluir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tabControlBase_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlBase.SelectedIndex == 1)
            {
                CarregarGrid();
            }
        }

        protected virtual void CarregarGrid()
        {
            throw new NotImplementedException();
        }

        protected virtual void Salvar()
        {
            throw new NotImplementedException();
        }

        protected virtual void Deletar(int id)
        {
            throw new NotImplementedException();
        }

        protected virtual void CarregarRegistro(DataGridViewRow row)
        {
            throw new NotImplementedException();
        }

        protected virtual void Novo()
        {
            IsEditMode = false;
            LimpaCampos();
            tabControlBase.SelectedIndex = 0;
        }

        protected virtual void Editar()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                IsEditMode = true;
                CarregarRegistro(dataGridView1.SelectedRows[0]);
                tabControlBase.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Selecione um registro para editar!", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        protected void LimpaCampos()
        {
            foreach (Control control in tabPageCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit textBox)
                {
                    textBox.Clear();
                }
                else if (control is MaterialComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is CheckedListBox lista)
                {
                    for (int i = 0; i < lista.Items.Count; i++)
                    {
                        lista.SetItemChecked(i, false);
                    }
                }
                else if (control is DateTimePicker data)
                {
                    data.Value = DateTime.Today;
                }
            }
        }

        protected string ProcurarArquivo(string filtro)
        {
            using var dialog = new OpenFileDialog();
            dialog.Filter = filtro;
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : string.Empty;
        }

        protected Uri? CaminhoParaUri(string caminho)
        {
            return string.IsNullOrWhiteSpace(caminho) ? null : new Uri(caminho);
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
