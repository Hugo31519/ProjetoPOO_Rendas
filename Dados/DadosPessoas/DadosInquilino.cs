using Bo_1.Pessoas;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace Dados.DadosPessoas
{
    /// <summary>
    /// Classe responsável pela gestão em memória dos inquilinos.
    /// Utiliza um dicionário indexado pelo identificador do inquilino.
    /// </summary>
    public class DadosInquilinos
    {
        #region Atributos

        /// <summary>
        /// Estrutura de dados que armazena os inquilinos.
        /// A chave corresponde ao ID do inquilino.
        /// </summary>
        private Dictionary<int, Inquilino> inquilinos;

        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito.
        /// Inicializa o dicionário de inquilinos.
        /// </summary>
        public DadosInquilinos()
        {
            inquilinos = new Dictionary<int, Inquilino>();
        }

        #endregion

        #region Métodos Públicos

        /// <summary>
        /// Insere um novo inquilino na estrutura de dados.
        /// </summary>
        /// <param name="inquilino">Objeto inquilino a inserir.</param>
        /// <returns>True se o inquilino for inserido com sucesso.</returns>
        /// <exception cref="Exception">
        /// Lançada quando o inquilino é nulo ou já existe um inquilino com o mesmo ID.
        /// </exception>
        public bool Inserir(Inquilino inquilino)
        {
            if (inquilino == null)
                throw new Exception("O inquilino não pode ser nulo.");

            if (inquilinos.ContainsKey(inquilino.Id))
                throw new Exception("Já existe um inquilino com este identificador.");

            inquilinos.Add(inquilino.Id, inquilino);
            return true;
        }

        /// <summary>
        /// Remove um inquilino com base no seu identificador.
        /// </summary>
        /// <param name="id">Identificador do inquilino.</param>
        /// <returns>True se o inquilino for removido com sucesso.</returns>
        /// <exception cref="Exception">
        /// Lançada quando o inquilino não existe.
        /// </exception>
        public bool Remover(int id)
        {
            if (!inquilinos.ContainsKey(id))
                throw new Exception("Inquilino não encontrado.");

            inquilinos.Remove(id);
            return true;
        }

        /// <summary>
        /// Verifica se existe um inquilino com o identificador indicado.
        /// </summary>
        /// <param name="id">Identificador do inquilino.</param>
        /// <returns>True se o inquilino existir, False caso contrário.</returns>
        public bool Existe(int id)
        {
            return inquilinos.ContainsKey(id);
        }

        /// <summary>
        /// Devolve o dicionário completo de inquilinos.
        /// </summary>
        /// <returns>Dicionário de inquilinos indexado por ID.</returns>
        public Dictionary<int, Inquilino> Listar()
        {
            return inquilinos;
        }

        /// <summary>
        ///Guarda os imóveis em ficheiro binário.
        /// </summary>
        /// <param name="ficheiro">Nome do ficheiro</param>
        /// <returns>Retorna true se for bem sucedida</returns>
        /// <exception cref="Exception">Envia uma mensagem se a string estiver vazia</exception>
        public bool GuardarBin(string ficheiro)
        {
            if (string.IsNullOrEmpty(ficheiro))
                throw new Exception("Nome de ficheiro inválido.");

            using (FileStream fs = new FileStream(ficheiro, FileMode.Create))
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, inquilinos);
            }

            return true;
        }

        /// <summary>
        /// Le um ficheiro bin
        /// </summary>
        /// <param name="ficheiro">Nome do ficheiro</param>
        /// <returns>Retorna true se correr tudo bem</returns>
        /// <exception cref="Exception">Envia uma msenagem se o ficheiro estiver vazio ou nulo</exception>
        public bool LerBin(string ficheiro)
        {
            if (!File.Exists(ficheiro))
                throw new Exception("O ficheiro não existe.");

            using (FileStream fs = new FileStream(ficheiro, FileMode.Open))
            {
                BinaryFormatter bf = new BinaryFormatter();
                inquilinos = (Dictionary<int, Inquilino>)bf.Deserialize(fs);
            }

            return true;
        }

        #endregion
    }
}