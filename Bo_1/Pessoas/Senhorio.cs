using System;
using System.Collections.Generic;
using System.Linq;



namespace Bo_1.Pessoas
{ /// <summary>
  /// Representa um senhorio, ou proprietário de um imóvel.
  /// Contém informações de identificação e contacto.
  /// </summary>
    [Serializable]
    public class Senhorio
    {
        #region Atributos
        private string nome;
        private string nif;
        private string email;
        private string telefone;
        private int id;
        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito.
        /// Inicializa todos os atributos como strings vazias.
        /// </summary>
        public Senhorio()
        {
            nome = string.Empty;
            nif = string.Empty;
            email = string.Empty;
            telefone = string.Empty;
            id = 0;
        }

        /// <summary>
        /// Construtor completo.
        /// Permite criar um senhorio com todos os dados fornecidos.
        /// </summary>

        public Senhorio(string nome, string nif, string email, string telefone,int id)
        {
            Nome = nome;
            Nif = nif;
            Email = email;
            Telefone = telefone;
            Id = id;
        }

        #endregion

        #region Propriedades

        /// <summary>
        /// Nome completo do senhorio.
        /// </summary>
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        /// <summary>
        /// Número de Identificação Fiscal do senhorio.
        /// </summary>
        public string Nif
        {
            get { return nif; }
            set { nif = value; }
        }

        /// <summary>
        /// Endereço de email do senhorio.
        /// </summary>
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        /// <summary>
        /// Número de telefone do senhorio.
        /// </summary>
        public string Telefone
        {
            get { return telefone; }
            set { telefone = value; }


        }
        /// <summary>
        /// Numero Id do senhorio
        /// </summary>
        public int Id 
        { 
            get { return id; }
            set { id = value; }
        
        
        
        
        }

        #endregion
    }
}
