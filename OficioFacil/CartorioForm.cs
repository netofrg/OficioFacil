using MaterialSkin;
using MaterialSkin.Controls;
using OficioFacil.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace OficioFacil
{
    public partial class CartorioForm : MaterialForm
    {
        private readonly MaterialSkinManager materialSkinManager;
        private List<Cartorio> cartorios = new List<Cartorio>();
        private const string CartoriosFileName = "cartorios.txt";

        // Flag para controlar se estamos adicionando um novo cartório ou editando um existente
        private bool isAddingNewCartorioState = true;

        public CartorioForm()
        {
            InitializeComponent();

            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);

            // --- ORDEM DE OPERAÇÕES CORRIGIDA NO CONSTRUTOR ---
            LoadCartorios();       // 1. Carrega os dados para a lista 'cartorios'
            UpdateDataGridView();  // 2. Atualiza a DataGridView com os dados (isso pode disparar SelectionChanged)
            dataGridViewCartorios.ClearSelection(); // 3. **CRUCIAL:** Limpa explicitamente qualquer seleção automática
            ClearFields();         // 4. Limpa os campos de entrada e define o estado do formulário para "Novo"
            // --- FIM DA ORDEM DE OPERAÇÕES CORRIGIDA ---
        }

        private void LoadCartorios()
        {
            cartorios.Clear();
            if (File.Exists(CartoriosFileName))
            {
                var lines = File.ReadAllLines(CartoriosFileName);
                foreach (var line in lines)
                {
                    var cartorio = Cartorio.FromCsvString(line);
                    if (cartorio != null)
                    {
                        cartorios.Add(cartorio);
                    }
                }
            }
        }

        private void SaveCartorios()
        {
            try
            {
                var lines = cartorios.Select(c => c.ToCsvString()).ToList();
                File.WriteAllLines(CartoriosFileName, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar cartórios: {ex.Message}", "Erro de Salvamento", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDataGridView()
        {
            var dt = new DataTable();
            dt.Columns.Add("Nome do Cartório");
            dt.Columns.Add("Oficial/Substituto");
            dt.Columns.Add("Último Ofício"); // Coluna para o contador por cartório

            foreach (var cartorio in cartorios)
            {
                dt.Rows.Add(cartorio.NomeCartorio, cartorio.NomeMD, cartorio.LastOficioNumber);
            }
            dataGridViewCartorios.DataSource = dt;

            dataGridViewCartorios.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            if (dataGridViewCartorios.Columns.Count > 0)
            {
                dataGridViewCartorios.Columns[dataGridViewCartorios.ColumnCount - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        // Limpa os campos e redefine o formulário para o estado "Novo Cartório"
        private void ClearFields()
        {
            txtNomeCartorio.Text = string.Empty;
            txtNomeMD.Text = string.Empty;
            txtLastOficioNumber.Text = "1"; // Valor padrão para novo cartório
            txtNomeCartorio.ReadOnly = false; // Permite editar o nome para um novo cartório
            btnAcaoPrincipal.Text = "Novo"; // Texto do botão para "Novo"
            btnExcluirCartorio.Enabled = false; // Desabilita excluir por padrão
            isAddingNewCartorioState = true; // Define o estado como "adicionando novo"

            txtNomeCartorio.Focus();
        }

        // Evento de clique para o botão "Novo" ou "Editar"
        private void btnAcaoPrincipal_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeCartorio.Text))
            {
                MessageBox.Show("O nome do cartório não pode ser vazio.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomeCartorio.Focus();
                return;
            }

            // Validação para o campo LastOficioNumber
            if (!int.TryParse(txtLastOficioNumber.Text, out int lastOficioNum) || lastOficioNum < 1)
            {
                MessageBox.Show("O número do último ofício deve ser um número inteiro positivo.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastOficioNumber.Focus();
                return;
            }

            if (isAddingNewCartorioState) // Se o estado atual é "Novo"
            {
                // Verifica se já existe um cartório com o mesmo nome ao adicionar um novo
                if (cartorios.Any(c => c.NomeCartorio.Equals(txtNomeCartorio.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Já existe um cartório com este nome. Por favor, use um nome diferente.", "Erro de Duplicação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNomeCartorio.Focus();
                    return;
                }

                var newCartorio = new Cartorio
                {
                    NomeCartorio = txtNomeCartorio.Text.Trim(),
                    NomeMD = txtNomeMD.Text.Trim(),
                    Bairros = new List<string>(), // Bairros é uma lista vazia por padrão para esta tela
                    LastOficioNumber = lastOficioNum // Atribui o valor do campo ao novo cartório
                };
                cartorios.Add(newCartorio);
                MessageBox.Show("Novo cartório adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else // Se o estado atual é "Editar"
            {
                // No modo edição, o nome do cartório não é editável (ReadOnly = true),
                // então podemos usar o texto do campo como o identificador.
                var cartorioToUpdate = cartorios.FirstOrDefault(c => c.NomeCartorio.Equals(txtNomeCartorio.Text.Trim(), StringComparison.OrdinalIgnoreCase));

                if (cartorioToUpdate != null)
                {
                    cartorioToUpdate.NomeMD = txtNomeMD.Text.Trim();
                    cartorioToUpdate.LastOficioNumber = lastOficioNum; // Atualiza o valor do campo para o cartório existente
                    MessageBox.Show("Cartório atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Não foi possível encontrar o cartório para atualizar. Por favor, selecione um cartório válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            SaveCartorios();
            LoadCartorios(); // Recarrega para garantir que a lista está atualizada
            UpdateDataGridView(); // Atualiza a DataGridView
            dataGridViewCartorios.ClearSelection(); // Limpa a seleção após a atualização
            ClearFields(); // Reseta o formulário para o estado "Novo" após salvar/atualizar
        }

        private void btnExcluirCartorio_Click(object sender, EventArgs e)
        {
            if (dataGridViewCartorios.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewCartorios.SelectedRows[0];
                string nomeCartorioToDelete = selectedRow.Cells["Nome do Cartório"].Value.ToString();

                var cartorioToRemove = cartorios.FirstOrDefault(c => c.NomeCartorio.Equals(nomeCartorioToDelete, StringComparison.OrdinalIgnoreCase));

                if (cartorioToRemove != null)
                {
                    if (MessageBox.Show($"Tem certeza que deseja excluir o cartório '{nomeCartorioToDelete}'?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        cartorios.Remove(cartorioToRemove);
                        SaveCartorios();
                        LoadCartorios();
                        UpdateDataGridView();
                        dataGridViewCartorios.ClearSelection(); // Limpa a seleção após a exclusão
                        ClearFields(); // Reseta o formulário para o estado "Novo" após exclusão
                        MessageBox.Show("Cartório excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecione um cartório para excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Evento disparado quando a seleção da DataGridView muda
        private void dataGridViewCartorios_SelectionChanged(object sender, EventArgs e)
        {
            // Se não há seleção ou não há linhas, reseta para "Novo"
            if (dataGridViewCartorios.Rows.Count == 0 || dataGridViewCartorios.SelectedRows.Count == 0)
            {
                // Evita chamar ClearFields() recursivamente se já estiver no estado "Novo"
                if (!isAddingNewCartorioState)
                {
                    ClearFields();
                }
                return;
            }

            // Uma linha FOI selecionada: muda para o estado "Editar"
            isAddingNewCartorioState = false; // Estamos editando um cartório existente
            btnAcaoPrincipal.Text = "Editar"; // Muda o texto do botão para "Editar"
            btnExcluirCartorio.Enabled = true; // Habilita o botão Excluir

            var selectedRow = dataGridViewCartorios.SelectedRows[0];
            txtNomeCartorio.Text = selectedRow.Cells["Nome do Cartório"].Value.ToString();
            txtNomeMD.Text = selectedRow.Cells["Oficial/Substituto"].Value.ToString();
            txtLastOficioNumber.Text = selectedRow.Cells["Último Ofício"].Value.ToString(); // Preenche o campo com o valor do contador

            txtNomeCartorio.ReadOnly = true; // Impede a edição do nome do cartório existente
        }

        private void CartorioForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            materialSkinManager.RemoveFormToManage(this);
        }

        private void CartorioForm_Load(object sender, EventArgs e)
        {
            // A lógica de inicialização (LoadCartorios, UpdateDataGridView, ClearFields)
            // já é chamada no construtor, então não é necessária aqui.
        }
    }
}