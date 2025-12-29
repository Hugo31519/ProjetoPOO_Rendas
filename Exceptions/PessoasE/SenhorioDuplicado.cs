using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.PessoasE
{
    public class SenhorioDuplicado
    {
        /// <summary>
        /// Exceção lançada quando se tenta inserir um senhorio duplicado.
        /// </summary>
        public class SenhorioDuplicadoException : Exception
        {
            public SenhorioDuplicadoException()
                : base("Já existe um senhorio com este identificador.")
            {
            }
            public SenhorioDuplicadoException(string mensagem)
           : base(mensagem)
            {
            }
        }
    }
}