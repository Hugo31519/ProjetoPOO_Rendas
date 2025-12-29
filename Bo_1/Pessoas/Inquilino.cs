using System;
using System.Collections.Generic;
using System.Linq;


namespace Bo_1.Pessoas
{/// <summary>
 /// Representa um inquilino que pode arrendar um imóvel.
 /// Contém informações de identificação, contacto e morada.
 /// </summary>
    [Serializable]
    public class Inquilino
    {
        #region Atributos
        private string nome;
        private string nif;           
        private string email;
        private string telefone;
        private string morada;
        private int id;
        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito.
        /// Inicializa todos os atributos como strings vazias.
        /// </summary>
        public Inquilino()
        {
            nome = string.Empty;
            nif = string.Empty;
            email = string.Empty;
            telefone = string.Empty;
            morada = string.Empty;
            id = 0;
        }

        /// <summary>
        /// Construtor completo.
        /// Permite criar um inquilino com todos os dados fornecidos.
        /// </summary>
        
        public Inquilino(string nome, string nif, string email, string telefone, string morada, int id)
        {
            Nome = nome;
            Nif = nif;
            Email = email;
            Telefone = telefone;
            Morada = morada;
            Id = id;
        }

        #endregion

        #region Propriedades

        /// <summary>
        /// Nome completo do inquilino.
        /// </summary>
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        /// <summary>
        /// Número de Identificação Fiscal do inquilino.
        /// </summary>
        public string Nif
        {
            get { return nif; }
            set { nif = value; }
        }

        /// <summary>
        /// Endereço de email do inquilino.
        /// </summary>
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        /// <summary>
        /// Número de telefone do inquilino.
        /// </summary>
        public string Telefone
        {
            get { return telefone; }
            set { telefone = value; }
        }

        /// <summary>
        /// Morada completa do inquilino.
        /// </summary>
        public string Morada
        {
            get { return morada; }
            set { morada = value; }
        }
        /// <summary>
        /// Id do Inquilino
        /// </summary>
        public int Id 
           
        {
            get { return id; }
            set { id=value; }
        }

        #endregion
    }
}
