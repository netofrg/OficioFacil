namespace OficioFacil
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnImportar = new MaterialSkin.Controls.MaterialButton();
            dataGridView1 = new DataGridView();
            lblQuantidadeEnderecos = new MaterialSkin.Controls.MaterialLabel();
            lblQuantidadeBairrosDiferentes = new MaterialSkin.Controls.MaterialLabel();
            lblQuantidadeDuplicados = new MaterialSkin.Controls.MaterialLabel();
            btnGerarOficios = new MaterialSkin.Controls.MaterialButton();
            btnGerenciarCartorios = new MaterialSkin.Controls.MaterialButton();
            rbSalvarMultiplosArquivos = new MaterialSkin.Controls.MaterialRadioButton();
            rbSalvarUnicoArquivo = new MaterialSkin.Controls.MaterialRadioButton();
            txtGlobalOficioCounterInput = new MaterialSkin.Controls.MaterialTextBox();
            btnUpdateGlobalCounter = new MaterialSkin.Controls.MaterialButton();
            lblGlobalCounter = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnImportar
            // 
            btnImportar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnImportar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnImportar.Depth = 0;
            btnImportar.HighEmphasis = true;
            btnImportar.Icon = null;
            btnImportar.Location = new Point(12, 70);
            btnImportar.Margin = new Padding(4, 6, 4, 6);
            btnImportar.MouseState = MaterialSkin.MouseState.HOVER;
            btnImportar.Name = "btnImportar";
            btnImportar.NoAccentTextColor = Color.Empty;
            btnImportar.Size = new Size(95, 36);
            btnImportar.TabIndex = 0;
            btnImportar.Text = "Importar";
            btnImportar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnImportar.UseAccentColor = false;
            btnImportar.UseVisualStyleBackColor = true;
            btnImportar.Click += btnImportar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 160);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(776, 250);
            dataGridView1.TabIndex = 1;
            // 
            // lblQuantidadeEnderecos
            // 
            lblQuantidadeEnderecos.AutoSize = true;
            lblQuantidadeEnderecos.Depth = 0;
            lblQuantidadeEnderecos.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblQuantidadeEnderecos.ForeColor = Color.FromArgb(222, 0, 0, 0);
            lblQuantidadeEnderecos.Location = new Point(12, 420);
            lblQuantidadeEnderecos.MouseState = MaterialSkin.MouseState.HOVER;
            lblQuantidadeEnderecos.Name = "lblQuantidadeEnderecos";
            lblQuantidadeEnderecos.Size = new Size(153, 19);
            lblQuantidadeEnderecos.TabIndex = 2;
            lblQuantidadeEnderecos.Text = "Total de Endereços: 0";
            // 
            // lblQuantidadeBairrosDiferentes
            // 
            lblQuantidadeBairrosDiferentes.AutoSize = true;
            lblQuantidadeBairrosDiferentes.Depth = 0;
            lblQuantidadeBairrosDiferentes.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblQuantidadeBairrosDiferentes.ForeColor = Color.FromArgb(222, 0, 0, 0);
            lblQuantidadeBairrosDiferentes.Location = new Point(12, 450);
            lblQuantidadeBairrosDiferentes.MouseState = MaterialSkin.MouseState.HOVER;
            lblQuantidadeBairrosDiferentes.Name = "lblQuantidadeBairrosDiferentes";
            lblQuantidadeBairrosDiferentes.Size = new Size(144, 19);
            lblQuantidadeBairrosDiferentes.TabIndex = 3;
            lblQuantidadeBairrosDiferentes.Text = "Bairros Diferentes: 0";
            // 
            // lblQuantidadeDuplicados
            // 
            lblQuantidadeDuplicados.AutoSize = true;
            lblQuantidadeDuplicados.Depth = 0;
            lblQuantidadeDuplicados.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblQuantidadeDuplicados.ForeColor = Color.FromArgb(222, 0, 0, 0);
            lblQuantidadeDuplicados.Location = new Point(12, 480);
            lblQuantidadeDuplicados.MouseState = MaterialSkin.MouseState.HOVER;
            lblQuantidadeDuplicados.Name = "lblQuantidadeDuplicados";
            lblQuantidadeDuplicados.Size = new Size(175, 19);
            lblQuantidadeDuplicados.TabIndex = 4;
            lblQuantidadeDuplicados.Text = "Endereços Duplicados: 0";
            // 
            // btnGerarOficios
            // 
            btnGerarOficios.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnGerarOficios.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnGerarOficios.Depth = 0;
            btnGerarOficios.HighEmphasis = true;
            btnGerarOficios.Icon = null;
            btnGerarOficios.Location = new Point(669, 500);
            btnGerarOficios.Margin = new Padding(4, 6, 4, 6);
            btnGerarOficios.MouseState = MaterialSkin.MouseState.HOVER;
            btnGerarOficios.Name = "btnGerarOficios";
            btnGerarOficios.NoAccentTextColor = Color.Empty;
            btnGerarOficios.Size = new Size(127, 36);
            btnGerarOficios.TabIndex = 5;
            btnGerarOficios.Text = "Gerar Ofícios";
            btnGerarOficios.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnGerarOficios.UseAccentColor = false;
            btnGerarOficios.UseVisualStyleBackColor = true;
            btnGerarOficios.Click += btnGerarOficios_Click;
            // 
            // btnGerenciarCartorios
            // 
            btnGerenciarCartorios.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnGerenciarCartorios.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnGerenciarCartorios.Depth = 0;
            btnGerenciarCartorios.HighEmphasis = true;
            btnGerenciarCartorios.Icon = null;
            btnGerenciarCartorios.Location = new Point(121, 70);
            btnGerenciarCartorios.Margin = new Padding(4, 6, 4, 6);
            btnGerenciarCartorios.MouseState = MaterialSkin.MouseState.HOVER;
            btnGerenciarCartorios.Name = "btnGerenciarCartorios";
            btnGerenciarCartorios.NoAccentTextColor = Color.Empty;
            btnGerenciarCartorios.Size = new Size(184, 36);
            btnGerenciarCartorios.TabIndex = 6;
            btnGerenciarCartorios.Text = "Gerenciar Cartórios";
            btnGerenciarCartorios.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnGerenciarCartorios.UseAccentColor = false;
            btnGerenciarCartorios.UseVisualStyleBackColor = true;
            btnGerenciarCartorios.Click += btnGerenciarCartorios_Click;
            // 
            // rbSalvarMultiplosArquivos
            // 
            rbSalvarMultiplosArquivos.AutoSize = true;
            rbSalvarMultiplosArquivos.Depth = 0;
            rbSalvarMultiplosArquivos.Location = new Point(12, 500);
            rbSalvarMultiplosArquivos.Margin = new Padding(0);
            rbSalvarMultiplosArquivos.MouseLocation = new Point(-1, -1);
            rbSalvarMultiplosArquivos.MouseState = MaterialSkin.MouseState.HOVER;
            rbSalvarMultiplosArquivos.Name = "rbSalvarMultiplosArquivos";
            rbSalvarMultiplosArquivos.Ripple = true;
            rbSalvarMultiplosArquivos.Size = new Size(242, 37);
            rbSalvarMultiplosArquivos.TabIndex = 7;
            rbSalvarMultiplosArquivos.TabStop = true;
            rbSalvarMultiplosArquivos.Text = "Salvar em Múltiplos Arquivos";
            rbSalvarMultiplosArquivos.UseVisualStyleBackColor = true;
            // 
            // rbSalvarUnicoArquivo
            // 
            rbSalvarUnicoArquivo.AutoSize = true;
            rbSalvarUnicoArquivo.Depth = 0;
            rbSalvarUnicoArquivo.Location = new Point(12, 530);
            rbSalvarUnicoArquivo.Margin = new Padding(0);
            rbSalvarUnicoArquivo.MouseLocation = new Point(-1, -1);
            rbSalvarUnicoArquivo.MouseState = MaterialSkin.MouseState.HOVER;
            rbSalvarUnicoArquivo.Name = "rbSalvarUnicoArquivo";
            rbSalvarUnicoArquivo.Ripple = true;
            rbSalvarUnicoArquivo.Size = new Size(208, 37);
            rbSalvarUnicoArquivo.TabIndex = 8;
            rbSalvarUnicoArquivo.TabStop = true;
            rbSalvarUnicoArquivo.Text = "Salvar em Único Arquivo";
            rbSalvarUnicoArquivo.UseVisualStyleBackColor = true;
            // 
            // txtGlobalOficioCounterInput
            // 
            txtGlobalOficioCounterInput.AnimateReadOnly = false;
            txtGlobalOficioCounterInput.BorderStyle = BorderStyle.None;
            txtGlobalOficioCounterInput.Depth = 0;
            txtGlobalOficioCounterInput.Font = new Font("Microsoft Sans Serif", 12F);
            txtGlobalOficioCounterInput.LeadingIcon = null;
            txtGlobalOficioCounterInput.Location = new Point(580, 70);
            txtGlobalOficioCounterInput.MaxLength = 50;
            txtGlobalOficioCounterInput.MouseState = MaterialSkin.MouseState.OUT;
            txtGlobalOficioCounterInput.Multiline = false;
            txtGlobalOficioCounterInput.Name = "txtGlobalOficioCounterInput";
            txtGlobalOficioCounterInput.Size = new Size(100, 50);
            txtGlobalOficioCounterInput.TabIndex = 10;
            txtGlobalOficioCounterInput.Text = "1";
            txtGlobalOficioCounterInput.TrailingIcon = null;
            // 
            // btnUpdateGlobalCounter
            // 
            btnUpdateGlobalCounter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnUpdateGlobalCounter.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnUpdateGlobalCounter.Depth = 0;
            btnUpdateGlobalCounter.HighEmphasis = true;
            btnUpdateGlobalCounter.Icon = null;
            btnUpdateGlobalCounter.Location = new Point(688, 70);
            btnUpdateGlobalCounter.Margin = new Padding(4, 6, 4, 6);
            btnUpdateGlobalCounter.MouseState = MaterialSkin.MouseState.HOVER;
            btnUpdateGlobalCounter.Name = "btnUpdateGlobalCounter";
            btnUpdateGlobalCounter.NoAccentTextColor = Color.Empty;
            btnUpdateGlobalCounter.Size = new Size(99, 36);
            btnUpdateGlobalCounter.TabIndex = 11;
            btnUpdateGlobalCounter.Text = "Atualizar";
            btnUpdateGlobalCounter.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnUpdateGlobalCounter.UseAccentColor = false;
            btnUpdateGlobalCounter.UseVisualStyleBackColor = true;
            btnUpdateGlobalCounter.Click += btnUpdateGlobalCounter_Click;
            // 
            // lblGlobalCounter
            // 
            lblGlobalCounter.AutoSize = true;
            lblGlobalCounter.Depth = 0;
            lblGlobalCounter.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblGlobalCounter.ForeColor = Color.FromArgb(222, 0, 0, 0);
            lblGlobalCounter.Location = new Point(400, 75);
            lblGlobalCounter.MouseState = MaterialSkin.MouseState.HOVER;
            lblGlobalCounter.Name = "lblGlobalCounter";
            lblGlobalCounter.Size = new Size(147, 19);
            lblGlobalCounter.TabIndex = 9;
            lblGlobalCounter.Text = "Último Ofício Global:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 580);
            Controls.Add(btnUpdateGlobalCounter);
            Controls.Add(txtGlobalOficioCounterInput);
            Controls.Add(lblGlobalCounter);
            Controls.Add(rbSalvarUnicoArquivo);
            Controls.Add(rbSalvarMultiplosArquivos);
            Controls.Add(btnGerenciarCartorios);
            Controls.Add(btnGerarOficios);
            Controls.Add(lblQuantidadeDuplicados);
            Controls.Add(lblQuantidadeBairrosDiferentes);
            Controls.Add(lblQuantidadeEnderecos);
            Controls.Add(dataGridView1);
            Controls.Add(btnImportar);
            Name = "Form1";
            Text = "Ofício Fácil";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaterialSkin.Controls.MaterialButton btnImportar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private MaterialSkin.Controls.MaterialLabel lblQuantidadeEnderecos;
        private MaterialSkin.Controls.MaterialLabel lblQuantidadeBairrosDiferentes;
        private MaterialSkin.Controls.MaterialLabel lblQuantidadeDuplicados;
        private MaterialSkin.Controls.MaterialButton btnGerarOficios;
        private MaterialSkin.Controls.MaterialButton btnGerenciarCartorios;
        private MaterialSkin.Controls.MaterialRadioButton rbSalvarMultiplosArquivos;
        private MaterialSkin.Controls.MaterialRadioButton rbSalvarUnicoArquivo;
        private MaterialSkin.Controls.MaterialTextBox txtGlobalOficioCounterInput;
        private MaterialSkin.Controls.MaterialButton btnUpdateGlobalCounter;
        private MaterialSkin.Controls.MaterialLabel lblGlobalCounter;
    }
}