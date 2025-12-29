using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.ImoveisE
{
    /// <summary>
    /// Exceção lançada quando se tenta inserir um imóvel já existente.
    /// </summary>
    public class ImovelDuplicadoException : Exception
    {
        public ImovelDuplicadoException()
            : base("Já existe um imóvel com este identificador.")
        {
        }

        public ImovelDuplicadoException(string mensagem)
            : base(mensagem)
        {
        }
    }
}

