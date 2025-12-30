using Bo_1.Imoveis;
using Bo_1.Pagamentos;
using Bo_1.Pessoas;
using Exceptions.ContratoE;
using Exceptions.ContratosE;
using Exceptions.ImoveisE;
using Exceptions.ImovelE;
using Exceptions.pessoasE;
using Exceptions.PessoasE;
using Regras.RegrasContratos;
using Regras.RegrasImoveis;
using Regras.RegrasPessoas;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Gere_Tudo {
    /// <summary>
    /// Classe onde são executado os testes/programa
    /// </summary>
    class Program
    {
        static int Main(string[] args)
        {
            //Regras
            RegrasImoveis regrasImoveis = new RegrasImoveis();
            RegrasSenhorios regrasSenhorios = new RegrasSenhorios();
            RegrasInquilinos regrasInquilinos = new RegrasInquilinos();
            RegrasContratos regrasContratos = new RegrasContratos();

            try
            {
                //Criação objetos
                Localizacao localizacao = new Localizacao("Braga", "Braga", "Gualtar");

                Imovel imovel = new Imovel(
                    1,
                    "Apartamento T2",
                    "Apartamento",
                    90,
                    750,
                    "Disponível",
                    localizacao
                );

                Senhorio senhorio = new Senhorio(
                    
                    "João Silva",
                    "123456789",
                    "joao@email.com",
                    "912345678",
                    1,
                );

                Inquilino inquilino = new Inquilino(
                    1,
                    "Maria Costa",
                    "987654321",
                    "maria@email.com",
                    "913456789"
                );

                //Metodos
                regrasImoveis.AdicionarImovel(imovel);
                regrasSenhorios.AdicionarSenhorio(senhorio);
                regrasInquilinos.AdicionarInquilino(inquilino);
                regrasImoveis.RemoverImovel(1);
                

                // ===== Contrato =====
                Contrato contrato = new Contrato(
                    1,
                    imovel,
                    inquilino,
                    senhorio,
                    750
                );

                regrasContratos.AdicionarContrato(contrato);

                
                regrasImoveis.GuardarBin("imoveis.bin");
                regrasSenhorios.GuardarBin("senhorios.bin");
                regrasInquilinos.GuardarBin("inquilinos.bin");
                regrasContratos.GuardarBin("contratos.bin");

                Console.WriteLine("Programa executado com sucesso.");
                Console.ReadKey();
                return 0;
            }

            //Exceções
            catch (ImovelDuplicadoException)
            {
                Console.WriteLine("Erro: já existe um imóvel com este identificador.");
            }
            catch (ImovelInvalidoException)
            {
                Console.WriteLine("Erro: dados do imóvel inválidos.");
            }
            catch (ImovelIndisponivelException)
            {
                Console.WriteLine("Erro: o imóvel não se encontra disponível.");
            }
            catch (SenhorioInvalidoException)
            {
                Console.WriteLine("Erro: dados do senhorio inválidos.");
            }
            catch (InquilinoInvalidoException)
            {
                Console.WriteLine("Erro: dados do inquilino inválidos.");
            }
            catch (ContratoDuplicadoException)
            {
                Console.WriteLine("Erro: já existe um contrato com este identificador.");
            }
            catch (ContratoInvalidoException)
            {
                Console.WriteLine("Erro: dados do contrato inválidos.");
            }

            
            catch (Exception)
            {
                Console.WriteLine("Erro inesperado durante a execução do programa.");
            }

            Console.ReadKey();
            return 1;
        }
    }
}