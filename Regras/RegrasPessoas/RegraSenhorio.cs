using Bo_1.Pessoas;
using Dados.DadosPessoas;
using Exceptions.PessoasE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Exceptions.PessoasE.SenhorioDuplicado;

namespace Regras.RegrasPessoas
{
    /// <summary>
    /// Classe responsável pelas regras de negócio e fachada
    /// para a gestão de senhorios.
    /// </summary>
    public class RegrasSenhorios
    {
        #region Atributos

        /// <summary>
        /// Referência para a camada de dados dos senhorios.
        /// </summary>
        private DadosSenhorios dadosSenhorios;

        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito.
        /// Inicializa a camada de dados dos senhorios.
        /// </summary>
        public RegrasSenhorios()
        {
            dadosSenhorios = new DadosSenhorios();
        }

        #endregion

        #region Métodos de Negócio

        /// <summary>
        /// Adiciona um senhorio após validação das regras de negócio.
        /// </summary>
        /// <param name="senhorio">Senhorio a adicionar.</param>
        /// <returns>True se o senhorio for inserido com sucesso.</returns>
        /// <exception cref="SenhorioInvalidoException">
        /// Lançada quando o senhorio possui dados inválidos.
        /// </exception>
        /// <exception cref="SenhorioDuplicadoException">
        /// Lançada quando já existe um senhorio com o mesmo identificador.
        /// </exception>
        public bool AdicionarSenhorio(Senhorio senhorio)
        {
            if (senhorio == null)
                throw new SenhorioInvalidoException("O senhorio não pode ser nulo.");

            if (string.IsNullOrWhiteSpace(senhorio.Nome))
                throw new SenhorioInvalidoException("O nome do senhorio é obrigatório.");

            if (dadosSenhorios.Existe(senhorio.Id))
                throw new SenhorioDuplicadoException();

            return dadosSenhorios.Inserir(senhorio);
        }

        /// <summary>
        /// Remove um senhorio com base no seu identificador.
        /// </summary>
        /// <param name="id">Identificador do senhorio.</param>
        /// <returns>True se o senhorio for removido com sucesso.</returns>
        /// <exception cref="SenhorioInexistenteException">
        /// Lançada quando o senhorio não existe.
        /// </exception>
        public bool RemoverSenhorio(int id)
        {
            if (!dadosSenhorios.Existe(id))
                throw new SenhorioInvalidoException();

            return dadosSenhorios.Remover(id);
        }

        /// <summary>
        /// Lista todos os senhorios existentes.
        /// </summary>
        /// <returns>Dicionário de senhorios.</returns>
        public Dictionary<int, Senhorio> ListarSenhorios()
        {
            return dadosSenhorios.Listar();
        }

        #endregion

        #region Persistência

        /// <summary>
        /// Guarda os senhorios em ficheiro binário.
        /// </summary>
        /// <param name="ficheiro">Nome ou caminho do ficheiro.</param>
        /// <returns>True se a gravação for bem-sucedida.</returns>
        public bool GuardarBin(string ficheiro)
        {
            return dadosSenhorios.GuardarBin(ficheiro);
        }

        /// <summary>
        /// Lê os senhorios a partir de ficheiro binário.
        /// </summary>
        /// <param name="ficheiro">Nome ou caminho do ficheiro.</param>
        /// <returns>True se a leitura for bem-sucedida.</returns>
        public bool LerBin(string ficheiro)
        {
            return dadosSenhorios.LerBin(ficheiro);
        }

        #endregion
    }
}

