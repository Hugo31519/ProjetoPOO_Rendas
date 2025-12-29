using Bo_1.Imoveis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace Dados.DadosImoveis
{
    ///<summary>
    /// permite carregar e guardar imoveis a partir de ficheiros de texto
    ///</summary>
    public class DadosImoveis
    {
        #region Atributos 
        ///<summary>
        ///estrutura de dados que armazena imoveis
        ///</summary>
        private Dictionary<int, Imovel> imoveis;
        #endregion

        ///<summary>
        /// Construtor por defeito
        ///</summary>
        #region Construtores
        public DadosImoveis()
        {
            imoveis = new Dictionary<int, Imovel>();
        }

        #endregion




        #region Metodos
        /// <summary>
        /// Adiciona um imovel
        /// </summary>
        /// <param name="imovel">
        /// Variavel do tipo class Imovel
        /// </param>
        /// <returns>
        /// retrona True se o imovel for inserido com sucesso
        /// </returns>
        /// <exception cref="Exception">
        /// lança caso o imovel seja nulo ou ja exista
        /// </exception>
        public bool Inserir(Imovel imovel)
        {
            if (imovel == null)
                throw new Exception("O imovel não pode ser nulo");

            if (imoveis.ContainsKey(imovel.Id))
                throw new Exception("Já existe um imovel com esse ID");

            imoveis.Add(imovel.Id, imovel);
            return true;


        }
        /// <summary>
        /// Remove imoveis do decionario
        /// </summary>
        /// <param name="Id">Numero que indetefica o imovel
        /// </param>
        /// <returns> Retorna true se for removido com sucesso
        /// </returns>
        /// <exception cref="Exception"></exception>
        public bool Remover(int Id)
        {
            if (!imoveis.ContainsKey(Id))
                throw new Exception("Imóvel não encontrado.");

            imoveis.Remove(Id);
            return true;
        }

        /// <summary>
        /// Verifica se um imóvel existe na estrutura de dados.
        /// </summary>
        /// <param name="id">Identificador do imóvel.</param>
        /// <returns>True se o imóvel existir.</returns>
        public bool Existe(int id)
        {
            return imoveis.ContainsKey(id);
        }

        /// <summary>
        /// Devolve a lista de todos os imóveis armazenados.
        /// </summary>
        /// <returns>Lista de imóveis.</returns>
        public List<Imovel> Listar()
        {
            return new List<Imovel>(imoveis.Values);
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
                throw new Exception("Nome do ficheiro inválido.");

            using (FileStream fs = new FileStream(ficheiro, FileMode.Create))
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, imoveis);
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
                imoveis = (Dictionary<int, Imovel>)bf.Deserialize(fs);
            }

            return true;
        }
        #endregion
    }

}
