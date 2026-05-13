using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lojaoderoupa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;
            while (opcao != 5)
            {
                Console.Clear(); 
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(@"
               
██╗░░░░░░█████╗░░░░░░██╗░█████╗░░█████╗░  ██████╗░███████╗  ██████╗░░█████╗░██╗░░░██╗██████╗░░█████╗░
██║░░░░░██╔══██╗░░░░░██║██╔══██╗██╔══██╗  ██╔══██╗██╔════╝  ██╔══██╗██╔══██╗██║░░░██║██╔══██╗██╔══██╗
██║░░░░░██║░░██║░░░░░██║███████║██║░░██║  ██║░░██║█████╗░░  ██████╔╝██║░░██║██║░░░██║██████╔╝███████║
██║░░░░░██║░░██║██╗░░██║██╔══██║██║░░██║  ██║░░██║██╔══╝░░  ██╔══██╗██║░░██║██║░░░██║██╔═══╝░██╔══██║
███████╗╚█████╔╝╚█████╔╝██║░░██║╚█████╔╝  ██████╔╝███████╗  ██║░░██║╚█████╔╝╚██████╔╝██║░░░░░██║░░██║
╚══════╝░╚════╝░░╚════╝░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝  ╚═╝░░╚═╝░╚════╝░░╚═════╝░╚═╝░░░░░╚═╝░░╚═╝");
                Console.WriteLine("seja bem vindo ao lojao de roupas!\n");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" 1 - cadastrar lojao");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine(" 2 - cadastrar vendedor");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" 3 - cadastrar fornecedores");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(" 4 - dados pessoais");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n 5 - sair");
                Console.Write("\n Escolha uma opção: ");

                Console.ResetColor();

                var input = Console.ReadLine();
                if (!int.TryParse(input, out opcao))
                {
                    Console.WriteLine("Opção inválida. Pressione uma tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                
                Console.Clear();

                switch (opcao)
                {
                    case 1:

                        CadastrarLojao();

                        break;
                    case 2:
                        CadastrarVendedor();

                        break;
                    case 3:
                        cadastrodeprodutos();

                        break;
                    case 4:
                        CadastrarFornecedores();

                        break;
                    case 5:
                        Console.WriteLine("Saindo...");
                        break;
                    default:
                        Console.WriteLine("Opção não reconhecida. Tente novamente.");
                        break;
                }

                if (opcao != 5)
                {
                    Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }
            }

        }
        static void CadastrarLojao()
        {
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n Digite o nome do lojao:");
            string nomeLojao = Console.ReadLine();


            Console.WriteLine("\n Digite o endereço do lojao:");
            string enderecoLojao = Console.ReadLine();

            Console.WriteLine("\n Digite o telefone do lojao:");
            string telefoneLojao = Console.ReadLine();

            Console.WriteLine("\n Digite o email do lojao:");
            string emailLojao = Console.ReadLine();

            Console.WriteLine("\n Lojao cadastrado com sucesso!");
            string lojaoInfo = $"Nome: {nomeLojao}\nEndereço: {enderecoLojao}\nTelefone: {telefoneLojao}\nEmail: {emailLojao}";
        }
        static void CadastrarVendedor()
        {
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

██╗░░░██╗███████╗███╗░░██╗██████╗░███████╗██████╗░░█████╗░██████╗░
██║░░░██║██╔════╝████╗░██║██╔══██╗██╔════╝██╔══██╗██╔══██╗██╔══██╗
╚██╗░██╔╝█████╗░░██╔██╗██║██║░░██║█████╗░░██║░░██║██║░░██║██████╔╝
░╚████╔╝░██╔══╝░░██║╚████║██║░░██║██╔══╝░░██║░░██║██║░░██║██╔══██╗
░░╚██╔╝░░███████╗██║░╚███║██████╔╝███████╗██████╔╝╚█████╔╝██║░░██║
░░░╚═╝░░░╚══════╝╚═╝░░╚══╝╚═════╝░╚══════╝╚═════╝░░╚════╝░╚═╝░░╚═╝");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n Digite o nome do vendedor:");
            string nomeVendedor = Console.ReadLine();

            Console.WriteLine("\n Digite o CPF do vendedor:");
            string cpfVendedor = Console.ReadLine();

            Console.WriteLine("\n Digite o telefone do vendedor:");
            string telefoneVendedor = Console.ReadLine();

            Console.WriteLine("\n Digite o email do vendedor:");
            string emailVendedor = Console.ReadLine();

            Console.WriteLine("\n Vendedor cadastrado com sucesso!");
            string voterVendedor = Console.ReadLine();

            Console.WriteLine("\n Digite o endereço do vendedor:");
            string enderecoVendedor = Console.ReadLine();

            Console.WriteLine("\n Vendedor cadastrado com sucesso!");
            string vendedorInfo = $"Nome: {nomeVendedor}\nCPF: {cpfVendedor}\nTelefone: {telefoneVendedor}\nEmail: {emailVendedor}\nEndereço: {enderecoVendedor}";

        }
        static void CadastrarFornecedores()
        {
            Console.WriteLine(@"
░█████╗░██╗░░░░░██╗███████╗███╗░░██╗████████╗███████╗
██╔══██╗██║░░░░░██║██╔════╝████╗░██║╚══██╔══╝██╔════╝
██║░░╚═╝██║░░░░░██║█████╗░░██╔██╗██║░░░██║░░░█████╗░░
██║░░██╗██║░░░░░██║██╔══╝░░██║╚████║░░░██║░░░██╔══╝░░
╚█████╔╝███████╗██║███████╗██║░╚███║░░░██║░░░███████╗
░╚════╝░╚══════╝╚═╝╚══════╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n Digite o nome do cliente:");
            string nomeCliente = Console.ReadLine();

            Console.WriteLine("\n Digite o CPF do cliente:");
            string cpfCliente = Console.ReadLine();

            Console.WriteLine("\n Digite o telefone do cliente:");
            string telefoneCliente = Console.ReadLine();

            Console.WriteLine("\n Digite o email do cliente:");
            string emailCliente = Console.ReadLine();

            Console.WriteLine("\n Digite o endereço do cliente:");
            string enderecoCliente = Console.ReadLine();

            Console.WriteLine("\n Fornecedor cadastrado com sucesso!");
            string fornecedorInfo = $"Nome: {nomeCliente}\nCPF: {cpfCliente}\nTelefone: {telefoneCliente}\nEmail: {emailCliente}\nEndereço: {enderecoCliente}";





        }
        static void cadastrodeprodutos()
        {
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║██║░░██║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██║░░██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝╚█████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░░╚════╝░

██████╗░██████╗░░█████╗░██████╗░██╗░░░██╗████████╗░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██║░░░██║╚══██╔══╝██╔══██╗
██████╔╝██████╔╝██║░░██║██║░░██║██║░░░██║░░░██║░░░██║░░██║
██╔═══╝░██╔══██╗██║░░██║██║░░██║██║░░░██║░░░██║░░░██║░░██║
██║░░░░░██║░░██║╚█████╔╝██████╔╝╚██████╔╝░░░██║░░░╚█████╔╝
╚═╝░░░░░╚═╝░░╚═╝░╚════╝░╚═════╝░░╚═════╝░░░░╚═╝░░░░╚════╝░");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n Digite o nome do produto:");
            string nomeProduto = Console.ReadLine();

            Console.WriteLine("\n Digite a descrição do produto:");
            string descricaoProduto = Console.ReadLine();

            Console.WriteLine("\n Digite o preço do produto:");
            string precoProduto = Console.ReadLine();

            Console.WriteLine("\n Digite a quantidade em estoque do produto:");
            string quantidadeProduto = Console.ReadLine();

            Console.WriteLine("\n Produto cadastrado com sucesso!");
            string produtoInfo = $"Nome: {nomeProduto}\nDescrição: {descricaoProduto}\nPreço: {precoProduto}\nQuantidade em estoque: {quantidadeProduto}";

        }
    }
}
