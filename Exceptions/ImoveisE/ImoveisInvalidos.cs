using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.ImovelE
{
    /// <summary>
    /// Exceção lançada quando um imóvel possui dados inválidos.
    /// </summary>
    public class ImovelInvalidoException : Exception
    {
        /// <summary>
        /// Construtor por defeito.
        /// </summary>
        public ImovelInvalidoException()
            : base("O imóvel contém dados inválidos.")
        {
        }

        /// <summary>
        /// Construtor com mensagem personalizada.
        /// </summary>
        public ImovelInvalidoException(string mensagem)
            : base(mensagem)
        {
        }
    }
}
