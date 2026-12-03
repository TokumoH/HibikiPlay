namespace HibikiApp.Cadastros
{
    partial class CadastroAlbum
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
            txtBoxCover = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            materialBtnProcurarCover = new ReaLTaiizor.Controls.MaterialButton();
            lblGeneros = new ReaLTaiizor.Controls.MaterialLabel();
            clbGeneros = new CheckedListBox();
            tabControlBase.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtBoxNome);
            tabPageCadastro.Controls.Add(cbArtista);
            tabPageCadastro.Controls.Add(txtBoxCover);
            tabPageCadastro.Controls.Add(materialBtnProcurarCover);
            tabPageCadastro.Controls.Add(lblGeneros);
            tabPageCadastro.Controls.Add(clbGeneros);
            tabPageCadastro.Controls.SetChildIndex(clbGeneros, 0);
            tabPageCadastro.Controls.SetChildIndex(lblGeneros, 0);
            tabPageCadastro.Controls.SetChildIndex(materialBtnProcurarCover, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBoxCover, 0);
            tabPageCadastro.Controls.SetChildIndex(cbArtista, 0);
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
            txtBoxNome.Hint = "Nome do álbum";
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
            // cbArtista
            // 
            cbArtista.AutoResize = false;
            cbArtista.BackColor = Color.FromArgb(255, 255, 255);
            cbArtista.Depth = 0;
            cbArtista.DrawMode = DrawMode.OwnerDrawVariable;
            cbArtista.DropDownHeight = 218;
            cbArtista.DropDownStyle = ComboBoxStyle.DropDownList;
            cbArtista.DropDownWidth = 420;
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
            cbArtista.Size = new Size(420, 60);
            cbArtista.StartIndex = 0;
            cbArtista.TabIndex = 2;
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
            // lblGeneros
            // 
            lblGeneros.AutoSize = true;
            lblGeneros.Depth = 0;
            lblGeneros.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblGeneros.Location = new Point(470, 16);
            lblGeneros.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblGeneros.Name = "lblGeneros";
            lblGeneros.Size = new Size(76, 24);
            lblGeneros.TabIndex = 5;
            lblGeneros.Text = "Gêneros";
            // 
            // clbGeneros
            // 
            clbGeneros.BorderStyle = BorderStyle.FixedSingle;
            clbGeneros.CheckOnClick = true;
            clbGeneros.Font = new Font("Segoe UI", 10F);
            clbGeneros.FormattingEnabled = true;
            clbGeneros.Location = new Point(470, 42);
            clbGeneros.Name = "clbGeneros";
            clbGeneros.Size = new Size(390, 252);
            clbGeneros.TabIndex = 6;
            // 
            // CadastroAlbum
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Name = "CadastroAlbum";
            Text = "Cadastro de Álbum";
            tabControlBase.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxNome;
        private ReaLTaiizor.Controls.MaterialComboBox cbArtista;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxCover;
        private ReaLTaiizor.Controls.MaterialButton materialBtnProcurarCover;
        private ReaLTaiizor.Controls.MaterialLabel lblGeneros;
        private CheckedListBox clbGeneros;
    }
}
