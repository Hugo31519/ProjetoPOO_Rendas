using Bo_1.Pessoas;
using System;
using System.Collections.Generic;
using System.Linq;
using Bo_1.Imoveis;

namespace Bo_1.Pagamentos {
    /// <summary>
    /// Representa um contrato de arrendamento, ligando um imóvel, um inquilino e um senhorio.
    /// Contém informações sobre datas e valor da renda.
    /// </summary>
    [Serializable]
    public class Contrato
{
    #region Atributos
    private Imovel imovel;
    private Inquilino inquilino;
    private Senhorio senhorio;
    private DateTime dataInicio;
    private DateTime dataFim;
    private int id;
   
    #endregion

    #region Construtores

    /// <summary>
    /// Construtor por defeito.
    /// Inicializa referências como null e datas como DateTime.MinValue.
    /// </summary>
    public Contrato()
    {
        imovel = new Imovel();
        inquilino = new Inquilino();
        senhorio = new Senhorio();
        dataInicio = DateTime.MinValue;
        dataFim = DateTime.MinValue;
        id = 0;
        
    }

    /// <summary>
    /// Construtor completo.
    /// Permite criar um contrato com todos os dados fornecidos.
    /// </summary>
    
    public Contrato(Imovel imovel, Inquilino inquilino, Senhorio senhorio,
                         DateTime dataInicio, DateTime dataFim, int id)
    {
        Imovel = imovel;
        Inquilino = inquilino;
        Senhorio = senhorio;
        DataInicio = dataInicio;
        DataFim = dataFim;
        Id = id;
        
    }

    #endregion

    #region Propriedades

    public Imovel Imovel
    {
        get { return imovel; }
        set { imovel = value; }
    }

    public Inquilino Inquilino
    {
        get { return inquilino; }
        set { inquilino = value; }
    }

    public Senhorio Senhorio
    {
        get { return senhorio; }
        set { senhorio = value; }
    }

    public DateTime DataInicio
    {
        get { return dataInicio; }
        set { dataInicio = value; }
    }

    public DateTime DataFim
    {
        get { return dataFim; }
        set { dataFim = value; }
    }

    public int Id
        {
            get { return id; }
            set { id = value; }
        }
    

    #endregion
}
}
