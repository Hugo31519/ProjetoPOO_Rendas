using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.PessoasE
{
    /// <summary>
    /// Exceção lançada quando um senhorio possui dados inválidos.
    /// </summary>
    public class SenhorioInvalidoException : Exception
    {
        public SenhorioInvalidoException()
            : base("O senhorio contém dados inválidos.")
        {
        }

        public SenhorioInvalidoException(string mensagem)
            : base(mensagem)
        {
        }
    }
}