using System;

namespace Bo_1.Imoveis
{
    /// <summary>
    /// Representa um imóvel que pode ser arrendado ou gerido
    /// Contém informações básicas como descrição, tipo, área, valor da renda e estado
    /// </summary>
    [Serializable]
    public class Imovel

    {
        #region Atributos
        private int id;
        private string descricao;
        private string tipo;         // apartamento, vivenda, terreno, etc.
        private int area;         // área total em m²
        private decimal valor_renda;  // valor base da renda mensal
        private string estado;       // Disponível, Arrendado, etc.
        private Localizacao localizacao;//localizacao do imovel
        #endregion

        #region Construtores

        /// <summary>
        /// Construtor por defeito
        /// Inicializa todos os atributos com valores padrão.
        /// </summary>
        public Imovel()
        {
            id = 0;
            descricao = string.Empty;
            tipo = string.Empty;
            area = 0;
            valor_renda = 0;
            estado = "Disponível";
            localizacao = new Localizacao();
        }

        /// <summary>
        /// Construtor completo que permite criar um imóvel com valores definidos.
        /// </summary>
        public Imovel(int id, string descricao, string tipo, int area, decimal valorRenda, string estado, Localizacao localizacao)
        {
            Id = id;
            Descricao = descricao;
            Tipo = tipo;
            Area = area;
            ValorRenda = valor_renda;
            Estado = "Disponível";
            Localizacao = localizacao;
        }

        #endregion

        #region Propriedades

        /// <summary>
        /// Código único de identificação do imóvel.
        /// </summary>
        public int Id
        {
            get { return id; }
            set { id = value; }
        }




        /// <summary>
        /// Descrição textual do imóvel 
        /// </summary>
        public string Descricao
        {
            get { return descricao; }
            set { descricao = value; }
        }

        /// <summary>
        /// Tipo do imóvel (Apartamento, Vivenda, Loja, Terreno, etc.).
        /// </summary>
        public string Tipo
        {
            get { return tipo; }
            set { tipo = value; }
        }

        /// <summary>
        /// Área total do imóvel em m².
        /// </summary>
        public int Area
        {
            get { return area; }
            set
            {
                if (value > 0) area = value;
                else area = 0;
            }
        }


        /// <summary>
        /// Valor base mensal da renda do imóvel.
        /// </summary>
        public decimal ValorRenda
        {
            get { return valor_renda; }
            set { valor_renda = value; }

        }

        /// <summary>
        /// Estado atual do imóvel (ex.: "Disponível", "Arrendado", "Em Renovação").
        /// </summary>
        public string Estado
        {
            get { return estado; }
            set { estado = value; }
        }
        /// <summary>
        /// Localizacao do imovel
        /// </summary>
        public Localizacao Localizacao
        {
            get { return localizacao; }
            set { localizacao = value; }
        }

        #endregion
    }
}
    

