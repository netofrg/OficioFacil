using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using OficioFacil.Classes; // Certifique-se de que o namespace para sua classe Cartorio está correto

namespace OficioFacil
{
    public partial class BairroCartorioMappingForm : MaterialForm
    {
        private readonly MaterialSkinManager materialSkinManager;
        private List<string> _bairrosUnicos;
        private List<Cartorio> _todosCartorios;

        // Dicionário para armazenar o mapeamento final: Bairro (string) -> Cartorio
        public Dictionary<string, Cartorio> MappedBairros { get; private set; }

        // Dicionário temporário para guardar as ComboBoxes criadas e acessar suas seleções
        private Dictionary<string, MaterialComboBox> _bairroComboBoxes = new Dictionary<string, MaterialComboBox>();

        public BairroCartorioMappingForm(List<string> bairrosUnicos, List<Cartorio> todosCartorios)
        {
            InitializeComponent();

            // Configuração do MaterialSkin (importante para formulários secundários)
            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);

            _bairrosUnicos = bairrosUnicos ?? new List<string>();
            _todosCartorios = todosCartorios ?? new List<Cartorio>();

            MappedBairros = new Dictionary<string, Cartorio>();

            // Chama PopulateMappingControls() após o formulário ser exibido,
            // garantindo que as dimensões dos controles estejam corretas.
            this.Shown += (sender, e) => PopulateMappingControls();
        }

        private void PopulateMappingControls()
        {
            // Limpa o painel antes de adicionar novos controles
            flowLayoutPanelMapping.Controls.Clear();
            _bairroComboBoxes.Clear();

            // Calcula a largura disponível para os controles dentro do FlowLayoutPanel
            // Subtrai as margens laterais para que os controles caibam sem "quebrar"
            int horizontalMargin = 8; // Margem que usaremos para cada lado
            int availableWidth = flowLayoutPanelMapping.ClientSize.Width - (horizontalMargin * 2);

            // Para cada bairro único, cria um Label e um ComboBox
            foreach (var bairro in _bairrosUnicos)
            {
                // Label para o nome do bairro
                var lblBairro = new MaterialLabel();
                lblBairro.Text = bairro.ToUpper(); // Exibir em maiúsculas para destaque
                lblBairro.Depth = 0;
                lblBairro.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
                lblBairro.AutoSize = false; // Definir como false para controlar a largura manualmente
                lblBairro.Width = availableWidth; // Define a largura para preencher o FlowLayoutPanel
                lblBairro.Height = 25; // Altura fixa para a label, pode ajustar
                lblBairro.Margin = new Padding(horizontalMargin, horizontalMargin, horizontalMargin, 0); // Margem para espaçamento (esquerda, cima, direita, baixo)

                // ComboBox para selecionar o cartório
                var cmbCartorio = new MaterialComboBox();

                // *** MUDANÇA AQUI: Definindo DisplayMember = "Text" ***
                cmbCartorio.DisplayMember = "Text"; // Diz à ComboBox para usar a propriedade 'Text' do MaterialListBoxItem
                // FIM DA MUDANÇA

                // Adiciona um placeholder sem um objeto Cartorio associado no Tag
                cmbCartorio.Items.Add(new MaterialListBoxItem("Selecione um Cartório") { Tag = null });
                // Adiciona os cartórios reais, ordenados pelo nome, e armazena o objeto Cartorio no Tag
                foreach (var cartorio in _todosCartorios.OrderBy(c => c.NomeCartorio))
                {
                    cmbCartorio.Items.Add(new MaterialListBoxItem(cartorio.NomeCartorio) { Tag = cartorio });
                }
                cmbCartorio.SelectedIndex = 0; // Seleciona o placeholder por padrão

                cmbCartorio.Width = availableWidth; // Define a largura para preencher o FlowLayoutPanel
                cmbCartorio.Height = 48; // Altura padrão de MaterialComboBox
                cmbCartorio.Hint = $"Cartório para {bairro}";
                cmbCartorio.Margin = new Padding(horizontalMargin, 0, horizontalMargin, horizontalMargin); // Margem para espaçamento

                // Armazena a ComboBox para acesso posterior pelo nome do bairro
                _bairroComboBoxes[bairro] = cmbCartorio;

                // Adiciona os controles ao FlowLayoutPanel
                flowLayoutPanelMapping.Controls.Add(lblBairro);
                flowLayoutPanelMapping.Controls.Add(cmbCartorio);
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            MappedBairros.Clear();
            bool allMapped = true;

            // Percorre todas as ComboBoxes criadas para pegar as seleções
            foreach (var entry in _bairroComboBoxes)
            {
                string bairro = entry.Key;
                MaterialComboBox cmb = entry.Value;

                MaterialListBoxItem selectedItem = cmb.SelectedItem as MaterialListBoxItem;
                Cartorio selectedCartorio = selectedItem?.Tag as Cartorio;

                // Verifica se um cartório válido foi selecionado (ou seja, o Tag não é nulo)
                if (selectedCartorio != null)
                {
                    MappedBairros[bairro] = selectedCartorio;
                }
                else
                {
                    allMapped = false;
                    MessageBox.Show($"Por favor, selecione um cartório para o bairro '{bairro}'.", "Mapeamento Incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break; // Sai do loop para que o usuário possa corrigir
                }
            }

            if (allMapped)
            {
                DialogResult = DialogResult.OK; // Indica sucesso e fecha o formulário
                Close();
            }
            // Se !allMapped, o formulário permanece aberto para correção
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel; // Indica cancelamento e fecha o formulário
            Close();
        }

        // Importante: Libere o formulário do MaterialSkinManager ao fechar
        private void BairroCartorioMappingForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            materialSkinManager.RemoveFormToManage(this);
        }
    }
}