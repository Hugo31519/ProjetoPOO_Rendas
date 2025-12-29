using System;
using System.Collections.Generic;
using System.Linq;


namespace Bo_1.Imoveis {

    /// <summary>
    /// Representa a localização de um imóvel, incluindo distrito, concelho e freguesia.
    /// </summary>
    [Serializable]
    public class Localizacao
    {
        #region Atributos
        private string distrito;
        private string concelho;
        private string freguesia;
        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito.
        /// Inicializa todos os atributos como strings vazias.
        /// </summary>
        public Localizacao()
        {
            distrito = string.Empty;
            concelho = string.Empty;
            freguesia = string.Empty;
        }

        /// <summary>
        /// Construtor completo.
        /// </summary>
       
        public Localizacao(string distrito, string concelho, string freguesia)
        {
            Distrito = distrito;
            Concelho = concelho;
            Freguesia = freguesia;
        }

        #endregion

        #region Propriedades

        /// <summary>
        /// Nome do distrito.
        /// </summary>
        public string Distrito
        {
            get { return distrito; }
            set { distrito = value; } 
        }

        /// <summary>
        /// Nome do concelho.
        /// </summary>
        public string Concelho
        {
            get { return concelho; }
            set { concelho = value; }
        }

        /// <summary>
        /// Nome da freguesia.
        /// </summary>
        public string Freguesia
        {
            get { return freguesia; }
            set { freguesia = value; }
        }

        #endregion
    }
}

