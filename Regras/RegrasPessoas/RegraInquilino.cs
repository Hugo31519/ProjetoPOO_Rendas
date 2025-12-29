using Bo_1.Pessoas;
using Dados.DadosPessoas;
using Exceptions.pessoasE;
using Exceptions.PessoasE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Regras.RegrasPessoas
{
   
        /// <summary>
        /// Classe responsável pelas regras de negócio e fachada
        /// para a gestão de inquilinos.
        /// </summary>
        public class RegrasInquilinos
        {
            #region Atributos

            /// <summary>
            /// Referência para a camada de dados dos inquilinos.
            /// </summary>
            private DadosInquilinos dadosInquilinos;

            #endregion

            #region Construtores

            /// <summary>
            /// Construtor por defeito.
            /// Inicializa a camada de dados dos inquilinos.
            /// </summary>
            public RegrasInquilinos()
            {
                dadosInquilinos = new DadosInquilinos();
            }

            #endregion

            #region Métodos de Negócio

            /// <summary>
            /// Adiciona um inquilino após validação das regras de negócio.
            /// </summary>
            /// <param name="inquilino">Inquilino a adicionar.</param>
            /// <returns>True se o inquilino for inserido com sucesso.</returns>
            /// <exception cref="InquilinoInvalidoException">
            /// Lançada quando o inquilino possui dados inválidos.
            /// </exception>
            /// <exception cref="InquilinoDuplicadoException">
            /// Lançada quando já existe um inquilino com o mesmo identificador.
            /// </exception>
            public bool AdicionarInquilino(Inquilino inquilino)
            {
                if (inquilino == null)
                    throw new InquilinoInvalidoException("O inquilino não pode ser nulo.");

                if (string.IsNullOrWhiteSpace(inquilino.Nome))
                    throw new InquilinoInvalidoException("O nome do inquilino é obrigatório.");

                if (string.IsNullOrWhiteSpace(inquilino.Nif) || inquilino.Nif.Length != 9)
                    throw new InquilinoInvalidoException("O NIF do inquilino deve conter 9 caracteres.");

                if (dadosInquilinos.Existe(inquilino.Id))
                    throw new InquilinoDuplicadoException();

                return dadosInquilinos.Inserir(inquilino);
            }

            /// <summary>
            /// Remove um inquilino com base no seu identificador.
            /// </summary>
            /// <param name="id">Identificador do inquilino.</param>
            /// <returns>True se o inquilino for removido com sucesso.</returns>
            /// <exception cref="InquilinoInexistenteException">
            /// Lançada quando o inquilino não existe.
            /// </exception>
            public bool RemoverInquilino(int id)
            {
                if (!dadosInquilinos.Existe(id))
                    throw new InquilinoInvalidoException();

                return dadosInquilinos.Remover(id);
            }

            /// <summary>
            /// Lista todos os inquilinos existentes.
            /// </summary>
            /// <returns>Dicionário de inquilinos.</returns>
            public Dictionary<int, Inquilino> ListarInquilinos()
            {
                return dadosInquilinos.Listar();
            }

            #endregion

            #region Persistência

            /// <summary>
            /// Guarda os inquilinos em ficheiro binário.
            /// </summary>
            /// <param name="ficheiro">Nome ou caminho do ficheiro.</param>
            /// <returns>True se a gravação for bem-sucedida.</returns>
            public bool GuardarBin(string ficheiro)
            {
                return dadosInquilinos.GuardarBin(ficheiro);
            }

            /// <summary>
            /// Lê os inquilinos a partir de ficheiro binário.
            /// </summary>
            /// <param name="ficheiro">Nome ou caminho do ficheiro.</param>
            /// <returns>True se a leitura for bem-sucedida.</returns>
            public bool LerBin(string ficheiro)
            {
                return dadosInquilinos.LerBin(ficheiro);
            }

            #endregion
        }
    }
