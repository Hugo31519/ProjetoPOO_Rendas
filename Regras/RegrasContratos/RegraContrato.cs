using Bo_1.Pagamentos;
using Dados.DadosImoveis;
using Dados.DadosPagamentos;
using Dados.DadosPessoas;
using Exceptions.ContratoE;
using Exceptions.ContratosE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Regras.RegrasContratos
{
    /// <summary>
    /// Classe responsável pelas regras de negócio e fachada
    /// para a gestão de contratos.
    /// </summary>
    public class RegrasContratos
    {
        #region Atributos

        /// <summary>
        /// Camada de dados dos contratos.
        /// </summary>
        private DadosContratos dadosContratos;

        /// <summary>
        /// Camada de dados dos imóveis.
        /// </summary>
        private DadosImoveis dadosImoveis;

        /// <summary>
        /// Camada de dados dos inquilinos.
        /// </summary>
        private DadosInquilinos dadosInquilinos;

        /// <summary>
        /// Camada de dados dos senhorios.
        /// </summary>
        private DadosSenhorios dadosSenhorios;

        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito.
        /// Inicializa as camadas de dados necessárias.
        /// </summary>
        public RegrasContratos()
        {
            dadosContratos = new DadosContratos();
            dadosImoveis = new DadosImoveis();
            dadosInquilinos = new DadosInquilinos();
            dadosSenhorios = new DadosSenhorios();
        }

        #endregion

        #region Métodos de Negócio

        /// <summary>
        /// Adiciona um contrato após validação das regras de negócio.
        /// </summary>
        /// <param name="contrato">Contrato a adicionar.</param>
        /// <returns>True se o contrato for inserido com sucesso.</returns>
        /// <exception cref="ContratoInvalidoException">
        /// Lançada quando o contrato possui dados inválidos.
        /// </exception>
        /// <exception cref="ContratoDuplicadoException">
        /// Lançada quando já existe um contrato com o mesmo identificador.
        /// </exception>
        /// <exception cref="ImovelIndisponivelException">
        /// Lançada quando o imóvel não se encontra disponível.
        /// </exception>
        public bool AdicionarContrato(Contrato contrato)
        {
            if (contrato == null)
                throw new ContratoInvalidoException("O contrato não pode ser nulo.");

            if (contrato.Imovel == null ||
                contrato.Inquilino == null ||
                contrato.Senhorio == null)
                throw new ContratoInvalidoException("O contrato deve conter imóvel, inquilino e senhorio.");

            if (dadosContratos.Existe(contrato.Id))
                throw new ContratoDuplicadoException();

            if (contrato.Imovel.Estado != "Disponível")
                throw new ImovelIndisponivelException();

            // Atualiza o estado do imóvel
            contrato.Imovel.Estado = "Arrendado";

            return dadosContratos.Inserir(contrato);
        }

        /// <summary>
        /// Remove um contrato com base no seu identificador.
        /// </summary>
        /// <param name="id">Identificador do contrato.</param>
        /// <returns>True se o contrato for removido com sucesso.</returns>
        /// <exception cref="ContratoInexistenteException">
        /// Lançada quando o contrato não existe.
        /// </exception>
        public bool RemoverContrato(int id)
        {
            if (!dadosContratos.Existe(id))
                throw new ContratoInvalidoException();

            return dadosContratos.Remover(id);
        }

        /// <summary>
        /// Lista todos os contratos existentes.
        /// </summary>
        /// <returns>Dicionário de contratos.</returns>
        public Dictionary<int, Contrato> ListarContratos()
        {
            return dadosContratos.Listar();
        }

        #endregion

        #region Persistência

        /// <summary>
        /// Guarda os contratos em ficheiro binário.
        /// </summary>
        /// <param name="ficheiro">Nome ou caminho do ficheiro.</param>
        /// <returns>True se a gravação for bem-sucedida.</returns>
        public bool GuardarBin(string ficheiro)
        {
            return dadosContratos.GuardarBin(ficheiro);
        }

        /// <summary>
        /// Lê os contratos a partir de ficheiro binário.
        /// </summary>
        /// <param name="ficheiro">Nome ou caminho do ficheiro.</param>
        /// <returns>True se a leitura for bem-sucedida.</returns>
        public bool LerBin(string ficheiro)
        {
            return dadosContratos.LerBin(ficheiro);
        }

        #endregion
    }
}