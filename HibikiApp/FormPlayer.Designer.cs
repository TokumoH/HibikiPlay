namespace HibikiApp
{
    partial class FormPlayer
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
            cbUsuario = new ReaLTaiizor.Controls.MaterialComboBox();
            lblTocando = new ReaLTaiizor.Controls.MaterialLabel();
            dataGridView1 = new DataGridView();
            flowLayoutBotoes = new FlowLayoutPanel();
            materialBtnParar = new ReaLTaiizor.Controls.MaterialButton();
            materialBtnPausar = new ReaLTaiizor.Controls.MaterialButton();
            materialBtnTocar = new ReaLTaiizor.Controls.MaterialButton();
            pictureBoxMusica = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            flowLayoutBotoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMusica).BeginInit();
            SuspendLayout();
            // 
            // cbUsuario
            // 
            cbUsuario.AutoResize = false;
            cbUsuario.BackColor = Color.FromArgb(255, 255, 255);
            cbUsuario.Depth = 0;
            cbUsuario.DrawMode = DrawMode.OwnerDrawVariable;
            cbUsuario.DropDownHeight = 218;
            cbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cbUsuario.DropDownWidth = 400;
            cbUsuario.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbUsuario.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbUsuario.FormattingEnabled = true;
            cbUsuario.Hint = "Quem está ouvindo";
            cbUsuario.IntegralHeight = false;
            cbUsuario.ItemHeight = 54;
            cbUsuario.Location = new Point(16, 80);
            cbUsuario.MaxDropDownItems = 4;
            cbUsuario.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cbUsuario.Name = "cbUsuario";
            cbUsuario.Size = new Size(400, 60);
            cbUsuario.StartIndex = 0;
            cbUsuario.TabIndex = 0;
            // 
            // lblTocando
            // 
            lblTocando.AutoSize = true;
            lblTocando.Depth = 0;
            lblTocando.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTocando.Location = new Point(124, 179);
            lblTocando.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblTocando.Name = "lblTocando";
            lblTocando.Size = new Size(125, 24);
            lblTocando.TabIndex = 1;
            lblTocando.Text = "Nada tocando";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(238, 238, 238);
            dataGridView1.Location = new Point(16, 234);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(868, 296);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // flowLayoutBotoes
            // 
            flowLayoutBotoes.Controls.Add(materialBtnParar);
            flowLayoutBotoes.Controls.Add(materialBtnPausar);
            flowLayoutBotoes.Controls.Add(materialBtnTocar);
            flowLayoutBotoes.Dock = DockStyle.Bottom;
            flowLayoutBotoes.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutBotoes.Location = new Point(3, 541);
            flowLayoutBotoes.Name = "flowLayoutBotoes";
            flowLayoutBotoes.Padding = new Padding(0, 4, 12, 0);
            flowLayoutBotoes.Size = new Size(894, 56);
            flowLayoutBotoes.TabIndex = 3;
            flowLayoutBotoes.WrapContents = false;
            // 
            // materialBtnParar
            // 
            materialBtnParar.AutoSize = false;
            materialBtnParar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnParar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnParar.Depth = 0;
            materialBtnParar.HighEmphasis = true;
            materialBtnParar.Icon = null;
            materialBtnParar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnParar.Location = new Point(756, 10);
            materialBtnParar.Margin = new Padding(6);
            materialBtnParar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnParar.Name = "materialBtnParar";
            materialBtnParar.NoAccentTextColor = Color.Empty;
            materialBtnParar.Size = new Size(120, 36);
            materialBtnParar.TabIndex = 2;
            materialBtnParar.Text = "Parar";
            materialBtnParar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Outlined;
            materialBtnParar.UseAccentColor = false;
            materialBtnParar.UseVisualStyleBackColor = true;
            materialBtnParar.Click += materialBtnParar_Click;
            // 
            // materialBtnPausar
            // 
            materialBtnPausar.AutoSize = false;
            materialBtnPausar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnPausar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnPausar.Depth = 0;
            materialBtnPausar.HighEmphasis = true;
            materialBtnPausar.Icon = null;
            materialBtnPausar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnPausar.Location = new Point(624, 10);
            materialBtnPausar.Margin = new Padding(6);
            materialBtnPausar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnPausar.Name = "materialBtnPausar";
            materialBtnPausar.NoAccentTextColor = Color.Empty;
            materialBtnPausar.Size = new Size(120, 36);
            materialBtnPausar.TabIndex = 1;
            materialBtnPausar.Text = "Pausar";
            materialBtnPausar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Outlined;
            materialBtnPausar.UseAccentColor = false;
            materialBtnPausar.UseVisualStyleBackColor = true;
            materialBtnPausar.Click += materialBtnPausar_Click;
            // 
            // materialBtnTocar
            // 
            materialBtnTocar.AutoSize = false;
            materialBtnTocar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialBtnTocar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialBtnTocar.Depth = 0;
            materialBtnTocar.HighEmphasis = true;
            materialBtnTocar.Icon = null;
            materialBtnTocar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialBtnTocar.Location = new Point(492, 10);
            materialBtnTocar.Margin = new Padding(6);
            materialBtnTocar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialBtnTocar.Name = "materialBtnTocar";
            materialBtnTocar.NoAccentTextColor = Color.Empty;
            materialBtnTocar.Size = new Size(120, 36);
            materialBtnTocar.TabIndex = 0;
            materialBtnTocar.Text = "Tocar";
            materialBtnTocar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialBtnTocar.UseAccentColor = false;
            materialBtnTocar.UseVisualStyleBackColor = true;
            materialBtnTocar.Click += materialBtnTocar_Click;
            // 
            // pictureBoxMusica
            // 
            pictureBoxMusica.Location = new Point(16, 146);
            pictureBoxMusica.Name = "pictureBoxMusica";
            pictureBoxMusica.Size = new Size(89, 82);
            pictureBoxMusica.TabIndex = 4;
            pictureBoxMusica.TabStop = false;
            // 
            // FormPlayer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(pictureBoxMusica);
            Controls.Add(cbUsuario);
            Controls.Add(lblTocando);
            Controls.Add(dataGridView1);
            Controls.Add(flowLayoutBotoes);
            Name = "FormPlayer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hibiki Player";
            FormClosing += FormPlayer_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            flowLayoutBotoes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxMusica).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cbUsuario;
        private ReaLTaiizor.Controls.MaterialLabel lblTocando;
        private DataGridView dataGridView1;
        private FlowLayoutPanel flowLayoutBotoes;
        private ReaLTaiizor.Controls.MaterialButton materialBtnTocar;
        private ReaLTaiizor.Controls.MaterialButton materialBtnPausar;
        private ReaLTaiizor.Controls.MaterialButton materialBtnParar;
        private PictureBox pictureBoxMusica;
    }
}
