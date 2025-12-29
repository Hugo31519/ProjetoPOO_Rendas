using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.ContratosE
{
    /// <summary>
    /// Exceção lançada quando o imóvel não se encontra disponível.
    /// </summary>
    public class ImovelIndisponivelException : Exception
    {
        public ImovelIndisponivelException()
            : base("O imóvel não se encontra disponível para arrendamento.")
        {
        }
    }
}
