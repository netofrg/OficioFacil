namespace OficioFacil
{
    partial class CartorioForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.txtNomeCartorio = new MaterialSkin.Controls.MaterialTextBox2();
            this.materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            this.txtNomeMD = new MaterialSkin.Controls.MaterialTextBox2();
            this.materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            this.txtLastOficioNumber = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnAcaoPrincipal = new MaterialSkin.Controls.MaterialButton(); // NOVO/EDITAR
            this.btnExcluirCartorio = new MaterialSkin.Controls.MaterialButton();
            this.dataGridViewCartorios = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCartorios)).BeginInit();
            this.SuspendLayout();
            //
            // materialLabel1
            //
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel1.Location = new System.Drawing.Point(12, 75);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(120, 19);
            this.materialLabel1.TabIndex = 0;
            this.materialLabel1.Text = "Nome do Cartório:";
            //
            // txtNomeCartorio
            //
            this.txtNomeCartorio.AnimateReadOnly = false;
            this.txtNomeCartorio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtNomeCartorio.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtNomeCartorio.Depth = 0;
            this.txtNomeCartorio.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNomeCartorio.HideSelection = true;
            this.txtNomeCartorio.Hint = "Nome do Cartório";
            this.txtNomeCartorio.LeadingIcon = null;
            this.txtNomeCartorio.Location = new System.Drawing.Point(12, 97);
            this.txtNomeCartorio.MaxLength = 32767;
            this.txtNomeCartorio.MouseState = MaterialSkin.MouseState.OUT;
            this.txtNomeCartorio.Name = "txtNomeCartorio";
            this.txtNomeCartorio.PasswordChar = '\0';
            this.txtNomeCartorio.PrefixSuffixText = null;
            this.txtNomeCartorio.ReadOnly = false; // Permitir edição para novos
            this.txtNomeCartorio.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtNomeCartorio.SelectedText = "";
            this.txtNomeCartorio.SelectionLength = 0;
            this.txtNomeCartorio.SelectionStart = 0;
            this.txtNomeCartorio.ShortcutsEnabled = true;
            this.txtNomeCartorio.Size = new System.Drawing.Size(300, 48);
            this.txtNomeCartorio.TabIndex = 1;
            this.txtNomeCartorio.TabStop = false;
            this.txtNomeCartorio.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNomeCartorio.TrailingIcon = null;
            this.txtNomeCartorio.UseSystemPasswordChar = false;
            //
            // materialLabel2
            //
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Depth = 0;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel2.Location = new System.Drawing.Point(12, 158);
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(125, 19);
            this.materialLabel2.TabIndex = 2;
            this.materialLabel2.Text = "Nome do Oficial(a):";
            //
            // txtNomeMD
            //
            this.txtNomeMD.AnimateReadOnly = false;
            this.txtNomeMD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtNomeMD.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtNomeMD.Depth = 0;
            this.txtNomeMD.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNomeMD.HideSelection = true;
            this.txtNomeMD.Hint = "Nome do Oficial(a) ou Substituto(a)";
            this.txtNomeMD.LeadingIcon = null;
            this.txtNomeMD.Location = new System.Drawing.Point(12, 180);
            this.txtNomeMD.MaxLength = 32767;
            this.txtNomeMD.MouseState = MaterialSkin.MouseState.OUT;
            this.txtNomeMD.Name = "txtNomeMD";
            this.txtNomeMD.PasswordChar = '\0';
            this.txtNomeMD.PrefixSuffixText = null;
            this.txtNomeMD.ReadOnly = false;
            this.txtNomeMD.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtNomeMD.SelectedText = "";
            this.txtNomeMD.SelectionLength = 0;
            this.txtNomeMD.SelectionStart = 0;
            this.txtNomeMD.ShortcutsEnabled = true;
            this.txtNomeMD.Size = new System.Drawing.Size(300, 48);
            this.txtNomeMD.TabIndex = 3;
            this.txtNomeMD.TabStop = false;
            this.txtNomeMD.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNomeMD.TrailingIcon = null;
            this.txtNomeMD.UseSystemPasswordChar = false;
            //
            // materialLabel4
            //
            this.materialLabel4.AutoSize = true;
            this.materialLabel4.Depth = 0;
            this.materialLabel4.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel4.Location = new System.Drawing.Point(12, 241);
            this.materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel4.Name = "materialLabel4";
            this.materialLabel4.Size = new System.Drawing.Size(189, 19);
            this.materialLabel4.TabIndex = 4;
            this.materialLabel4.Text = "Último Nº de Ofício Gerado:";
            //
            // txtLastOficioNumber
            //
            this.txtLastOficioNumber.AnimateReadOnly = false;
            this.txtLastOficioNumber.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtLastOficioNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtLastOficioNumber.Depth = 0;
            this.txtLastOficioNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtLastOficioNumber.HideSelection = true;
            this.txtLastOficioNumber.Hint = "Número do último ofício";
            this.txtLastOficioNumber.LeadingIcon = null;
            this.txtLastOficioNumber.Location = new System.Drawing.Point(12, 263);
            this.txtLastOficioNumber.MaxLength = 32767;
            this.txtLastOficioNumber.MouseState = MaterialSkin.MouseState.OUT;
            this.txtLastOficioNumber.Name = "txtLastOficioNumber";
            this.txtLastOficioNumber.PasswordChar = '\0';
            this.txtLastOficioNumber.PrefixSuffixText = null;
            this.txtLastOficioNumber.ReadOnly = false;
            this.txtLastOficioNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtLastOficioNumber.SelectedText = "";
            this.txtLastOficioNumber.SelectionLength = 0;
            this.txtLastOficioNumber.SelectionStart = 0;
            this.txtLastOficioNumber.ShortcutsEnabled = true;
            this.txtLastOficioNumber.Size = new System.Drawing.Size(100, 48);
            this.txtLastOficioNumber.TabIndex = 5;
            this.txtLastOficioNumber.TabStop = false;
            this.txtLastOficioNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtLastOficioNumber.TrailingIcon = null;
            this.txtLastOficioNumber.UseSystemPasswordChar = false;
            //
            // btnAcaoPrincipal
            //
            this.btnAcaoPrincipal.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAcaoPrincipal.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAcaoPrincipal.Depth = 0;
            this.btnAcaoPrincipal.HighEmphasis = true;
            this.btnAcaoPrincipal.Icon = null;
            this.btnAcaoPrincipal.Location = new System.Drawing.Point(12, 330); // Posição ajustada
            this.btnAcaoPrincipal.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAcaoPrincipal.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAcaoPrincipal.Name = "btnAcaoPrincipal";
            this.btnAcaoPrincipal.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAcaoPrincipal.Size = new System.Drawing.Size(64, 36); // Tamanho inicial (será ajustado pelo texto)
            this.btnAcaoPrincipal.TabIndex = 6;
            this.btnAcaoPrincipal.Text = "Novo"; // Texto inicial
            this.btnAcaoPrincipal.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAcaoPrincipal.UseAccentColor = false;
            this.btnAcaoPrincipal.UseVisualStyleBackColor = true;
            this.btnAcaoPrincipal.Click += new System.EventHandler(this.btnAcaoPrincipal_Click); // Evento combinado
            //
            // btnExcluirCartorio
            //
            this.btnExcluirCartorio.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExcluirCartorio.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnExcluirCartorio.Depth = 0;
            this.btnExcluirCartorio.HighEmphasis = true;
            this.btnExcluirCartorio.Icon = null;
            this.btnExcluirCartorio.Location = new System.Drawing.Point(149, 330); // Posição ajustada
            this.btnExcluirCartorio.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnExcluirCartorio.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnExcluirCartorio.Name = "btnExcluirCartorio";
            this.btnExcluirCartorio.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnExcluirCartorio.Size = new System.Drawing.Size(76, 36);
            this.btnExcluirCartorio.TabIndex = 7;
            this.btnExcluirCartorio.Text = "Excluir";
            this.btnExcluirCartorio.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnExcluirCartorio.UseAccentColor = false;
            this.btnExcluirCartorio.UseVisualStyleBackColor = true;
            this.btnExcluirCartorio.Click += new System.EventHandler(this.btnExcluirCartorio_Click);
            //
            // dataGridViewCartorios
            //
            this.dataGridViewCartorios.AllowUserToAddRows = false;
            this.dataGridViewCartorios.AllowUserToDeleteRows = false;
            this.dataGridViewCartorios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCartorios.Location = new System.Drawing.Point(330, 75);
            this.dataGridViewCartorios.MultiSelect = false;
            this.dataGridViewCartorios.Name = "dataGridViewCartorios";
            this.dataGridViewCartorios.ReadOnly = true;
            this.dataGridViewCartorios.RowHeadersVisible = false;
            this.dataGridViewCartorios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewCartorios.Size = new System.Drawing.Size(458, 371);
            this.dataGridViewCartorios.TabIndex = 8; // Novo TabIndex
            this.dataGridViewCartorios.SelectionChanged += new System.EventHandler(this.dataGridViewCartorios_SelectionChanged);
            //
            // CartorioForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.dataGridViewCartorios);
            this.Controls.Add(this.btnExcluirCartorio);
            this.Controls.Add(this.btnAcaoPrincipal); // Adiciona o novo botão
            this.Controls.Add(this.txtLastOficioNumber);
            this.Controls.Add(this.materialLabel4);
            this.Controls.Add(this.txtNomeMD);
            this.Controls.Add(this.materialLabel2);
            this.Controls.Add(this.txtNomeCartorio);
            this.Controls.Add(this.materialLabel1);
            this.Name = "CartorioForm";
            this.Text = "Gerenciar Cartórios";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CartorioForm_FormClosed);
            this.Load += new System.EventHandler(this.CartorioForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCartorios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialTextBox2 txtNomeCartorio;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialTextBox2 txtNomeMD;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private MaterialSkin.Controls.MaterialTextBox2 txtLastOficioNumber;
        private MaterialSkin.Controls.MaterialButton btnAcaoPrincipal; // NOVO
        private MaterialSkin.Controls.MaterialButton btnExcluirCartorio;
        private System.Windows.Forms.DataGridView dataGridViewCartorios;
    }
}