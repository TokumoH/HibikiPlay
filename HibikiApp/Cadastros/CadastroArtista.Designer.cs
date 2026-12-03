namespace HibikiApp.Cadastros
{
    partial class CadastroArtista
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
            txtBoxNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            lblGeneros = new ReaLTaiizor.Controls.MaterialLabel();
            clbGeneros = new CheckedListBox();
            tabControlBase.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            txtBoxNome.AnimateReadOnly = false;
            txtBoxNome.AutoCompleteMode = AutoCompleteMode.None;
            txtBoxNome.AutoCompleteSource = AutoCompleteSource.None;
            txtBoxNome.BackgroundImageLayout = ImageLayout.None;
            txtBoxNome.CharacterCasing = CharacterCasing.Normal;
            txtBoxNome.Depth = 0;
            txtBoxNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBoxNome.HideSelection = true;
            txtBoxNome.Hint = "Nome do artista";
            txtBoxNome.LeadingIcon = null;
            txtBoxNome.Location = new Point(16, 82);
            txtBoxNome.MaxLength = 32767;
            txtBoxNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBoxNome.Name = "txtBoxNome";
            txtBoxNome.PasswordChar = '\0';
            txtBoxNome.PrefixSuffixText = null;
            txtBoxNome.ReadOnly = false;
            txtBoxNome.RightToLeft = RightToLeft.No;
            txtBoxNome.SelectedText = "";
            txtBoxNome.SelectionLength = 0;
            txtBoxNome.SelectionStart = 0;
            txtBoxNome.ShortcutsEnabled = true;
            txtBoxNome.Size = new Size(420, 50);
            txtBoxNome.TabIndex = 1;
            txtBoxNome.TextAlign = HorizontalAlignment.Left;
            txtBoxNome.TrailingIcon = null;
            txtBoxNome.UseSystemPasswordChar = false;
            lblGeneros.AutoSize = true;
            lblGeneros.Depth = 0;
            lblGeneros.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblGeneros.Location = new Point(470, 16);
            lblGeneros.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblGeneros.Name = "lblGeneros";
            lblGeneros.Size = new Size(60, 19);
            lblGeneros.TabIndex = 2;
            lblGeneros.Text = "Gêneros";
            clbGeneros.BorderStyle = BorderStyle.FixedSingle;
            clbGeneros.CheckOnClick = true;
            clbGeneros.Font = new Font("Segoe UI", 10F);
            clbGeneros.FormattingEnabled = true;
            clbGeneros.Location = new Point(470, 42);
            clbGeneros.Name = "clbGeneros";
            clbGeneros.Size = new Size(390, 270);
            clbGeneros.TabIndex = 3;
            tabPageCadastro.Controls.Add(txtBoxNome);
            tabPageCadastro.Controls.Add(lblGeneros);
            tabPageCadastro.Controls.Add(clbGeneros);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Name = "CadastroArtista";
            Text = "Cadastro de Artista";
            tabControlBase.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxNome;
        private ReaLTaiizor.Controls.MaterialLabel lblGeneros;
        private CheckedListBox clbGeneros;
    }
}
