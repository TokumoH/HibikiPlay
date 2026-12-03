namespace HibikiApp.Base
{
    partial class CadastroBase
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tabControlBase = new ReaLTaiizor.Controls.MaterialTabControl();
            tabPageCadastro = new TabPage();
            txtBoxId = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            flowLayoutCadastro = new FlowLayoutPanel();
            materialBtnSalvar = new ReaLTaiizor.Controls.MaterialButton();
            materialBtnCancelar = new ReaLTaiizor.Controls.MaterialButton();
            tabPageConsulta = new TabPage();
            dataGridView1 = new DataGridView();
            flowLayoutConsulta = new FlowLayoutPanel();
            materialBtnNovo = new ReaLTaiizor.Controls.MaterialButton();
            materialBtnEditar = new ReaLTaiizor.Controls.MaterialButton();
            materialBtnExcluir = new ReaLTaiizor.Controls.MaterialButton();
            tabSelector = new ReaLTaiizor.Controls.MaterialTabSelector();
            tabControlBase.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            flowLayoutCadastro.SuspendLayout();
            tabPageConsulta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            flowLayoutConsulta.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlBase
            // 
            tabControlBase.Controls.Add(tabPageCadastro);
            tabControlBase.Controls.Add(tabPageConsulta);
            tabControlBase.Depth = 0;
            tabControlBase.Dock = DockStyle.Fill;
            tabControlBase.Location = new Point(3, 126);
            tabControlBase.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            tabControlBase.Multiline = true;
            tabControlBase.Name = "tabControlBase";
            tabControlBase.SelectedIndex = 0;
            tabControlBase.Size = new Size(894, 431);
            tabControlBase.TabIndex = 1;
            tabControlBase.SelectedIndexChanged += tabControlBase_SelectedIndexChanged;
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtBoxId);
            tabPageCadastro.Controls.Add(flowLayoutCadastro);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Name = "tabPageCadastro";
            tabPageCadastro.Padding = new Padding(12);
            tabPageCadastro.Size = new Size(886, 398);
            tabPageCadastro.TabIndex = 0;
            tabPageCadastro.Text = "Cadastro";
            tabPageCadastro.UseVisualStyleBackColor = true;
            // 
            // txtBoxId
            // 
            txtBoxId.AnimateReadOnly = false;
            txtBoxId.AutoCompleteMode = AutoCompleteMode.None;
            txtBoxId.AutoCompleteSource = AutoCompleteSource.None;
            txtBoxId.BackgroundImageLayout = ImageLayout.None;
            txtBoxId.CharacterCasing = CharacterCasing.Normal;
            txtBoxId.Depth = 0;
            txtBoxId.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBoxId.HideSelection = true;
            txtBoxId.Hint = "Id";
            txtBoxId.LeadingIcon = null;
            txtBoxId.Location = new Point(16, 16);
            txtBoxId.MaxLength = 32767;
            txtBoxId.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBoxId.Name = "txtBoxId";
            txtBoxId.PasswordChar = '\0';
            txtBoxId.PrefixSuffixText = null;
            txtBoxId.ReadOnly = true;
            txtBoxId.RightToLeft = RightToLeft.No;
            txtBoxId.SelectedText = "";
            txtBoxId.SelectionLength = 0;
            txtBoxId.SelectionStart = 0;
            txtBoxId.ShortcutsEnabled = true;
            txtBoxId.Size = new Size(120, 60);
            txtBoxId.TabIndex = 0;
            txtBoxId.TabStop = false;
            txtBoxId.TextAlign = HorizontalAlignment.Left;
            txtBoxId.TrailingIcon = null;
            txtBoxId.UseSystemPasswordChar = false;
            // 
            // flowLayoutCadastro
            // 
            flowLayoutCadastro.Controls.Add(materialBtnSalvar);
            flowLayoutCadastro.Controls.Add(materialBtnCancelar);
            flowLayoutCadastro.Dock = DockStyle.Bottom;
            flowLayoutCadastro.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutCadastro.Location = new Point(12, 334);
            flowLayoutCadastro.Name = "flowLayoutCadastro";
            flowLayoutCadastro.Padding = new Padding(0, 4, 4, 0);
            flowLayoutCadastro.Size = new Size(862, 52);
            flowLayoutCadastro.TabIndex = 1;
            flowLayoutCadastro.WrapContents = false;
            // 
            // materialBtnSalvar
            // 
            materialBtnSalvar.AutoSize = false;
            materialBtnSalvar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnSalvar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnSalvar.Depth = 0;
            materialBtnSalvar.HighEmphasis = true;
            materialBtnSalvar.Icon = null;
            materialBtnSalvar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnSalvar.Location = new Point(732, 10);
            materialBtnSalvar.Margin = new Padding(6);
            materialBtnSalvar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnSalvar.Name = "materialBtnSalvar";
            materialBtnSalvar.NoAccentTextColor = Color.Empty;
            materialBtnSalvar.Size = new Size(120, 36);
            materialBtnSalvar.TabIndex = 0;
            materialBtnSalvar.Text = "Salvar";
            materialBtnSalvar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnSalvar.UseAccentColor = false;
            materialBtnSalvar.UseVisualStyleBackColor = true;
            materialBtnSalvar.Click += materialBtnSalvar_Click;
            // 
            // materialBtnCancelar
            // 
            materialBtnCancelar.AutoSize = false;
            materialBtnCancelar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnCancelar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnCancelar.Depth = 0;
            materialBtnCancelar.HighEmphasis = true;
            materialBtnCancelar.Icon = null;
            materialBtnCancelar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnCancelar.Location = new Point(600, 10);
            materialBtnCancelar.Margin = new Padding(6);
            materialBtnCancelar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnCancelar.Name = "materialBtnCancelar";
            materialBtnCancelar.NoAccentTextColor = Color.Empty;
            materialBtnCancelar.Size = new Size(120, 36);
            materialBtnCancelar.TabIndex = 1;
            materialBtnCancelar.Text = "Cancelar";
            materialBtnCancelar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnCancelar.UseAccentColor = false;
            materialBtnCancelar.UseVisualStyleBackColor = true;
            materialBtnCancelar.Click += materialBtnCancelar_Click;
            // 
            // tabPageConsulta
            // 
            tabPageConsulta.Controls.Add(dataGridView1);
            tabPageConsulta.Controls.Add(flowLayoutConsulta);
            tabPageConsulta.Location = new Point(4, 29);
            tabPageConsulta.Name = "tabPageConsulta";
            tabPageConsulta.Padding = new Padding(12);
            tabPageConsulta.Size = new Size(886, 398);
            tabPageConsulta.TabIndex = 1;
            tabPageConsulta.Text = "Consulta";
            tabPageConsulta.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(237, 231, 246);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(69, 39, 160);
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(237, 231, 246);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(69, 39, 160);
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 51, 51);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(209, 196, 233);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(238, 238, 238);
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(862, 322);
            dataGridView1.TabIndex = 0;
            // 
            // flowLayoutConsulta
            // 
            flowLayoutConsulta.Controls.Add(materialBtnNovo);
            flowLayoutConsulta.Controls.Add(materialBtnEditar);
            flowLayoutConsulta.Controls.Add(materialBtnExcluir);
            flowLayoutConsulta.Dock = DockStyle.Bottom;
            flowLayoutConsulta.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutConsulta.Location = new Point(12, 334);
            flowLayoutConsulta.Name = "flowLayoutConsulta";
            flowLayoutConsulta.Padding = new Padding(0, 4, 4, 0);
            flowLayoutConsulta.Size = new Size(862, 52);
            flowLayoutConsulta.TabIndex = 1;
            flowLayoutConsulta.WrapContents = false;
            // 
            // materialBtnNovo
            // 
            materialBtnNovo.AutoSize = false;
            materialBtnNovo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnNovo.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnNovo.Depth = 0;
            materialBtnNovo.HighEmphasis = true;
            materialBtnNovo.Icon = null;
            materialBtnNovo.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnNovo.Location = new Point(732, 10);
            materialBtnNovo.Margin = new Padding(6);
            materialBtnNovo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnNovo.Name = "materialBtnNovo";
            materialBtnNovo.NoAccentTextColor = Color.Empty;
            materialBtnNovo.Size = new Size(120, 36);
            materialBtnNovo.TabIndex = 0;
            materialBtnNovo.Text = "Novo";
            materialBtnNovo.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnNovo.UseAccentColor = false;
            materialBtnNovo.UseVisualStyleBackColor = true;
            materialBtnNovo.Click += materialBtnNovo_Click;
            // 
            // materialBtnEditar
            // 
            materialBtnEditar.AutoSize = false;
            materialBtnEditar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnEditar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnEditar.Depth = 0;
            materialBtnEditar.HighEmphasis = true;
            materialBtnEditar.Icon = null;
            materialBtnEditar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnEditar.Location = new Point(600, 10);
            materialBtnEditar.Margin = new Padding(6);
            materialBtnEditar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnEditar.Name = "materialBtnEditar";
            materialBtnEditar.NoAccentTextColor = Color.Empty;
            materialBtnEditar.Size = new Size(120, 36);
            materialBtnEditar.TabIndex = 1;
            materialBtnEditar.Text = "Editar";
            materialBtnEditar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnEditar.UseAccentColor = false;
            materialBtnEditar.UseVisualStyleBackColor = true;
            materialBtnEditar.Click += materialBtnEditar_Click;
            // 
            // materialBtnExcluir
            // 
            materialBtnExcluir.AutoSize = false;
            materialBtnExcluir.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnExcluir.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnExcluir.Depth = 0;
            materialBtnExcluir.HighEmphasis = true;
            materialBtnExcluir.Icon = null;
            materialBtnExcluir.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnExcluir.Location = new Point(468, 10);
            materialBtnExcluir.Margin = new Padding(6);
            materialBtnExcluir.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnExcluir.Name = "materialBtnExcluir";
            materialBtnExcluir.NoAccentTextColor = Color.Empty;
            materialBtnExcluir.Size = new Size(120, 36);
            materialBtnExcluir.TabIndex = 2;
            materialBtnExcluir.Text = "Excluir";
            materialBtnExcluir.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnExcluir.UseAccentColor = false;
            materialBtnExcluir.UseVisualStyleBackColor = true;
            materialBtnExcluir.Click += materialBtnExcluir_Click;
            // 
            // tabSelector
            // 
            tabSelector.BaseTabControl = tabControlBase;
            tabSelector.CharacterCasing = ReaLTaiizor.Controls.MaterialTabSelector.CustomCharacterCasing.Normal;
            tabSelector.Depth = 0;
            tabSelector.Dock = DockStyle.Top;
            tabSelector.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            tabSelector.HeadAlignment = ReaLTaiizor.Controls.MaterialTabSelector.Alignment.Left;
            tabSelector.Location = new Point(3, 78);
            tabSelector.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            tabSelector.Name = "tabSelector";
            tabSelector.Size = new Size(894, 48);
            tabSelector.TabIndex = 2;
            tabSelector.Text = "materialTabSelector1";
            // 
            // CadastroBase
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Controls.Add(tabControlBase);
            Controls.Add(tabSelector);
            Name = "CadastroBase";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CadastroBase";
            tabControlBase.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            flowLayoutCadastro.ResumeLayout(false);
            tabPageConsulta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            flowLayoutConsulta.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        protected ReaLTaiizor.Controls.MaterialTabControl tabControlBase;
        protected TabPage tabPageCadastro;
        protected TabPage tabPageConsulta;
        protected ReaLTaiizor.Controls.MaterialTabSelector tabSelector;
        protected ReaLTaiizor.Controls.MaterialTextBoxEdit txtBoxId;
        protected FlowLayoutPanel flowLayoutCadastro;
        protected ReaLTaiizor.Controls.MaterialButton materialBtnSalvar;
        protected ReaLTaiizor.Controls.MaterialButton materialBtnCancelar;
        protected DataGridView dataGridView1;
        protected FlowLayoutPanel flowLayoutConsulta;
        protected ReaLTaiizor.Controls.MaterialButton materialBtnNovo;
        protected ReaLTaiizor.Controls.MaterialButton materialBtnEditar;
        protected ReaLTaiizor.Controls.MaterialButton materialBtnExcluir;
    }
}
