// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
using System.Text.RegularExpressions;

namespace RevendaAutomotiva;

public class TelaCliente
{
    private RepositorioPessoas repoClientes;

    public TelaCliente(RepositorioPessoas repoClientes)
    {
        this.repoClientes = repoClientes;
    }

    public void MostrarMenu()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=== CLIENTES ===");
            Console.WriteLine("1 - Cadastrar Cliente");
            Console.WriteLine("2 - Listar Clientes");
            Console.WriteLine("3 - Buscar Cliente por CPF");
            Console.WriteLine("4 - Remover Cliente");
            Console.WriteLine("5 - Voltar");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: CadastrarCliente(); break;
                case 2: ListarClientes(); break;
                case 3: BuscarClientePorCpf(); break;
                case 4: RemoverCliente(); break;
            }

        } while (opcao != 5);
    }

    private void CadastrarCliente()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRO DE CLIENTE ===\n");
        var cliente = new Cliente();

        // Loop para Nome
        Console.Write("Nome: ");
        cliente.Nome = Console.ReadLine() ?? "";

        while (true)
        {
            try
            {
                Console.Write("\nCPF (apenas números): ");
                string input = Console.ReadLine() ?? "";

                if (!Validacoes.ValidarCpf(input))
                    throw new Exception("Formato de CPF inválido! Digite 11 dígitos.");

                if (repoClientes.CpfJaExiste(input, cliente.CPF))
                    throw new Exception("Este CPF já está cadastrado!");

                cliente.CPF = input;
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

                cliente.Telefone = tel;
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        Console.Write("Endereço: ");
        cliente.Endereco = Console.ReadLine() ?? "";

        // Salva no repositório
        repoClientes.CadastrarPessoa(cliente);
        Console.WriteLine("\n✔ Cliente cadastrado com sucesso!");
        Console.ReadKey();
    }



    private void ListarClientes()
    {
        Console.Clear();
        Console.WriteLine("=== LISTA DE CLIENTES ===\n");

        var lista = repoClientes.SelecionarTodos().OfType<Cliente>().ToList();

        if (lista.Count == 0)
        {
            Console.WriteLine("Nenhum cliente cadastrado.");
        }
        else
        {
            foreach (var l in lista)
            {
                Console.WriteLine($"ID: {l.CPF}");
                Console.WriteLine($"Nome: {l.Nome}");
                Console.WriteLine($"Telefone: {l.Telefone}");
                Console.WriteLine($"Endereço: {l.Endereco}");
                Console.WriteLine("----------------------------");
            }
        }

        Console.WriteLine("\nPressione ENTER...");
        Console.ReadLine();
    }

    private void BuscarClientePorCpf()
    {
        Console.Clear();
        Console.WriteLine("=== BUSCAR CLIENTE POR CPF ===");

        Console.Write("\nDigite o CPF para busca: ");
        string cpfBusca = Console.ReadLine()!;

        var pessoa = repoClientes.SelecionarPorCpf(cpfBusca);

        if (pessoa is Cliente cliente)
        {
            Console.WriteLine("\n--- Cliente Encontrado ---");
            Console.WriteLine($"Nome:     {cliente.Nome}");
            Console.WriteLine($"CPF:      {cliente.CPF}");
            Console.WriteLine($"Telefone: {cliente.Telefone}");
            Console.WriteLine($"Endereço: {cliente.Endereco}");
            Console.WriteLine("--------------------------");
        }
        else
        {
            Console.WriteLine("\n[!] Cliente não encontrado ou CPF inválido.");
        }

        Console.WriteLine("\nPressione ENTER para voltar...");
        Console.ReadLine();
    }

    private void RemoverCliente()
    {
        Console.Clear();
        Console.WriteLine("=== REMOVER CLIENTE ===\n");
        Console.Write("Digite o CPF do cliente: ");
        string cpf = Console.ReadLine() ?? "";
        repoClientes.RemoverPessoa(cpf);
    }
}