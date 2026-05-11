// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
using System.Text.RegularExpressions;

namespace RevendaAutomotiva;

public class TelaVendedor
{
    private RepositorioPessoas repoVendedores;

    public TelaVendedor(RepositorioPessoas repoVendedores)
    {
        this.repoVendedores = repoVendedores;
    }

    public void MostrarMenu()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=== VENDEDORES ===");
            Console.WriteLine("1 - Cadastrar Vendedor");
            Console.WriteLine("2 - Listar Vendedores");
            Console.WriteLine("3 - Buscar Vendedor por Matricula");
            Console.WriteLine("4 - Remover Vendedor");
            Console.WriteLine("5 - Voltar");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: CadastrarVendedor(); break;
                case 2: ListarVendedores(); break;
                case 3: BuscarVendedorPorMatricula(); break;
                case 4: RemoverVendedor(); break;
            }

        } while (opcao != 5);
    }

    private void CadastrarVendedor()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRO DE VENDEDOR ===\n");
        Console.Write("Nome: ");
        string nome = Console.ReadLine() ?? "";

        var vendedor = new Vendedor();

        while (true)
        {
            try
            {
                Console.Write("\nCPF (apenas números): ");
                string input = Console.ReadLine() ?? "";

                if (!Validacoes.ValidarCpf(input))
                    throw new Exception("Formato de CPF inválido! Digite 11 dígitos.");

                
                if (repoVendedores.CpfJaExiste(input, vendedor.CPF))
                    throw new Exception("Este CPF já está cadastrado!");

                vendedor.CPF = input;
                break; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        while (true)
        {
            try
            {
                Console.Write("Telefone: ");
                string tel = Console.ReadLine() ?? "";
                string apenasNumeros = Regex.Replace(tel, @"[^\d]", "");

                if (!Validacoes.ValidarTelefone(tel))
                    throw new Exception("Telefone inválido! Use o formato (XX) 99999-9999");

                vendedor.Telefone = tel;
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        while (true)
        {
            try
            {
                Console.Write("Matricula: ");
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new Exception("A matrícula é obrigatória e não pode conter apenas espaços.");
                }

                int quantidadeNumeros = input.Count(char.IsDigit);

                if (quantidadeNumeros <= 2)
                {
                    throw new Exception("A matrícula deve conter mais de 2 números.");
                }
                vendedor.Matricula = input;
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        repoVendedores.CadastrarPessoa(vendedor);
    }


    private void ListarVendedores()
    {
        Console.Clear();
        Console.WriteLine("=== LISTA DE VENDEDORES ===\n");

        var lista = repoVendedores.SelecionarTodos().OfType<Vendedor>().ToList();

        if (lista.Count == 0)
        {
            Console.WriteLine("Nenhum vendedor cadastrado.");
        }
        else
        {
            foreach (var l in lista)
            {
                Console.WriteLine($"Matrícula: {l.Matricula}");
                Console.WriteLine($"CPF: {l.CPF}");
                Console.WriteLine($"Nome: {l.Nome}");
                Console.WriteLine($"Telefone: {l.Telefone}");
                Console.WriteLine("----------------------------");
            }
        }

        Console.WriteLine("\nPressione ENTER...");
        Console.ReadLine();
    }

    private void BuscarVendedorPorMatricula()
    {
        Console.Clear();
        Console.WriteLine("=== BUSCAR VENDEDOR POR MATRÍCULA ===");

        Console.Write("\nDigite a matrícula para busca: ");
        string matriculaBusca = Console.ReadLine()!;

        var pessoa = repoVendedores.SelecionarPorMatricula(matriculaBusca);

        if (pessoa is Vendedor vendedor)
        {
            Console.WriteLine("\n--- Vendedor Encontrado ---");
            Console.WriteLine($"Nome:     {vendedor.Nome}");
            Console.WriteLine($"Matrícula: {vendedor.Matricula}");
            Console.WriteLine($"CPF:      {vendedor.CPF}");
            Console.WriteLine($"Telefone: {vendedor.Telefone}");
            Console.WriteLine("--------------------------");
        }
        else
        {
            Console.WriteLine("\n[!] Vendedor não encontrado ou Matrícula inválida.");
        }

        Console.WriteLine("\nPressione ENTER para voltar...");
        Console.ReadLine();
    }

    private void RemoverVendedor()
    {
        Console.Clear();
        Console.WriteLine("=== REMOVER VENDEDOR ===\n");
        Console.Write("Digite o CPF do vendedor: ");
        string cpf = Console.ReadLine() ?? "";
        repoVendedores.RemoverPessoa(cpf);
    }
}