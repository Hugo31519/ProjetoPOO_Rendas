using Bo_1.Imoveis;
using Bo_1.Pagamentos;
using Bo_1.Pessoas;
using Dados.DadosImoveis;
using Dados.DadosPamentos;
using Dados.DadosPessoas;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Gere_Tudo { 
   internal class Program
    {
        static int Main(string[] args)
        {
            {
                try//Sao apenas testes, este nao e o main final, e apenas uma exploracao!!!!!!!!!!!
                {
                    //Dados
                    DadosSenhorios dadosSenhorios = new DadosSenhorios();
                    DadosInquilinos dadosInquilinos = new DadosInquilinos();
                    DadosImoveis dadosImoveis = new DadosImoveis();
                   

                    //Bo
                    Senhorio senhorio = new Senhorio(1, "João", "joao@mail.pt", "912345678");
                    Inquilino inquilino = new Inquilino(1, "Ana", "ana@mail.pt", "934567890", "123456789");
                    Localizacao local = new Localizacao("Braga", "Braga", "Gualtar");

                    Imovel imovel = new Imovel(
                        1,
                        "Apartamento T2",
                        "Apartamento",
                        90,
                        750,
                        "Disponível",
                        local
                    );

                    Contrato contrato = new Contrato(
                        1,
                        imovel,
                        inquilino,
                        senhorio,
                        750,
                        "Ativo"
                    );

                    
                    dadosSenhorios.Inserir(senhorio);
                    dadosInquilinos.Inserir(inquilino);
                    dadosImoveis.Inserir(imovel);
                    dadosContratos.Inserir(contrato);

                  
                    Console.WriteLine("Senhorios: " + dadosSenhorios.Listar().Count);
                    Console.WriteLine("Inquilinos: " + dadosInquilinos.Listar().Count);
                    Console.WriteLine("Imóveis: " + dadosImoveis.Listar().Count);
                    Console.WriteLine("Contratos: " + dadosContratos.Listar().Count);

                    Console.ReadKey();
                    return 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro: " + ex.Message);
                    Console.ReadKey();
                    return 1;
                }
            }
        }
    }