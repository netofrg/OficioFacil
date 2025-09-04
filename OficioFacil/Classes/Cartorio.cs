using System.Collections.Generic;
using System.Linq;
using System; // Adicionado para StringSplitOptions

namespace OficioFacil.Classes
{
    public class Cartorio
    {
        public string NomeCartorio { get; set; }
        public string NomeMD { get; set; } // Nome do Oficial/Substituto (agora o "responsável")
        public List<string> Bairros { get; set; } = new List<string>(); // Bairros mapeados
        public int LastOficioNumber { get; set; } // Contador de ofícios para este cartório

        public Cartorio() { }

        // Construtor para facilitar a criação de novos cartórios
        public Cartorio(string nomeCartorio, string nomeMD)
        {
            NomeCartorio = nomeCartorio;
            NomeMD = nomeMD;
            LastOficioNumber = 1; // Inicia o contador em 1 por padrão
        }

        // Método para converter o objeto Cartorio em uma string CSV
        public string ToCsvString()
        {
            // Funcao auxiliar para escapar strings com aspas e vírgulas
            Func<string, string> EscapeCsvField = (field) =>
            {
                if (field == null) return string.Empty;
                // Se o campo contiver vírgula ou aspas, envolva-o em aspas duplas e escape aspas internas com ""
                if (field.Contains(",") || field.Contains("\"") || field.Contains(";") || field.Contains("\n") || field.Contains("\r"))
                {
                    return $"\"{field.Replace("\"", "\"\"")}\"";
                }
                return field;
            };

            string escapedNomeCartorio = EscapeCsvField(NomeCartorio);
            string escapedNomeMD = EscapeCsvField(NomeMD);

            // Une os bairros com ponto e vírgula. Se um bairro tiver ';', ele deve ser escapado também.
            // A melhor prática é escapar cada item individualmente se ele contiver o separador.
            string bairrosCsv = string.Join(";", Bairros.Select(EscapeCsvField));

            // Ordem: NomeCartorio, NomeMD, LastOficioNumber, Bairros
            return $"{escapedNomeCartorio},{escapedNomeMD},{LastOficioNumber},{bairrosCsv}";
        }

        // Método estático para criar um objeto Cartorio a partir de uma string CSV
        public static Cartorio FromCsvString(string csvLine)
        {
            if (string.IsNullOrWhiteSpace(csvLine))
            {
                return null;
            }

            List<string> parts = new List<string>();
            bool inQuote = false;
            int start = 0;

            for (int i = 0; i < csvLine.Length; i++)
            {
                if (csvLine[i] == '"')
                {
                    inQuote = !inQuote;
                }
                else if (csvLine[i] == ',' && !inQuote)
                {
                    parts.Add(csvLine.Substring(start, i - start).Trim());
                    start = i + 1;
                }
            }
            parts.Add(csvLine.Substring(start).Trim()); // Adiciona a última parte

            // Remover aspas de escape e desescapar aspas internas
            for (int i = 0; i < parts.Count; i++)
            {
                if (parts[i].StartsWith("\"") && parts[i].EndsWith("\""))
                {
                    parts[i] = parts[i].Substring(1, parts[i].Length - 2).Replace("\"\"", "\"");
                }
            }

            // Ordem esperada: NomeCartorio, NomeMD, LastOficioNumber, BairrosCsv
            if (parts.Count >= 3) // Mínimo de 3 partes: NomeCartorio, NomeMD, LastOficioNumber
            {
                int lastOficioNumber = 1; // Padrão se não conseguir converter
                if (!int.TryParse(parts[2], out lastOficioNumber))
                {
                    // Opcional: logar um erro ou aviso se a conversão falhar
                    Console.WriteLine($"Aviso: Não foi possível converter '{parts[2]}' para LastOficioNumber. Usando 1.");
                }

                var cartorio = new Cartorio
                {
                    NomeCartorio = parts[0],
                    NomeMD = parts[1],
                    LastOficioNumber = lastOficioNumber
                };

                // Trata a lista de bairros se existir
                if (parts.Count > 3 && !string.IsNullOrWhiteSpace(parts[3]))
                {
                    // Divide por ';' e, para cada parte, remove aspas de escape e desescapa aspas internas
                    cartorio.Bairros = parts[3].Split(';', StringSplitOptions.RemoveEmptyEntries)
                                             .Select(b => b.StartsWith("\"") && b.EndsWith("\"") ? b.Substring(1, b.Length - 2).Replace("\"\"", "\"") : b.Trim())
                                             .ToList();
                }

                return cartorio;
            }
            return null; // Linha CSV inválida ou incompleta
        }

        public override string ToString()
        {
            return NomeCartorio;
        }
    }
}