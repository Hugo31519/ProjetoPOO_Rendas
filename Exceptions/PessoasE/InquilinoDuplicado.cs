using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.PessoasE
{
    /// <summary>
    /// Exceção lançada quando se tenta inserir um inquilino duplicado.
    /// </summary>
    public class InquilinoDuplicadoException : Exception
    {
        public InquilinoDuplicadoException()
            : base("Já existe um inquilino com este identificador.")
        {
        }
        public InquilinoDuplicadoException(string mensagem)
            : base(mensagem)
        {
        }
    }
}
