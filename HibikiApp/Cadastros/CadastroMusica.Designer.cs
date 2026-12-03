namespace HibikiApp.Cadastros
{
    partial class CadastroMusica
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
            cbArtista = new ReaLTaiizor.Controls.MaterialComboBox();
            cbAlbum = new ReaLTaiizor.Controls.MaterialComboBox();
            txtBoxDuracao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            lblLancamento = new ReaLTaiizor.Controls.MaterialLabel();
            dtpLancamento = new DateTimePicker();
            txtBoxArquivo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            materialBtnProcurarArquivo = new ReaLTaiizor.Controls.MaterialButton();
            txtBoxCover = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            materialBtnProcurarCover = new ReaLTaiizor.Controls.MaterialButton();
            lblGeneros = new ReaLTaiizor.Controls.MaterialLabel();
            clbGeneros = new CheckedListBox();
            lblFeatured = new ReaLTaiizor.Controls.MaterialLabel();
            clbFeatured = new CheckedListBox();
            tabControlBase.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlBase
            // 
            tabControlBase.Size = new Size(1174, 511);
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtBoxNome);
            tabPageCadastro.Controls.Add(cbArtista);
            tabPageCadastro.Controls.Add(cbAlbum);
            tabPageCadastro.Controls.Add(txtBoxDuracao);
            tabPageCadastro.Controls.Add(lblLancamento);
            tabPageCadastro.Controls.Add(dtpLancamento);
            tabPageCadastro.Controls.Add(txtBoxArquivo);
            tabPageCadastro.Controls.Add(materialBtnProcurarArquivo);
            tabPageCadastro.Controls.Add(txtBoxCover);
            tabPageCadastro.Controls.Add(materialBtnProcurarCover);
            tabPageCadastro.Controls.Add(lblGeneros);
            tabPageCadastro.Controls.Add(clbGeneros);
            tabPageCadastro.Controls.Add(lblFeatured);
            tabPageCadastro.Controls.Add(clbFeatured);
            tabPageCadastro.Size = new Size(1166, 478);
            tabPageCadastro.Controls.SetChildIndex(clbFeatured, 0);
            tabPageCadastro.Controls.SetChildIndex(lblFeatured, 0);
            tabPageCadastro.Controls.SetChildIndex(clbGeneros, 0);
            tabPageCadastro.Controls.SetChildIndex(lblGeneros, 0);
            tabPageCadastro.Controls.SetChildIndex(materialBtnProcurarCover, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxCover, 0);
            tabPageCadastro.Controls.SetChildIndex(materialBtnProcurarArquivo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxArquivo, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpLancamento, 0);
            tabPageCadastro.Controls.SetChildIndex(lblLancamento, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxDuracao, 0);
            tabPageCadastro.Controls.SetChildIndex(cbAlbum, 0);
            tabPageCadastro.Controls.SetChildIndex(cbArtista, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxId, 0);
            // 
            // tabSelector
            // 
            tabSelector.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            tabSelector.Size = new Size(1174, 48);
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
            txtBoxNome.Hint = "Nome da música";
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
            txtBoxNome.Size = new Size(360, 60);
            txtBoxNome.TabIndex = 1;
            txtBoxNome.TabStop = false;
            txtBoxNome.TextAlign = HorizontalAlignment.Left;
            txtBoxNome.TrailingIcon = null;
            txtBoxNome.UseSystemPasswordChar = false;
            // 
            // cbArtista
            // 
            cbArtista.AutoResize = false;
            cbArtista.BackColor = Color.FromArgb(255, 255, 255);
            cbArtista.Depth = 0;
            cbArtista.DrawMode = DrawMode.OwnerDrawVariable;
            cbArtista.DropDownHeight = 218;
            cbArtista.DropDownStyle = ComboBoxStyle.DropDownList;
            cbArtista.DropDownWidth = 360;
            cbArtista.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbArtista.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbArtista.FormattingEnabled = true;
            cbArtista.Hint = "Artista";
            cbArtista.IntegralHeight = false;
            cbArtista.ItemHeight = 54;
            cbArtista.Location = new Point(16, 148);
            cbArtista.MaxDropDownItems = 4;
            cbArtista.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cbArtista.Name = "cbArtista";
            cbArtista.Size = new Size(360, 60);
            cbArtista.StartIndex = 0;
            cbArtista.TabIndex = 2;
            // 
            // cbAlbum
            // 
            cbAlbum.AutoResize = false;
            cbAlbum.BackColor = Color.FromArgb(255, 255, 255);
            cbAlbum.Depth = 0;
            cbAlbum.DrawMode = DrawMode.OwnerDrawVariable;
            cbAlbum.DropDownHeight = 218;
            cbAlbum.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAlbum.DropDownWidth = 360;
            cbAlbum.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbAlbum.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbAlbum.FormattingEnabled = true;
            cbAlbum.Hint = "Álbum";
            cbAlbum.IntegralHeight = false;
            cbAlbum.ItemHeight = 54;
            cbAlbum.Location = new Point(16, 214);
            cbAlbum.MaxDropDownItems = 4;
            cbAlbum.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cbAlbum.Name = "cbAlbum";
            cbAlbum.Size = new Size(360, 60);
            cbAlbum.StartIndex = 0;
            cbAlbum.TabIndex = 3;
            // 
            // txtBoxDuracao
            // 
            txtBoxDuracao.AnimateReadOnly = false;
            txtBoxDuracao.AutoCompleteMode = AutoCompleteMode.None;
            txtBoxDuracao.AutoCompleteSource = AutoCompleteSource.None;
            txtBoxDuracao.BackgroundImageLayout = ImageLayout.None;
            txtBoxDuracao.CharacterCasing = CharacterCasing.Normal;
            txtBoxDuracao.Depth = 0;
            txtBoxDuracao.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBoxDuracao.HideSelection = true;
            txtBoxDuracao.Hint = "Duração (mm:ss)";
            txtBoxDuracao.LeadingIcon = null;
            txtBoxDuracao.Location = new Point(16, 280);
            txtBoxDuracao.MaxLength = 32767;
            txtBoxDuracao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBoxDuracao.Name = "txtBoxDuracao";
            txtBoxDuracao.PasswordChar = '\0';
            txtBoxDuracao.PrefixSuffixText = null;
            txtBoxDuracao.ReadOnly = false;
            txtBoxDuracao.RightToLeft = RightToLeft.No;
            txtBoxDuracao.SelectedText = "";
            txtBoxDuracao.SelectionLength = 0;
            txtBoxDuracao.SelectionStart = 0;
            txtBoxDuracao.ShortcutsEnabled = true;
            txtBoxDuracao.Size = new Size(360, 60);
            txtBoxDuracao.TabIndex = 4;
            txtBoxDuracao.TabStop = false;
            txtBoxDuracao.TextAlign = HorizontalAlignment.Left;
            txtBoxDuracao.TrailingIcon = null;
            txtBoxDuracao.UseSystemPasswordChar = false;
            // 
            // lblLancamento
            // 
            lblLancamento.AutoSize = true;
            lblLancamento.Depth = 0;
            lblLancamento.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblLancamento.Location = new Point(400, 16);
            lblLancamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblLancamento.Name = "lblLancamento";
            lblLancamento.Size = new Size(181, 24);
            lblLancamento.TabIndex = 5;
            lblLancamento.Text = "Data de lançamento";
            // 
            // dtpLancamento
            // 
            dtpLancamento.Font = new Font("Segoe UI", 11F);
            dtpLancamento.Format = DateTimePickerFormat.Short;
            dtpLancamento.Location = new Point(400, 40);
            dtpLancamento.Name = "dtpLancamento";
            dtpLancamento.Size = new Size(230, 32);
            dtpLancamento.TabIndex = 6;
            // 
            // txtBoxArquivo
            // 
            txtBoxArquivo.AnimateReadOnly = false;
            txtBoxArquivo.AutoCompleteMode = AutoCompleteMode.None;
            txtBoxArquivo.AutoCompleteSource = AutoCompleteSource.None;
            txtBoxArquivo.BackgroundImageLayout = ImageLayout.None;
            txtBoxArquivo.CharacterCasing = CharacterCasing.Normal;
            txtBoxArquivo.Depth = 0;
            txtBoxArquivo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBoxArquivo.HideSelection = true;
            txtBoxArquivo.Hint = "Arquivo da música";
            txtBoxArquivo.LeadingIcon = null;
            txtBoxArquivo.Location = new Point(400, 82);
            txtBoxArquivo.MaxLength = 32767;
            txtBoxArquivo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBoxArquivo.Name = "txtBoxArquivo";
            txtBoxArquivo.PasswordChar = '\0';
            txtBoxArquivo.PrefixSuffixText = null;
            txtBoxArquivo.ReadOnly = true;
            txtBoxArquivo.RightToLeft = RightToLeft.No;
            txtBoxArquivo.SelectedText = "";
            txtBoxArquivo.SelectionLength = 0;
            txtBoxArquivo.SelectionStart = 0;
            txtBoxArquivo.ShortcutsEnabled = true;
            txtBoxArquivo.Size = new Size(230, 60);
            txtBoxArquivo.TabIndex = 7;
            txtBoxArquivo.TabStop = false;
            txtBoxArquivo.TextAlign = HorizontalAlignment.Left;
            txtBoxArquivo.TrailingIcon = null;
            txtBoxArquivo.UseSystemPasswordChar = false;
            // 
            // materialBtnProcurarArquivo
            // 
            materialBtnProcurarArquivo.AutoSize = false;
            materialBtnProcurarArquivo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnProcurarArquivo.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnProcurarArquivo.Depth = 0;
            materialBtnProcurarArquivo.HighEmphasis = true;
            materialBtnProcurarArquivo.Icon = null;
            materialBtnProcurarArquivo.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnProcurarArquivo.Location = new Point(640, 89);
            materialBtnProcurarArquivo.Margin = new Padding(6);
            materialBtnProcurarArquivo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnProcurarArquivo.Name = "materialBtnProcurarArquivo";
            materialBtnProcurarArquivo.NoAccentTextColor = Color.Empty;
            materialBtnProcurarArquivo.Size = new Size(120, 36);
            materialBtnProcurarArquivo.TabIndex = 8;
            materialBtnProcurarArquivo.Text = "Procurar";
            materialBtnProcurarArquivo.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnProcurarArquivo.UseAccentColor = false;
            materialBtnProcurarArquivo.UseVisualStyleBackColor = true;
            materialBtnProcurarArquivo.Click += materialBtnProcurarArquivo_Click;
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
            txtBoxCover.Location = new Point(400, 148);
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
            txtBoxCover.Size = new Size(230, 60);
            txtBoxCover.TabIndex = 9;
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
            materialBtnProcurarCover.Location = new Point(640, 155);
            materialBtnProcurarCover.Margin = new Padding(6);
            materialBtnProcurarCover.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnProcurarCover.Name = "materialBtnProcurarCover";
            materialBtnProcurarCover.NoAccentTextColor = Color.Empty;
            materialBtnProcurarCover.Size = new Size(120, 36);
            materialBtnProcurarCover.TabIndex = 10;
            materialBtnProcurarCover.Text = "Procurar";
            materialBtnProcurarCover.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnProcurarCover.UseAccentColor = false;
            materialBtnProcurarCover.UseVisualStyleBackColor = true;
            materialBtnProcurarCover.Click += materialBtnProcurarCover_Click;
            // 
            // lblGeneros
            // 
            lblGeneros.AutoSize = true;
            lblGeneros.Depth = 0;
            lblGeneros.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblGeneros.Location = new Point(790, 16);
            lblGeneros.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblGeneros.Name = "lblGeneros";
            lblGeneros.Size = new Size(76, 24);
            lblGeneros.TabIndex = 11;
            lblGeneros.Text = "Gêneros";
            // 
            // clbGeneros
            // 
            clbGeneros.BorderStyle = BorderStyle.FixedSingle;
            clbGeneros.CheckOnClick = true;
            clbGeneros.Font = new Font("Segoe UI", 10F);
            clbGeneros.FormattingEnabled = true;
            clbGeneros.Location = new Point(790, 42);
            clbGeneros.Name = "clbGeneros";
            clbGeneros.Size = new Size(360, 127);
            clbGeneros.TabIndex = 12;
            // 
            // lblFeatured
            // 
            lblFeatured.AutoSize = true;
            lblFeatured.Depth = 0;
            lblFeatured.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblFeatured.Location = new Point(790, 202);
            lblFeatured.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblFeatured.Name = "lblFeatured";
            lblFeatured.Size = new Size(253, 24);
            lblFeatured.TabIndex = 13;
            lblFeatured.Text = "Artistas participantes (feat.)";
            // 
            // clbFeatured
            // 
            clbFeatured.BorderStyle = BorderStyle.FixedSingle;
            clbFeatured.CheckOnClick = true;
            clbFeatured.Font = new Font("Segoe UI", 10F);
            clbFeatured.FormattingEnabled = true;
            clbFeatured.Location = new Point(790, 228);
            clbFeatured.Name = "clbFeatured";
            clbFeatured.Size = new Size(360, 127);
            clbFeatured.TabIndex = 14;
            // 
            // CadastroMusica
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 640);
            Name = "CadastroMusica";
            Text = "Cadastro de Música";
            tabControlBase.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxNome;
        private ReaLTaiizor.Controls.MaterialComboBox cbArtista;
        private ReaLTaiizor.Controls.MaterialComboBox cbAlbum;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxDuracao;
        private ReaLTaiizor.Controls.MaterialLabel lblLancamento;
        private DateTimePicker dtpLancamento;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxArquivo;
        private ReaLTaiizor.Controls.MaterialButton materialBtnProcurarArquivo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxCover;
        private ReaLTaiizor.Controls.MaterialButton materialBtnProcurarCover;
        private ReaLTaiizor.Controls.MaterialLabel lblGeneros;
        private CheckedListBox clbGeneros;
        private ReaLTaiizor.Controls.MaterialLabel lblFeatured;
        private CheckedListBox clbFeatured;
    }
}
