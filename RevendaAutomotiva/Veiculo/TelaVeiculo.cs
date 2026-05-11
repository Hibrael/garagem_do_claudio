// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
namespace RevendaAutomotiva;


public class TelaVeiculo
{
    private RepositorioVeiculo repoVeiculo;

    public TelaVeiculo(RepositorioVeiculo repoVeiculo)
    {
        this.repoVeiculo = repoVeiculo;
    }

    public void MostrarMenu()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=== VEÍCULOS ===");
            Console.WriteLine("1 - Cadastrar Veículo");
            Console.WriteLine("2 - Listar Veículos");
            Console.WriteLine("3 - Remover Veículo");
            Console.WriteLine("4 - Voltar");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: CadastrarVeiculo(); break;
                case 2:  
                Console.WriteLine("\n── Tipo de Veículo ──");
                Console.WriteLine("  1 - Bicicleta");
                Console.WriteLine("  2 - Automóvel");
                Console.WriteLine("  3 - Motocicleta");
                Console.WriteLine("  4 - Caminhonete");
                Console.WriteLine("  5 - Caminhão");
                Console.WriteLine("  6 - Utilitário");
                Console.Write("\nEscolha o tipo: ");
                string tipo = Console.ReadLine()!;
                switch (tipo)
                {
                    case "1": MostrarVeiculosPorTipo<Bicicleta>(); break;
                    case "2": MostrarVeiculosPorTipo<Automovel>(); break;
                    case "3": MostrarVeiculosPorTipo<Motocicleta>(); break;
                    case "4": MostrarVeiculosPorTipo<Caminhonete>(); break;
                    case "5": MostrarVeiculosPorTipo<Caminhao>(); break;
                    case "6": MostrarVeiculosPorTipo<Utilitario>(); break;
                    default:
                        Console.WriteLine("\n⚠ Tipo inválido. Pressione ENTER...");
                        Console.ReadLine();
                        break;
                } break;
                case 3: RemoverVeiculo(); break;
            }

        } while (opcao != 4);
    }

    private void CadastrarVeiculo()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRO DE VEÍCULO ===\n");
        Console.WriteLine("\n── Tipo de Veículo ──");
        Console.WriteLine("  1 - Bicicleta");
        Console.WriteLine("  2 - Automóvel");
        Console.WriteLine("  3 - Motocicleta");
        Console.WriteLine("  4 - Caminhonete");
        Console.WriteLine("  5 - Caminhão");
        Console.WriteLine("  6 - Utilitário");
        Console.Write("\nEscolha o tipo: ");
        string tipo = Console.ReadLine()!;

        Console.WriteLine("\n── Dados Gerais ──");
        Console.Write("Marca  : "); string marca = Console.ReadLine()!;
        Console.Write("Modelo : "); string modelo = Console.ReadLine()!;
        Console.Write("Ano    : "); int ano = int.Parse(Console.ReadLine()!);
        Console.Write("Cor    : "); string cor = Console.ReadLine()!;
        Console.Write("Preço  : "); double preco = double.Parse(Console.ReadLine()!);
        Console.Write("Placa  : "); string placa = Console.ReadLine()!;

        switch (tipo)
     {
         case "1":
             Console.WriteLine("\n── Dados da Bicicleta ──");
             Console.Write("Capacidade de Passageiros  : "); int capPassBike = int.Parse(Console.ReadLine()!);
             Console.Write("Tipo (Urbana/Mountain/Speed): "); string tipoBike = Console.ReadLine()!;
             Console.Write("Quantidade de Marchas       : "); int marchas = int.Parse(Console.ReadLine()!);
             repoVeiculo.CadastrarVeiculo(new Bicicleta(marca, modelo, ano, cor, preco, placa, capPassBike, tipoBike, marchas));
             break;
         case "2":
             Console.WriteLine("\n── Dados do Automóvel ──");
             Console.Write("Capacidade de Passageiros : "); int capPassAuto = int.Parse(Console.ReadLine()!);
             Console.Write("Número de Portas          : "); int portas = int.Parse(Console.ReadLine()!);
             Console.Write("Combustível               : "); string combAuto = Console.ReadLine()!;
             repoVeiculo.CadastrarVeiculo(new Automovel(marca, modelo, ano, cor, preco, placa, capPassAuto, portas, combAuto));
             break;
         case "3":
             Console.WriteLine("\n── Dados da Motocicleta ──");
             Console.Write("Capacidade de Passageiros : "); int capPassMoto = int.Parse(Console.ReadLine()!);
             Console.Write("Cilindradas (cc)          : "); int cilindradas = int.Parse(Console.ReadLine()!);
             repoVeiculo.CadastrarVeiculo(new Motocicleta(marca, modelo, ano, cor, preco, placa, capPassMoto, cilindradas));
             break;
         case "4":
             Console.WriteLine("\n── Dados da Caminhonete ──");
             Console.Write("Capacidade de Carga (kg) : "); double cargaCaminhonete = double.Parse(Console.ReadLine()!);
             Console.Write("Tipo de Caçamba          : "); string cacamba = Console.ReadLine()!;
             repoVeiculo.CadastrarVeiculo(new Caminhonete(marca, modelo, ano, cor, preco, placa, cargaCaminhonete, cacamba));
             break;
         case "5":
             Console.WriteLine("\n── Dados do Caminhão ──");
             Console.Write("Capacidade de Carga (kg) : "); double cargaCaminhao = double.Parse(Console.ReadLine()!);
             Console.Write("Quantidade de Eixos      : "); int eixos = int.Parse(Console.ReadLine()!);
             Console.Write("Tipo de Carroceria       : "); string carroceria = Console.ReadLine()!;
             repoVeiculo.CadastrarVeiculo(new Caminhao(marca, modelo, ano, cor, preco, placa, cargaCaminhao, eixos, carroceria));
             break;
         case "6":
             Console.WriteLine("\n── Dados do Utilitário ──");
             Console.Write("Capacidade de Passageiros : "); int capPassUtil = int.Parse(Console.ReadLine()!);
             Console.Write("Capacidade de Carga (kg)  : "); double cargaUtil = double.Parse(Console.ReadLine()!);
             Console.Write("Número de Portas          : "); int portasUtil = int.Parse(Console.ReadLine()!);
             Console.Write("Combustível               : "); string combUtil = Console.ReadLine()!;
             repoVeiculo.CadastrarVeiculo(new Utilitario(marca, modelo, ano, cor, preco, placa, capPassUtil, cargaUtil, portasUtil, combUtil));
             break;
         default:
             Console.WriteLine("\n⚠ Tipo inválido. Veículo não cadastrado.");
             return;
     }

    }

   public void MostrarVeiculosPorTipo<T>() where T : Veiculo
    {
        Console.Clear();
        string nomeTipo = typeof(T).Name;

        // Chamada ao repositório
        var filtrados = repoVeiculo.ListarPorTipo<T>();

        if (filtrados.Count == 0)
        {
            Console.WriteLine($"\n  Nenhum {nomeTipo} encontrado no pátio.");
        }
        else
        {
            Console.WriteLine($"\n══ {nomeTipo}s no Pátio ({filtrados.Count}) ══");

            for (int i = 0; i < filtrados.Count; i++)
            {
                Console.WriteLine($"\n  #{i + 1}");
                filtrados[i].ExibirDados();
                Console.WriteLine("  ──────────────────────────────────────");
            }
        }

        Console.WriteLine("\nPressione qualquer tecla para voltar...");
        Console.ReadKey();
    }

    private void RemoverVeiculo()
    {
        Console.Clear();
        Console.WriteLine("=== REMOVER VEÍCULO ===\n");
        Console.Write("Digite a placa do veículo: ");
        string placa = Console.ReadLine()!;
        repoVeiculo.RemoverVeiculo(placa);
    }
}