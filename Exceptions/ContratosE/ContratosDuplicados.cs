using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.ContratosE
{
    /// <summary>
    /// Exceção lançada quando se tenta inserir um contrato duplicado.
    /// </summary>
    public class ContratoDuplicadoException : Exception
    {
        public ContratoDuplicadoException()
            : base("Já existe um contrato com este identificador.")
        {
        }
    }
}