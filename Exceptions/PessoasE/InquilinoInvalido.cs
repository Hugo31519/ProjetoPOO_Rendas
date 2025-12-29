using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.pessoasE
{
    /// <summary>
    /// Exceção lançada quando um inquilino possui dados inválidos.
    /// </summary>
    public class InquilinoInvalidoException : Exception
    {
        public InquilinoInvalidoException()
            : base("O inquilino contém dados inválidos.")
        {
        }

        public InquilinoInvalidoException(string mensagem)
            : base(mensagem)
        {
        }
    }
}