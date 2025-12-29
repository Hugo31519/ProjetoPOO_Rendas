using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.ContratoE
{
    /// <summary>
    /// Exceção lançada quando um contrato possui dados inválidos.
    /// </summary>
    public class ContratoInvalidoException : Exception
    {
        public ContratoInvalidoException()
            : base("O contrato contém dados inválidos.")
        {
        }

        public ContratoInvalidoException(string mensagem)
            : base(mensagem)
        {
        }
    }
}
