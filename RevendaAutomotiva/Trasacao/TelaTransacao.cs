// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

namespace RevendaAutomotiva;
public class TelaTransacao
{
    private RepositorioTransacoes repoTrans = new RepositorioTransacoes();
    private RepositorioPessoas repoPessoas; 
    private RepositorioVeiculo repoVeiculos;

    // Construtor para a tela receber os repositórios existentes
    public TelaTransacao(RepositorioPessoas rp, RepositorioVeiculo rv)
    {
        repoPessoas = rp;
        repoVeiculos = rv;
    }

    public void MostrarMenu()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=== TRANSAÇÃO ===");
            Console.WriteLine("1 - Realizar Venda");
            Console.WriteLine("2 - Listar Histórico");
            Console.WriteLine("3 - Voltar");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: RealizarVenda(); break;
                case 2: Historico(); break;
            }

        } while (opcao != 3);
    }

    public void RealizarVenda()
    {
        Console.Clear();
        Console.WriteLine("=== REGISTRAR VENDA ===");

        Console.Write("CPF do Cliente: ");
        string cpf = Console.ReadLine()!;
        var cliente = repoPessoas.SelecionarPorCpf(cpf);

        Console.Write("Matrícula do Vendedor: ");
        string matricula = Console.ReadLine()!;
        var vendedor = repoPessoas.SelecionarPorMatricula(matricula);

        Console.Write("Placa do Veículo: ");
        string placa = Console.ReadLine()!;
        // Supondo que seu repoVeiculos tenha um BuscarPorPlaca
        var veiculo = repoVeiculos.ListarTodos().FirstOrDefault(v => v.Placa == placa);

        if (cliente != null && veiculo != null)
        {
            Console.Write("Valor da Venda: ");
            double valor = double.Parse(Console.ReadLine()!);

            Transacao venda = new Transacao 
            { 
                Veiculo = veiculo, 
                Cliente = cliente, 
                Valor = valor, 
                Tipo = "Venda" 
            };

            repoTrans.Registrar(venda);
            Console.WriteLine("\n✔ Venda realizada com sucesso!");
            repoVeiculos.RemoverVeiculo(veiculo.Placa); 
        }
        else
        {
            Console.WriteLine("\n[!] Erro: Cliente ou Veículo não encontrado.");
        }
        Console.ReadLine();
    }

    public void Historico()
    {
        Console.Clear();
        Console.WriteLine("=== HISTÓRICO DE TRANSAÇÕES ===\n");
        foreach (var t in repoTrans.ListarTodas())
        {
            t.ExibirTransacao();
            Console.WriteLine("------------------------------");
        }
        Console.ReadLine();
    }
}