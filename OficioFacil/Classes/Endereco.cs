using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficioFacil.Classes
{
    public class Endereco
    {
        public string Bairro { get; set; }
        public string Rua { get; set; }
        public string Numero { get; set; }

        public string EnderecoFormatadoCompleto // Usado para o DataGridView
        {
            get { return $"Bairro: {Bairro}, Endereço: {Rua}, Número: {Numero}"; }
        }

        public string EnderecoFormatadoSemRotulos // Nova propriedade para o Word (sem "Endereço:", "Número:")
        {
            get { return $"{Rua}, {Numero}"; } // Apenas os dados, separados por vírgula
        }
    }
    }
