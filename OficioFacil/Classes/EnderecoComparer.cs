using OficioFacil.Classes;
using System.Collections.Generic;

namespace OficioFacil
{
    public class EnderecoComparer : IEqualityComparer<Endereco>
    {
        public bool Equals(Endereco x, Endereco y)
        {
            // Se ambos forem nulos, são iguais.
            if (ReferenceEquals(x, y)) return true;

            // Se um for nulo e o outro não, não são iguais.
            if (ReferenceEquals(x, null) || ReferenceEquals(y, null)) return false;

            // Compara Rua e Numero (ignorando maiúsculas/minúsculas e espaços extras)
            return x.Rua.Trim().Equals(y.Rua.Trim(), System.StringComparison.OrdinalIgnoreCase) &&
                   x.Numero.Trim().Equals(y.Numero.Trim(), System.StringComparison.OrdinalIgnoreCase);
        }

        public int GetHashCode(Endereco obj)
        {
            // Retorna um código hash baseado na Rua e no Numero.
            // É crucial que, se Equals retornar true para dois objetos, GetHashCode retorne o mesmo valor.
            if (obj == null) return 0;

            unchecked // Permite estouro de int sem lançar exceção
            {
                int hash = 17; // Um número primo inicial
                hash = hash * 23 + (obj.Rua != null ? obj.Rua.Trim().ToLower().GetHashCode() : 0);
                hash = hash * 23 + (obj.Numero != null ? obj.Numero.Trim().ToLower().GetHashCode() : 0);
                return hash;
            }
        }
    }
}