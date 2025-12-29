using Bo_1.Imoveis;
using Bo_1.Pagamentos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace Dados.DadosPagamentos
{
    /// <summary>
    /// Classe responsável pela gestão em memória dos contratos de arrendamento.
    /// </summary>
    public class DadosContratos
    {
        #region Atributos

        /// <summary>
        /// Dicionário que armazena os contratos.
        /// A chave corresponde ao identificador do contrato.
        /// </summary>
        private Dictionary<int, Contrato> contratos;

        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito.
        /// Inicializa o dicionário de contratos.
        /// </summary>
        public DadosContratos()
        {
            contratos = new Dictionary<int, Contrato>();
        }

        #endregion

        #region Métodos Públicos

        /// <summary>
        /// Insere um novo contrato na estrutura de dados.
        /// </summary>
        /// <param name="contrato">Contrato a inserir.</param>
        /// <returns>True se o contrato for inserido com sucesso.</returns>
        /// <exception cref="Exception">
        /// Lançada quando o contrato é nulo ou já existe um contrato com o mesmo ID.
        /// </exception>
        public bool Inserir(Contrato contrato)
        {
            if (contrato == null)
                throw new Exception("O contrato não pode ser nulo.");

            if (contratos.ContainsKey(contrato.Id))
                throw new Exception("Já existe um contrato com este identificador.");

            contratos.Add(contrato.Id, contrato);
            return true;
        }

        /// <summary>
        /// Remove um contrato com base no seu identificador.
        /// </summary>
        /// <param name="id">Identificador do contrato.</param>
        /// <returns>True se o contrato for removido com sucesso.</returns>
        /// <exception cref="Exception">
        /// Lançada quando o contrato não existe.
        /// </exception>
        public bool Remover(int id)
        {
            if (!contratos.ContainsKey(id))
                throw new Exception("Contrato não encontrado.");

            contratos.Remove(id);
            return true;
        }

        /// <summary>
        /// Verifica se existe um contrato com o identificador indicado.
        /// </summary>
        /// <param name="id">Identificador do contrato.</param>
        /// <returns>True se o contrato existir, False caso contrário.</returns>
        public bool Existe(int id)
        {
            return contratos.ContainsKey(id);
        }

        /// <summary>
        ///Guarda os imóveis em ficheiro binário.
        /// </summary>
        /// <param name="ficheiro">Nome do ficheiro</param>
        /// <returns>Retorna true se for bem sucedida</returns>
        /// <exception cref="Exception">Envia uma mensagem se a string estiver vazia</exception>
        public Dictionary<int, Contrato> Listar()
        {
            return contratos;
        }

        /// <summary>
        /// Guarda os contratos em memória num ficheiro binário.
        /// </summary>
        public bool GuardarBin(string ficheiro)
        {
            if (string.IsNullOrEmpty(ficheiro))
                throw new Exception("Nome de ficheiro inválido.");

            using (FileStream fs = new FileStream(ficheiro, FileMode.Create))
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, contratos);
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
                contratos = (Dictionary<int, Contrato>)bf.Deserialize(fs);
            }
            return true;
            
        }
#endregion
    }



}