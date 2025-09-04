using MaterialSkin;
using MaterialSkin.Controls;
using OfficeOpenXml; // Certifique-se de que esta biblioteca está instalada via NuGet
using OficioFacil.Classes; // Namespace onde suas classes Endereco, Cartorio, etc., estão localizadas
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Xceed.Document.NET; // Certifique-se de que esta biblioteca está instalada via NuGet
using Xceed.Words.NET; // Certifique-se de que esta biblioteca está instalada via NuGet
using DocX_BorderStyle = Xceed.Document.NET.BorderStyle;

namespace OficioFacil
{
    public partial class Form1 : MaterialForm
    {
        private readonly MaterialSkinManager materialSkinManager;
        List<Endereco> listaEnderecos = new List<Endereco>();
        private const string CartoriosFileName = "cartorios.txt"; // Constante para o nome do arquivo de cartórios
        private const string GlobalOficioCounterFileName = "global_oficio_counter.txt"; // Constante para o arquivo do contador geral

        public Form1()
        {
            InitializeComponent();

            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkin.MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.BlueGrey800,
                Primary.BlueGrey900,
                Primary.BlueGrey500,
                Accent.LightBlue200, // Você pode mudar esta cor para a de sua preferência
                TextShade.WHITE
            );

            // Importante: Defina o contexto de licença para EPPlus (OfficeOpenXml)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Carrega o contador global e o exibe no campo ao iniciar o formulário
            txtGlobalOficioCounterInput.Text = LoadGlobalOficioCounter().ToString();

            lblQuantidadeEnderecos.Text = "Total de Endereços: 0";
            lblQuantidadeBairrosDiferentes.Text = "Bairros Diferentes: 0";
            lblQuantidadeDuplicados.Text = "Endereços Duplicados: 0";

            rbSalvarMultiplosArquivos.Checked = true;
        }

        /// <summary>
        /// Obtém um recurso embutido (como uma imagem) do assembly.
        /// </summary>
        /// <param name="resourceName">O nome completo do recurso (ex: "SeuProjeto.Pasta.NomeDaImagem.png").</param>
        /// <returns>Um array de bytes contendo o recurso, ou null se não for encontrado.</returns>
        private byte[]? GetEmbeddedResource(string resourceName)
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            // AQUI: Ajuste o namespace base do seu projeto se for diferente de "OficioFacil"
            // Ex: Se o namespace raiz for "MeuAplicativo" e a imagem estiver em "MeuAplicativo.img", use "MeuAplicativo.img.logo1.png"
            // Geralmente, é "NomeDoProjeto.NomeDaPasta.NomeDoArquivo"
            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null) return null; // Retorna null se o recurso não for encontrado
                using (var ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    return ms.ToArray();
                }
            }
        }

        private void LimparCampos()
        {
            listaEnderecos.Clear();
            lblQuantidadeEnderecos.Text = "Total de Endereços: 0";
            lblQuantidadeBairrosDiferentes.Text = "Bairros Diferentes: 0";
            lblQuantidadeDuplicados.Text = "Endereços Duplicados: 0";
            dataGridView1.DataSource = null;
        }

        private void btnImportar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel Files|*.xlsx;*.xls";
            ofd.Title = "Selecione o arquivo Excel para importar";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                LimparCampos(); // Limpa a lista e a UI antes de importar novos dados

                FileInfo fileInfo = new FileInfo(ofd.FileName);

                try
                {
                    using (ExcelPackage package = new ExcelPackage(fileInfo))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        if (worksheet == null)
                        {
                            MessageBox.Show("Nenhuma planilha encontrada no arquivo Excel.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int rows = worksheet.Dimension.Rows;

                        for (int i = 2; i <= rows; i++) // Começa da linha 2 para ignorar o cabeçalho
                        {
                            var bairro = worksheet.Cells[i, 1].Text?.Trim();
                            var rua = worksheet.Cells[i, 2].Text?.Trim();
                            var numero = worksheet.Cells[i, 3].Text?.Trim();

                            if (!string.IsNullOrWhiteSpace(rua)) // Garante que a rua não está vazia
                            {
                                listaEnderecos.Add(new Endereco
                                {
                                    Bairro = bairro,
                                    Rua = rua,
                                    Numero = numero
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao ler o arquivo Excel: {ex.Message}\nCertifique-se de que o arquivo não está aberto e o formato está correto.", "Erro de Leitura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Lógica de contagem de duplicados e exibição no DataGridView
                var gruposDeDuplicados = listaEnderecos
                                                .GroupBy(e => e, new EnderecoComparer())
                                                .Where(g => g.Count() > 1)
                                                .ToList();

                int countDuplicados = 0;
                foreach (var grupo in gruposDeDuplicados)
                {
                    countDuplicados += (grupo.Count() - 1); // Conta as ocorrências adicionais (duplicadas)
                }

                lblQuantidadeDuplicados.Text = $"Endereços Duplicados: {countDuplicados}";

                DataTable dt = new DataTable();
                dt.Columns.Add("Bairro");
                dt.Columns.Add("Endereço");
                dt.Columns.Add("Número");

                foreach (var end in listaEnderecos)
                {
                    dt.Rows.Add(end.Bairro, end.Rua, end.Numero);
                }

                if (dataGridView1 != null)
                {
                    dataGridView1.DataSource = dt;
                }

                lblQuantidadeEnderecos.Text = $"Total de Endereços: {listaEnderecos.Count}";

                int bairrosDiferentes = listaEnderecos.Select(e => e.Bairro).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                lblQuantidadeBairrosDiferentes.Text = $"Bairros Diferentes: {bairrosDiferentes}";

                MessageBox.Show("Importado com sucesso!", "Importação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGerenciarCartorios_Click(object sender, EventArgs e)
        {
            // O CartorioForm precisa ser um MaterialForm para que o MaterialSkinManager possa gerenciá-lo
            using (var cartorioForm = new CartorioForm())
            {
                materialSkinManager.AddFormToManage(cartorioForm);
                cartorioForm.ShowDialog();
                materialSkinManager.RemoveFormToManage(cartorioForm);
            }
        }

        /// <summary>
        /// Configura o cabeçalho e o rodapé padrão para um documento DocX.
        /// </summary>
        /// <param name="doc">O documento DocX a ser configurado.</param>
        private void ConfigureDocHeaderAndFooter(DocX doc)
        {
            // Margens em pontos (1 polegada = 72 pontos). Ajustar margens pode ajudar a caber mais.
            doc.MarginLeft = 72; doc.MarginRight = 72; doc.MarginTop = 72; doc.MarginBottom = 72;

            // Configura o cabeçalho
            doc.AddHeaders();
            var header = doc.Headers.Odd;
            var tableHeader = header.InsertTable(1, 3);
            tableHeader.Alignment = Alignment.center;
            // Ajuste as larguras das colunas conforme necessário.
            // Aumentar as larguras se o conteúdo estiver sendo comprimido.
            tableHeader.SetWidths(new float[] { 150f, 350f, 100f });
            // Remove as bordas da tabela do cabeçalho
            tableHeader.SetBorder(TableBorderType.Left, new Border(DocX_BorderStyle.Tcbs_none, 0, 0, Xceed.Drawing.Color.White));
            tableHeader.SetBorder(TableBorderType.Right, new Border(DocX_BorderStyle.Tcbs_none, 0, 0, Xceed.Drawing.Color.White));
            tableHeader.SetBorder(TableBorderType.Top, new Border(DocX_BorderStyle.Tcbs_none, 0, 0, Xceed.Drawing.Color.White));
            tableHeader.SetBorder(TableBorderType.Bottom, new Border(DocX_BorderStyle.Tcbs_none, 0, 0, Xceed.Drawing.Color.White));
            tableHeader.SetBorder(TableBorderType.InsideH, new Border(DocX_BorderStyle.Tcbs_none, 0, 0, Xceed.Drawing.Color.White));
            tableHeader.SetBorder(TableBorderType.InsideV, new Border(DocX_BorderStyle.Tcbs_none, 0, 0, Xceed.Drawing.Color.White));

            // Inserir Logotipos
            var bytesLogo1 = GetEmbeddedResource("OficioFacil.img.logo1.png");
            if (bytesLogo1 != null) { var img1 = doc.AddImage(new MemoryStream(bytesLogo1)); var pic1 = img1.CreatePicture(50, 50); var cell0Paragraph = tableHeader.Rows[0].Cells[0].Paragraphs[0]; cell0Paragraph.AppendPicture(pic1); cell0Paragraph.Alignment = Alignment.left; }
            else { Console.WriteLine("Aviso: logo1.png não encontrado como recurso embutido. Verifique o caminho e o Build Action."); }

            var parHeader = tableHeader.Rows[0].Cells[1].Paragraphs[0];
            parHeader.Append("AUTARQUIA DE URBANIZAÇÃO DO RECIFE").Bold().Font("Arial").FontSize(10).Alignment = Alignment.center;
            parHeader.AppendLine("DIRETORIA DE ASSUNTOS JURÍDICOS").Bold().Font("Arial").FontSize(10).Alignment = Alignment.center;
            parHeader.AppendLine("GERÊNCIA JURÍDICA").Bold().Font("Arial").FontSize(10).Alignment = Alignment.center;

            var bytesLogo2 = GetEmbeddedResource("OficioFacil.img.logo2.png");
            if (bytesLogo2 != null) { var img2 = doc.AddImage(new MemoryStream(bytesLogo2)); var pic2 = img2.CreatePicture(50, 50); var cell2Paragraph = tableHeader.Rows[0].Cells[2].Paragraphs[0]; cell2Paragraph.AppendPicture(pic2); cell2Paragraph.Alignment = Alignment.right; }
            else { Console.WriteLine("Aviso: logo2.png não encontrado como recurso embutido. Verifique o caminho e o Build Action."); }

            // Reduzindo o espaçamento após o cabeçalho, se possível, para ganhar espaço.
            doc.InsertParagraph().SpacingAfter(10); // Reduzido de 20 para 10

            // Configura o rodapé
            doc.AddFooters();
            var footer = doc.Footers.Odd;
            footer.InsertParagraph("AUTARQUIA DE URBANIZAÇÃO DO RECIFE – URB RECIFE – CNPJ: 09.945.742/0001-64")
                          .FontSize(8)
                          .Alignment = Alignment.center;
            footer.InsertParagraph("AVENIDA OLIVEIRA LIMA, Nº 867, BOA VISTA, CEP. 50.050-390 – FONE: 3355-5165 / 5224")
                          .FontSize(8)
                          .Alignment = Alignment.center;
        }

        /// <summary>
        /// Gera o conteúdo de um único ofício em um documento DocX.
        /// Este método constrói o corpo do ofício. O cabeçalho e rodapé são configurados
        /// externamente (para documento único) ou internamente (para múltiplos arquivos).
        /// </summary>
        /// <param name="docToFill">O documento DocX a ser preenchido. Pode ser um novo documento ou o documento único.</param>
        /// <param name="enderecos">A lista de endereços para este ofício (bloco de 10 ou único).</param>
        /// <param name="cartorio">O cartório mapeado para o bairro.</param>
        /// <param name="globalOficioNumber">O número geral do ofício (sequencial para todos os ofícios).</param>
        /// <param name="cartorioOficioNumber">O número do ofício específico para o cartório atual.</param>
        /// <param name="outputDirectory">O diretório de saída (usado apenas para múltiplos arquivos).</param>
        /// <param name="isNewDocument">Indica se um novo DocX deve ser criado e salvo (para múltiplos arquivos).</param>
        /// <param name="isFirstOficioInSingleDoc">NOVO PARÂMETRO: Indica se é o primeiro ofício quando salvando em um único documento.</param>

        private void GenerateOficioContent(DocX docToFill, List<Endereco> enderecos, Cartorio cartorio, int globalOficioNumber, int cartorioOficioNumber, string outputDirectory, bool isNewDocument)
        {
            DocX currentDoc = docToFill;

            if (isNewDocument)
            {
                currentDoc = DocX.Create(new MemoryStream());
                ConfigureDocHeaderAndFooter(currentDoc); // Configura cabeçalho e rodapé para cada novo documento
            }

            var defaultBodyFont = "Times New Roman";
            var defaultBodyFontSize = 13;
            // Usando a data atual formatada para a localidade brasileira (dia de mês de ano)
            string dataFormatada = $"Recife, {DateTime.Now.Day} de {DateTime.Now.ToString("MMMM", new System.Globalization.CultureInfo("pt-BR"))} de {DateTime.Now.Year}";
            string anoAtual = DateTime.Now.Year.ToString();

            // --- INÍCIO DO CONTEÚDO PRINCIPAL DO OFÍCIO ---
            currentDoc.InsertParagraph(dataFormatada)
                .Bold()
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .Alignment = Alignment.right;
            currentDoc.InsertParagraph().SpacingAfter(20); // Reduzido de 30 para 20

            // AQUI: Usando o numero de oficio GERAL (globalOficioNumber)
            currentDoc.InsertParagraph($"Ofício DAJ nº {globalOficioNumber}/{anoAtual}")
                .Bold()
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .SpacingAfter(5); // Reduzido de 10 para 5

            currentDoc.InsertParagraph($"Ao")
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .SpacingAfter(0);

            // AQUI: Usando o numero de oficio POR CARTÓRIO (cartorioOficioNumber)
            currentDoc.InsertParagraph($"Cartório de Registro Geral de Imóvel - {cartorioOficioNumber} Ofício.")
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .SpacingAfter(15); // Reduzido de 20 para 15

            currentDoc.InsertParagraph("Prezada Senhora,")
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .SpacingAfter(15); // Reduzido de 20 para 15

            // Obtém o bairro do primeiro endereço do bloco para usar na introdução
            string bairroDoBloco = enderecos.FirstOrDefault()?.Bairro ?? "Bairro Desconhecido";
            var introParagraph = currentDoc.InsertParagraph();
            introParagraph.Append($"Servimo-nos do presente para solicitar de V.Sa., o especial obséquio quanto à emissão de certidão de inteiro teor, referente aos imóveis, situado no bairro de {bairroDoBloco}, descritos abaixo, nesta cidade do Recife:")
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize);
            introParagraph.Alignment = Alignment.both; // Justifica o texto
            introParagraph.SpacingAfter(5); // Reduzido de 10 para 5

            // Lista os endereços do bloco
            foreach (var endereco in enderecos)
            {
                var enderecoParagraph = currentDoc.InsertParagraph($"{endereco.EnderecoFormatadoSemRotulos}");
                enderecoParagraph.Font(defaultBodyFont)
                                 .FontSize(defaultBodyFontSize)
                                 .Alignment = Alignment.left;
                enderecoParagraph.IndentationBefore = 50f; // Indenta os endereços
                // Removido SpacingAfter aqui para aproximar os itens da lista
            }

            currentDoc.InsertParagraph().SpacingAfter(15); // Espaçamento após a lista de endereços, ajustado de 20 para 15

            var finalidadeParagraph = currentDoc.InsertParagraph("A certidão tem como finalidade de instrução de processo de desapropriação. Sem mais para o momento, renovamos votos de consideração.")
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize);
            finalidadeParagraph.Alignment = Alignment.both; // Justifica o texto
            currentDoc.InsertParagraph().SpacingAfter(40); // Reduzido de 50 para 40

            // Assinatura
            currentDoc.InsertParagraph("ALBERTO NOGUEIRA VIRGINIO FILHO")
                .Bold()
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .Alignment = Alignment.center;

            currentDoc.InsertParagraph("Mat. 50.255-3")
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .Alignment = Alignment.center;

            currentDoc.InsertParagraph("Gerente de Assuntos Jurídicos URB/RECIFE")
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .Alignment = Alignment.center;

            currentDoc.InsertParagraph("alberto.nogueira@recife.pe.gov.br")
                .Font(defaultBodyFont)
                .FontSize(defaultBodyFontSize)
                .Alignment = Alignment.center;

            // Espaçamento antes do novo bloco, ajustado para ser mínimo ou inexistente
            currentDoc.InsertParagraph().SpacingAfter(10); // Colocado para 0 para maximizar espaço

            // --- BLOCO DE TEXTO: ILM. SR(A). MD. OFICIAL (parte inferior esquerda, próximo ao rodapé) ---
            // Consolidando tudo em um único parágrafo para melhor controle de quebra de página
            var ilmSrBlockParagraph = currentDoc.InsertParagraph();
            ilmSrBlockParagraph.Append("Ilm. Sr(a).").Font(defaultBodyFont).FontSize(defaultBodyFontSize);
            ilmSrBlockParagraph.AppendLine(cartorio.NomeMD).Bold().Font(defaultBodyFont).FontSize(defaultBodyFontSize);
            ilmSrBlockParagraph.AppendLine($"MD. Oficial do {cartorio.NomeCartorio}").Font(defaultBodyFont).FontSize(defaultBodyFontSize);
            ilmSrBlockParagraph.AppendLine("NESTA").Font(defaultBodyFont).FontSize(defaultBodyFontSize);
            ilmSrBlockParagraph.Alignment = Alignment.left;

            // ESTES SÃO OS PONTOS MAIS CRÍTICOS PARA MANTER O BLOCO JUNTO
            //ilmSrBlockParagraph.KeepLinesTogether = true; // Mantém todas as linhas deste parágrafo juntas
            //ilmSrBlockParagraph.KeepWithNext = true;     // Tenta manter este parágrafo junto ao próximo (rodapé)

            // Reduzindo o espaçamento final também para dar mais "folga" na página
            currentDoc.InsertParagraph().SpacingAfter(5); // Reduzido de 30 para 5 ou 0, se necessário.
            // --- FIM DO BLOCO ILM. SR(A). ---


            // Lógica de salvamento para múltiplos arquivos
            if (isNewDocument)
            {
                // Sanitize nomes para evitar caracteres inválidos em nomes de arquivo
                string sanitizedCartorioName = string.Join("_", cartorio.NomeCartorio.Split(Path.GetInvalidFileNameChars().Union(new char[] { ' ' }).ToArray()));
                string sanitizedBairro = string.Join("_", bairroDoBloco.Split(Path.GetInvalidFileNameChars().Union(new char[] { ' ' }).ToArray()));

                // Nome do arquivo inclui o número global do ofício, nome do cartório e bairro
                string fileName = $"Oficio_G{globalOficioNumber:D3}_C{cartorioOficioNumber:D3}_{sanitizedCartorioName}_{sanitizedBairro}.docx";
                string outputPath = Path.Combine(outputDirectory, fileName);

                try
                {
                    currentDoc.SaveAs(outputPath);
                }
                catch (Exception ex)
                {
                    // Loga o erro no console e relança para ser capturado pelo chamador
                    Console.WriteLine($"Erro ao salvar o arquivo '{outputPath}': {ex.Message}");
                    throw; // Relança a exceção para ser tratada no método chamador (btnGerarOficios_Click)
                }
                finally
                {
                    currentDoc.Dispose(); // Libera os recursos do documento DocX
                }
            }
            // Para o documento único, o conteúdo é adicionado e o documento será salvo e descartado em btnGerarOficios_Click
        }

        /// <summary>
        /// Carrega o contador geral de ofícios de um arquivo de texto.
        /// </summary>
        /// <returns>O valor do contador, ou 1 se o arquivo não existir ou for inválido.</returns>
        private int LoadGlobalOficioCounter()
        {
            if (File.Exists(GlobalOficioCounterFileName))
            {
                try
                {
                    string content = File.ReadAllText(GlobalOficioCounterFileName);
                    if (int.TryParse(content, out int counter))
                    {
                        return counter;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao carregar o contador geral de ofícios: {ex.Message}", "Erro de Leitura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return 1; // Começa do 1 se o arquivo não existir ou for inválido
        }

        /// <summary>
        /// Salva o contador geral de ofícios em um arquivo de texto.
        /// </summary>
        /// <param name="counter">O valor do contador a ser salvo.</param>
        private void SaveGlobalOficioCounter(int counter)
        {
            try
            {
                File.WriteAllText(GlobalOficioCounterFileName, counter.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar o contador geral de ofícios: {ex.Message}", "Erro de Escrita", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Manipula o clique do botão para atualizar o contador global de ofícios.
        /// </summary>
        private void btnUpdateGlobalCounter_Click(object sender, EventArgs e)
        {
            // Valida e salva o novo valor do contador global digitado pelo usuário
            if (int.TryParse(txtGlobalOficioCounterInput.Text, out int newGlobalCounter) && newGlobalCounter >= 1)
            {
                SaveGlobalOficioCounter(newGlobalCounter);
                MessageBox.Show($"Contador global de ofícios atualizado para {newGlobalCounter}.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Atualiza para garantir que o campo de texto reflita o que foi salvo
                txtGlobalOficioCounterInput.Text = LoadGlobalOficioCounter().ToString();
            }
            else
            {
                MessageBox.Show("Por favor, insira um número inteiro positivo válido para o contador global.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGlobalOficioCounterInput.Focus(); // Coloca o foco de volta no campo de texto
            }
        }

        /// <summary>
        /// Salva a lista de cartórios (incluindo seus LastOficioNumber atualizados) no arquivo.
        /// </summary>
        /// <param name="cartorios">A lista de cartórios a ser salva.</param>
        private void SaveAllCartorios(List<Cartorio> cartorios)
        {
            try
            {
                var lines = cartorios.Select(c => c.ToCsvString()).ToList();
                File.WriteAllLines(CartoriosFileName, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar a lista de cartórios: {ex.Message}", "Erro de Escrita", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Inicia o processo de geração dos ofícios.
        /// </summary>


        private void btnGerarOficios_Click(object sender, EventArgs e)
        {
            if (listaEnderecos.Count == 0)
            {
                MessageBox.Show("Nenhum endereço importado! Por favor, importe um arquivo Excel primeiro.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Carrega os cartórios do arquivo
            List<Cartorio> todosCartorios = new List<Cartorio>();
            if (File.Exists(CartoriosFileName))
            {
                try
                {
                    var lines = File.ReadAllLines(CartoriosFileName);
                    foreach (var line in lines)
                    {
                        var cartorio = Cartorio.FromCsvString(line);
                        if (cartorio != null)
                        {
                            todosCartorios.Add(cartorio);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao carregar a lista de cartórios: {ex.Message}\nVerifique '{CartoriosFileName}'.", "Erro de Leitura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("O arquivo de cadastro de cartórios ('cartorios.txt') não foi encontrado.\nPor favor, cadastre os cartórios usando o botão 'Gerenciar Cartórios'.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!todosCartorios.Any())
            {
                MessageBox.Show("Nenhum cartório cadastrado. Cadastre cartórios antes de gerar ofícios.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Remove endereços duplicados antes de processar para evitar ofícios repetidos para o mesmo endereço
            List<Endereco> enderecosUnicos = listaEnderecos.Distinct(new EnderecoComparer()).ToList();

            if (!enderecosUnicos.Any())
            {
                MessageBox.Show("Nenhum endereço válido encontrado na lista importada para gerar ofícios.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Extrai e ordena os bairros únicos dos endereços importados
            List<string> bairrosUnicosImportados = enderecosUnicos
                                                         .Where(e => !string.IsNullOrEmpty(e.Bairro))
                                                         .Select(e => e.Bairro.Trim())
                                                         .Distinct(StringComparer.OrdinalIgnoreCase)
                                                         .OrderBy(b => b)
                                                         .ToList();

            if (!bairrosUnicosImportados.Any())
            {
                MessageBox.Show("Nenhum bairro encontrado nos endereços do Excel para mapeamento.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Abre o formulário de mapeamento para o usuário associar bairros a cartórios
            Dictionary<string, Cartorio> mapeamentoBairrosCartorios = null;
            using (var mappingForm = new BairroCartorioMappingForm(bairrosUnicosImportados, todosCartorios))
            {
                materialSkinManager.AddFormToManage(mappingForm);
                if (mappingForm.ShowDialog() == DialogResult.OK)
                {
                    mapeamentoBairrosCartorios = mappingForm.MappedBairros;
                }
                else
                {
                    MessageBox.Show("Mapeamento de bairros cancelado. Geração de ofícios abortada.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    materialSkinManager.RemoveFormToManage(mappingForm);
                    return;
                }
                materialSkinManager.RemoveFormToManage(mappingForm);
            }

            if (mapeamentoBairrosCartorios == null || !mapeamentoBairrosCartorios.Any())
            {
                MessageBox.Show("Nenhum mapeamento de bairro para cartório foi definido. Geração de ofícios abortada.", "Erro de Mapeamento", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string outputDirectory = string.Empty;
            string singleFilePath = string.Empty;
            DocX singleDoc = null; // Objeto DocX para o caso de arquivo único
            bool isFirstOficioInSingleDoc = true; // NOVO: Flag para controlar a quebra de página no documento único

            // Carrega o contador geral de ofícios para ESTA sessão de geração.
            // Ele sempre carrega do arquivo, garantindo a continuidade sequencial.
            int currentGlobalOficioNumber = LoadGlobalOficioCounter();

            // Determina o modo de salvamento (múltiplos arquivos ou arquivo único)
            if (rbSalvarMultiplosArquivos.Checked)
            {
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                fbd.Description = "Selecione a pasta onde os ofícios serão salvos.";
                if (fbd.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show("Seleção de pasta cancelada. Geração de ofícios abortada.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                outputDirectory = fbd.SelectedPath;
            }
            else // rbSalvarUnicoArquivo.Checked
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Word Document|*.docx";
                sfd.Title = "Salvar todos os ofícios em um único arquivo";
                sfd.FileName = $"Oficios_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.docx"; // Sugere um nome de arquivo
                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show("Salvamento em arquivo único cancelado. Geração de ofícios abortada.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                singleFilePath = sfd.FileName;
                singleDoc = DocX.Create(singleFilePath);
                // Configura cabeçalho e rodapé UMA VEZ para o documento único
                ConfigureDocHeaderAndFooter(singleDoc);
                // Não há page break aqui, apenas o cabeçalho/rodapé inicial é adicionado.
            }

            List<string> oficiosNaoGerados = new List<string>();

            // Agrupa os endereços únicos por bairro, considerando apenas os bairros que foram mapeados
            var enderecosAgrupadosPorBairroMapeado = enderecosUnicos
                .GroupBy(e => e.Bairro.Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => mapeamentoBairrosCartorios.ContainsKey(g.Key)) // Filtra apenas bairros que foram mapeados
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            // Itera sobre os mapeamentos para garantir que todos os cartórios mapeados sejam processados
            foreach (var entry in mapeamentoBairrosCartorios.OrderBy(e => e.Key)) // Ordena por bairro para uma saída previsível
            {
                string bairroMapeado = entry.Key;
                Cartorio cartorioSelecionado = entry.Value;

                // Tenta obter os endereços para o bairro mapeado. Se não houver, continua para o próximo.
                if (!enderecosAgrupadosPorBairroMapeado.TryGetValue(bairroMapeado, out List<Endereco> enderecosDoBairro))
                {
                    Console.WriteLine($"Aviso: Bairro '{bairroMapeado}' mapeado, mas nenhum endereço encontrado no Excel para ele.");
                    continue;
                }

                // Ordena os endereços dentro do bairro para consistência
                enderecosDoBairro = enderecosDoBairro.OrderBy(e => e.Rua).ThenBy(e => e.Numero).ToList();

                // Pega o LastOficioNumber do cartório ANTES de começar a gerar os ofícios para ele neste bloco
                int currentCartorioOficioNumber = cartorioSelecionado.LastOficioNumber;

                // Processa os endereços em blocos de 10
                for (int i = 0; i < enderecosDoBairro.Count; i += 10)
                {
                    List<Endereco> currentBlockEnderecos = enderecosDoBairro.Skip(i).Take(10).ToList();

                    // Incrementa o contador do cartório A CADA OFÍCIO gerado para ele
                    currentCartorioOficioNumber++;

                    // Incrementa o contador geral A CADA OFÍCIO gerado
                    currentGlobalOficioNumber++;

                    if (rbSalvarMultiplosArquivos.Checked)
                    {
                        try
                        {
                            // Gera e salva um novo documento DocX para cada ofício
                            GenerateOficioContent(null, currentBlockEnderecos, cartorioSelecionado, currentGlobalOficioNumber, currentCartorioOficioNumber, outputDirectory, true);
                        }
                        catch (Exception ex)
                        {
                            oficiosNaoGerados.Add($"Ofício para bairro '{bairroMapeado}' (bloco {i / 10 + 1}, Global: {currentGlobalOficioNumber}) não gerado: {ex.Message}");
                        }
                    }
                    else // Salvar em arquivo único
                    {
                        if (singleDoc == null) continue; // Deve ser inicializado, mas uma verificação de segurança

                        // CORREÇÃO PARA A PÁGINA EM BRANCO INICIAL:
                        // Adiciona quebra de página apenas se NÃO for o primeiro ofício no documento único.
                        // O primeiro ofício já terá o cabeçalho/rodapé configurado.
                        if (!isFirstOficioInSingleDoc)
                        {
                            // Insere um parágrafo vazio e uma quebra de página APÓS ele.
                            // Isso garante que o conteúdo do ofício anterior esteja completo antes da quebra.
                            singleDoc.InsertParagraph().InsertPageBreakAfterSelf();
                        }

                        // Adiciona o conteúdo do ofício ao documento único
                        GenerateOficioContent(singleDoc, currentBlockEnderecos, cartorioSelecionado, currentGlobalOficioNumber, currentCartorioOficioNumber, null, false);

                        // Marca que pelo menos um ofício já foi adicionado ao documento único
                        isFirstOficioInSingleDoc = false;
                    }
                }
                // Salva o novo LastOficioNumber para o cartório após gerar todos os ofícios para ele
                cartorioSelecionado.LastOficioNumber = currentCartorioOficioNumber;
            }

            // --- FINALIZAÇÃO DA GERAÇÃO ---
            // Salva o contador geral DEPOIS que todos os ofícios foram gerados
            SaveGlobalOficioCounter(currentGlobalOficioNumber);
            // Atualiza o campo de texto do contador global na UI após a geração
            txtGlobalOficioCounterInput.Text = LoadGlobalOficioCounter().ToString();

            // Salva os LastOficioNumbers atualizados de todos os cartórios de volta ao arquivo
            SaveAllCartorios(todosCartorios);

            // Mensagem de sucesso ou erro final
            if (rbSalvarUnicoArquivo.Checked && singleDoc != null)
            {
                try
                {
                    singleDoc.Save(); // Salva o documento único
                    MessageBox.Show($"Todos os ofícios foram gerados em um único arquivo:\n{singleFilePath}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao salvar o arquivo único: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    singleDoc.Dispose(); // Libera os recursos do documento único
                }
            }
            else if (rbSalvarMultiplosArquivos.Checked)
            {
                MessageBox.Show($"Todos os ofícios foram gerados na pasta:\n{outputDirectory}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (oficiosNaoGerados.Any())
            {
                string errors = string.Join("\n", oficiosNaoGerados);
                MessageBox.Show($"Alguns ofícios não puderam ser gerados:\n{errors}", "Avisos de Geração", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            LimparCampos(); // Limpa os campos e a lista após a geração bem-sucedida
        }
    }
}