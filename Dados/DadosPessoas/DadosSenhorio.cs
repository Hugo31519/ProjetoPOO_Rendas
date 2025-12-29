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
    /// Gestão em memória dos senhorios.
    /// </summary>
    public class DadosSenhorios
    {
        #region Atributos
        /// <summary>
        /// Cria um dicionario para os senhorios
        /// </summary>
        private Dictionary<int, Senhorio> senhorios;
        #endregion

        #region Construtores
        /// <summary>
        /// Cria um construtor por defeito
        /// </summary>
        public DadosSenhorios()
        {
            senhorios = new Dictionary<int, Senhorio>();
        }
        #endregion

        #region Metodos
        /// <summary>
        /// adiciona senhorios ao dicionário
        /// </summary>
        /// <param name="senhorio">Variavel do tipo classe Senhorio</param> 
        /// <returns>Retorna verdadeiro caso o senhorio tenha sido adicionado com sucesso</returns> 
        /// <exception cref="Exception">Lanca uma execao caso o senhorio seja nulo ou ja exista um id do mesmo</exception> 
        public bool Inserir(Senhorio senhorio)
        {
            if (senhorio == null)
                throw new Exception("O senhorio não pode ser nulo.");

            if (senhorios.ContainsKey(senhorio.Id))
                throw new Exception("Já existe um senhorio com este ID.");

            senhorios.Add(senhorio.Id, senhorio);
            return true;
        }
        /// <summary>
        /// Remove um senhorio do dicionario
        /// </summary>
        /// <param name="id">Variavel int que indentefica cada senhorio</param> 
        /// <returns>Retorna true caso remova com sucesso</returns> 
        /// <exception cref="Exception">Lanca uma execao caso nao seja encontrado o Id</exception> 
        public bool Remover(int id)
        {
            if (!senhorios.ContainsKey(id))
                throw new Exception("Senhorio não encontrado.");

            senhorios.Remove(id);
            return true;
        }
        /// <summary>
        /// Verifica se já existe um senhorio com um determinado Id
        /// </summary>
        /// <param name="id">Variavel que indentefica um senhorio</param> 
        /// <returns>Retornaa verdadeiro se o imovel existir </returns>cRetorna 
        public bool Existe(int id)
        {
            return senhorios.ContainsKey(id);
        }
        /// <summary>
        /// Retorna uma a listagem de todos os senhorios no dicionario
        /// </summary>
        /// <returns>Retorna uma a listagem de todos os senhorios no dicionario</returns>
        public Dictionary<int, Senhorio> Listar()
        {
            return senhorios;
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
                bf.Serialize(fs, senhorios);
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
                senhorios = (Dictionary<int, Senhorio>)bf.Deserialize(fs);
            }

            return true;
        }

        #endregion
    }
}
