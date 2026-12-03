namespace HibikiApp.Cadastros
{
    partial class CadastroUsuario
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
            txtBoxEmail = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtBoxSenha = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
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
            txtBoxNome.Hint = "Nome";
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
            txtBoxNome.Size = new Size(500, 50);
            txtBoxNome.TabIndex = 1;
            txtBoxNome.TextAlign = HorizontalAlignment.Left;
            txtBoxNome.TrailingIcon = null;
            txtBoxNome.UseSystemPasswordChar = false;
            txtBoxEmail.AnimateReadOnly = false;
            txtBoxEmail.AutoCompleteMode = AutoCompleteMode.None;
            txtBoxEmail.AutoCompleteSource = AutoCompleteSource.None;
            txtBoxEmail.BackgroundImageLayout = ImageLayout.None;
            txtBoxEmail.CharacterCasing = CharacterCasing.Normal;
            txtBoxEmail.Depth = 0;
            txtBoxEmail.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBoxEmail.HideSelection = true;
            txtBoxEmail.Hint = "E-mail";
            txtBoxEmail.LeadingIcon = null;
            txtBoxEmail.Location = new Point(16, 148);
            txtBoxEmail.MaxLength = 32767;
            txtBoxEmail.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBoxEmail.Name = "txtBoxEmail";
            txtBoxEmail.PasswordChar = '\0';
            txtBoxEmail.PrefixSuffixText = null;
            txtBoxEmail.ReadOnly = false;
            txtBoxEmail.RightToLeft = RightToLeft.No;
            txtBoxEmail.SelectedText = "";
            txtBoxEmail.SelectionLength = 0;
            txtBoxEmail.SelectionStart = 0;
            txtBoxEmail.ShortcutsEnabled = true;
            txtBoxEmail.Size = new Size(500, 50);
            txtBoxEmail.TabIndex = 2;
            txtBoxEmail.TextAlign = HorizontalAlignment.Left;
            txtBoxEmail.TrailingIcon = null;
            txtBoxEmail.UseSystemPasswordChar = false;
            txtBoxSenha.AnimateReadOnly = false;
            txtBoxSenha.AutoCompleteMode = AutoCompleteMode.None;
            txtBoxSenha.AutoCompleteSource = AutoCompleteSource.None;
            txtBoxSenha.BackgroundImageLayout = ImageLayout.None;
            txtBoxSenha.CharacterCasing = CharacterCasing.Normal;
            txtBoxSenha.Depth = 0;
            txtBoxSenha.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBoxSenha.HideSelection = true;
            txtBoxSenha.Hint = "Senha";
            txtBoxSenha.LeadingIcon = null;
            txtBoxSenha.Location = new Point(16, 214);
            txtBoxSenha.MaxLength = 32767;
            txtBoxSenha.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBoxSenha.Name = "txtBoxSenha";
            txtBoxSenha.PasswordChar = '\0';
            txtBoxSenha.PrefixSuffixText = null;
            txtBoxSenha.ReadOnly = false;
            txtBoxSenha.RightToLeft = RightToLeft.No;
            txtBoxSenha.SelectedText = "";
            txtBoxSenha.SelectionLength = 0;
            txtBoxSenha.SelectionStart = 0;
            txtBoxSenha.ShortcutsEnabled = true;
            txtBoxSenha.Size = new Size(500, 50);
            txtBoxSenha.TabIndex = 3;
            txtBoxSenha.TextAlign = HorizontalAlignment.Left;
            txtBoxSenha.TrailingIcon = null;
            txtBoxSenha.UseSystemPasswordChar = true;
            tabPageCadastro.Controls.Add(txtBoxNome);
            tabPageCadastro.Controls.Add(txtBoxEmail);
            tabPageCadastro.Controls.Add(txtBoxSenha);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Name = "CadastroUsuario";
            Text = "Cadastro de Usuário";
            tabControlBase.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxEmail;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxSenha;
    }
}
