using Bo_1.Imoveis;
using Dados.DadosImoveis;
using Exceptions.ImoveisE;
using Exceptions.ImovelE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Regras.RegrasImoveis
{
    /// <summary>
    /// Classe responsável pelas regras de negócio e fachada
    /// para a gestão de imóveis.
    /// </summary>
    public class RegrasImoveis
    {
        #region Atributos

        /// <summary>
        /// Referência para a camada de dados dos imóveis.
        /// </summary>
        private DadosImoveis dadosImoveis;

        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito.
        /// Inicializa a camada de dados dos imóveis.
        /// </summary>
        public RegrasImoveis()
        {
            dadosImoveis = new DadosImoveis();
        }

        #endregion

        #region Métodos de Negócio

        /// <summary>
        /// Adiciona um imóvel após validação das regras de negócio.
        /// </summary>
        /// <param name="imovel">Imóvel a adicionar.</param>
        /// <returns>True se o imóvel for inserido com sucesso.</returns>
        /// <exception cref="ImovelInvalidoException">
        /// Lançada quando o imóvel possui dados inválidos.
        /// </exception>
        /// <exception cref="ImovelDuplicadoException">
        /// Lançada quando já existe um imóvel com o mesmo identificador.
        /// </exception>
        public bool AdicionarImovel(Imovel imovel)
        {
            if (imovel == null)
                throw new ImovelInvalidoException("O imóvel não pode ser nulo.");

            if (string.IsNullOrWhiteSpace(imovel.Descricao))
                throw new ImovelInvalidoException("A descrição do imóvel é obrigatória.");

            if (dadosImoveis.Existe(imovel.Id))
                throw new ImovelDuplicadoException();

            return dadosImoveis.Inserir(imovel);
        }

        /// <summary>
        /// Remove um imóvel com base no seu identificador.
        /// </summary>
        /// <param name="id">Identificador do imóvel.</param>
        /// <returns>True se o imóvel for removido com sucesso.</returns>
        /// <exception cref="ImovelInexistenteException">
        /// Lançada quando o imóvel não existe.
        /// </exception>
        public bool RemoverImovel(int id)
        {
            if (!dadosImoveis.Existe(id))
                throw new ImovelInvalidoException();

            return dadosImoveis.Remover(id);
        }

        /// <summary>
        /// Lista todos os imóveis existentes.
        /// </summary>
        /// <returns>Dicionário de imóveis.</returns>
        public Dictionary<int, Imovel> ListarImoveis()
        {
            return dadosImoveis.Listar();
        }

        #endregion

        #region Persistência

        /// <summary>
        /// Guarda os imóveis em ficheiro binário.
        /// </summary>
        /// <param name="ficheiro">Nome ou caminho do ficheiro.</param>
        /// <returns>True se a gravação for bem-sucedida.</returns>
        public bool GuardarBin(string ficheiro)
        {
            return dadosImoveis.GuardarBin(ficheiro);
        }

        /// <summary>
        /// Lê os imóveis a partir de ficheiro binário.
        /// </summary>
        /// <param name="ficheiro">Nome ou caminho do ficheiro.</param>
        /// <returns>True se a leitura for bem-sucedida.</returns>
        public bool LerBin(string ficheiro)
        {
            return dadosImoveis.LerBin(ficheiro);
        }

        #endregion
    }
}
