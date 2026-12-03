namespace HibikiApp.Cadastros
{
    partial class CadastroPlaylist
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
            cbUsuario = new ReaLTaiizor.Controls.MaterialComboBox();
            txtBoxCover = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            materialBtnProcurarCover = new ReaLTaiizor.Controls.MaterialButton();
            lblMusicas = new ReaLTaiizor.Controls.MaterialLabel();
            clbMusicas = new CheckedListBox();
            tabControlBase.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtBoxNome);
            tabPageCadastro.Controls.Add(cbUsuario);
            tabPageCadastro.Controls.Add(txtBoxCover);
            tabPageCadastro.Controls.Add(materialBtnProcurarCover);
            tabPageCadastro.Controls.Add(lblMusicas);
            tabPageCadastro.Controls.Add(clbMusicas);
            tabPageCadastro.Controls.SetChildIndex(clbMusicas, 0);
            tabPageCadastro.Controls.SetChildIndex(lblMusicas, 0);
            tabPageCadastro.Controls.SetChildIndex(materialBtnProcurarCover, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxCover, 0);
            tabPageCadastro.Controls.SetChildIndex(cbUsuario, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxId, 0);
            // 
            // tabSelector
            // 
            tabSelector.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            // 
            // txtBoxNome
            // 
            txtBoxNome.AnimateReadOnly = false;
            txtBoxNome.AutoCompleteMode = AutoCompleteMode.None;
            txtBoxNome.AutoCompleteSource = AutoCompleteSource.None;
            txtBoxNome.BackgroundImageLayout = ImageLayout.None;
            txtBoxNome.CharacterCasing = CharacterCasing.Normal;
            txtBoxNome.Depth = 0;
            txtBoxNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBoxNome.HideSelection = true;
            txtBoxNome.Hint = "Nome da playlist";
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
            txtBoxNome.Size = new Size(420, 60);
            txtBoxNome.TabIndex = 1;
            txtBoxNome.TabStop = false;
            txtBoxNome.TextAlign = HorizontalAlignment.Left;
            txtBoxNome.TrailingIcon = null;
            txtBoxNome.UseSystemPasswordChar = false;
            // 
            // cbUsuario
            // 
            cbUsuario.AutoResize = false;
            cbUsuario.BackColor = Color.FromArgb(255, 255, 255);
            cbUsuario.Depth = 0;
            cbUsuario.DrawMode = DrawMode.OwnerDrawVariable;
            cbUsuario.DropDownHeight = 218;
            cbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cbUsuario.DropDownWidth = 420;
            cbUsuario.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbUsuario.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbUsuario.FormattingEnabled = true;
            cbUsuario.Hint = "Dono (usuário)";
            cbUsuario.IntegralHeight = false;
            cbUsuario.ItemHeight = 54;
            cbUsuario.Location = new Point(16, 148);
            cbUsuario.MaxDropDownItems = 4;
            cbUsuario.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cbUsuario.Name = "cbUsuario";
            cbUsuario.Size = new Size(420, 60);
            cbUsuario.StartIndex = 0;
            cbUsuario.TabIndex = 2;
            // 
            // txtBoxCover
            // 
            txtBoxCover.AnimateReadOnly = false;
            txtBoxCover.AutoCompleteMode = AutoCompleteMode.None;
            txtBoxCover.AutoCompleteSource = AutoCompleteSource.None;
            txtBoxCover.BackgroundImageLayout = ImageLayout.None;
            txtBoxCover.CharacterCasing = CharacterCasing.Normal;
            txtBoxCover.Depth = 0;
            txtBoxCover.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBoxCover.HideSelection = true;
            txtBoxCover.Hint = "Capa";
            txtBoxCover.LeadingIcon = null;
            txtBoxCover.Location = new Point(16, 214);
            txtBoxCover.MaxLength = 32767;
            txtBoxCover.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBoxCover.Name = "txtBoxCover";
            txtBoxCover.PasswordChar = '\0';
            txtBoxCover.PrefixSuffixText = null;
            txtBoxCover.ReadOnly = true;
            txtBoxCover.RightToLeft = RightToLeft.No;
            txtBoxCover.SelectedText = "";
            txtBoxCover.SelectionLength = 0;
            txtBoxCover.SelectionStart = 0;
            txtBoxCover.ShortcutsEnabled = true;
            txtBoxCover.Size = new Size(290, 60);
            txtBoxCover.TabIndex = 3;
            txtBoxCover.TabStop = false;
            txtBoxCover.TextAlign = HorizontalAlignment.Left;
            txtBoxCover.TrailingIcon = null;
            txtBoxCover.UseSystemPasswordChar = false;
            // 
            // materialBtnProcurarCover
            // 
            materialBtnProcurarCover.AutoSize = false;
            materialBtnProcurarCover.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnProcurarCover.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnProcurarCover.Depth = 0;
            materialBtnProcurarCover.HighEmphasis = true;
            materialBtnProcurarCover.Icon = null;
            materialBtnProcurarCover.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnProcurarCover.Location = new Point(316, 221);
            materialBtnProcurarCover.Margin = new Padding(6);
            materialBtnProcurarCover.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnProcurarCover.Name = "materialBtnProcurarCover";
            materialBtnProcurarCover.NoAccentTextColor = Color.Empty;
            materialBtnProcurarCover.Size = new Size(120, 36);
            materialBtnProcurarCover.TabIndex = 4;
            materialBtnProcurarCover.Text = "Procurar";
            materialBtnProcurarCover.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnProcurarCover.UseAccentColor = false;
            materialBtnProcurarCover.UseVisualStyleBackColor = true;
            materialBtnProcurarCover.Click += materialBtnProcurarCover_Click;
            // 
            // lblMusicas
            // 
            lblMusicas.AutoSize = true;
            lblMusicas.Depth = 0;
            lblMusicas.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblMusicas.Location = new Point(470, 16);
            lblMusicas.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblMusicas.Name = "lblMusicas";
            lblMusicas.Size = new Size(170, 24);
            lblMusicas.TabIndex = 5;
            lblMusicas.Text = "Músicas da playlist";
            // 
            // clbMusicas
            // 
            clbMusicas.BorderStyle = BorderStyle.FixedSingle;
            clbMusicas.CheckOnClick = true;
            clbMusicas.Font = new Font("Segoe UI", 10F);
            clbMusicas.FormattingEnabled = true;
            clbMusicas.Location = new Point(470, 42);
            clbMusicas.Name = "clbMusicas";
            clbMusicas.Size = new Size(390, 252);
            clbMusicas.TabIndex = 6;
            // 
            // CadastroPlaylist
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Name = "CadastroPlaylist";
            Text = "Cadastro de Playlist";
            tabControlBase.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxNome;
        private ReaLTaiizor.Controls.MaterialComboBox cbUsuario;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxCover;
        private ReaLTaiizor.Controls.MaterialButton materialBtnProcurarCover;
        private ReaLTaiizor.Controls.MaterialLabel lblMusicas;
        private CheckedListBox clbMusicas;
    }
}
