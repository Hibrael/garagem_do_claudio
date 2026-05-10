// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

using RevendaAutomotiva;

// ── Cadastro da Revenda ────────────────────────────────────────
Console.Clear();
Console.WriteLine("╔══════════════════════════════════════╗");
Console.WriteLine("║      SISTEMA DE REVENDA AUTOMOTIVA   ║");
Console.WriteLine("╚══════════════════════════════════════╝");
Console.WriteLine("\n── Cadastro da Revenda ──\n");

Console.Write("Nome da Revenda  : ");
string nomeRevenda = Console.ReadLine()!;

Console.Write("CNPJ             : ");
string cnpj = Console.ReadLine()!;

Console.Write("Endereço         : ");
string endereco = Console.ReadLine()!;

Console.Write("Telefone         : ");
string telefone = Console.ReadLine()!;

// PILAR: ABSTRAÇÃO
// Criamos um objeto Revenda passando apenas os dados necessários.
// Os detalhes internos de como a Revenda armazena veículos ficam escondidos.
Revenda revenda = new Revenda(nomeRevenda, cnpj, endereco, telefone);
Console.WriteLine("\n✔ Revenda cadastrada com sucesso!");

// ── Menu Principal ─────────────────────────────────────────────
bool executando = true;

while (executando)
{
    Console.WriteLine("\n╔══════════════════════════════════════╗");
    Console.WriteLine("║              MENU PRINCIPAL          ║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine("║  1 - Cadastrar Veículo               ║");
    Console.WriteLine("║  2 - Listar Todos os Veículos        ║");
    Console.WriteLine("║  3 - Listar por Tipo de Veículo      ║");
    Console.WriteLine("║  4 - Exibir Dados da Revenda         ║");
    Console.WriteLine("║  0 - Sair                            ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.Write("\nOpção: ");

    string opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            CadastrarVeiculo(revenda);
            break;
        case "2":
            revenda.ListarVeiculos();
            break;
        case "3":
            MenuFiltro(revenda);
            break;
        case "4":
            revenda.ExibirDados();
            break;
        case "0":
            executando = false;
            Console.WriteLine("\nEncerrando o sistema. Até logo!");
            break;
        default:
            Console.WriteLine("\n⚠ Opção inválida. Tente novamente.");
            break;
    }
}

// ── Menu de Filtro por Tipo ────────────────────────────────────
static void MenuFiltro(Revenda revenda)
{
    Console.WriteLine("\n── Filtrar por Tipo ──");
    Console.WriteLine("  1 - Bicicleta");
    Console.WriteLine("  2 - Automóvel");
    Console.WriteLine("  3 - Motocicleta");
    Console.WriteLine("  4 - Caminhonete");
    Console.WriteLine("  5 - Caminhão");
    Console.WriteLine("  6 - Utilitário");
    Console.Write("\nEscolha o tipo: ");

    string tipo = Console.ReadLine()!;

    // PILAR: POLIMORFISMO
    // O método genérico ListarPorTipo<T> recebe o tipo concreto como parâmetro
    // e filtra a lista usando polimorfismo — sem precisar de um switch gigante na Revenda.
    switch (tipo)
    {
        case "1": revenda.ListarPorTipo<Bicicleta>(); break;
        case "2": revenda.ListarPorTipo<Automovel>(); break;
        case "3": revenda.ListarPorTipo<Motocicleta>(); break;
        case "4": revenda.ListarPorTipo<Caminhonete>(); break;
        case "5": revenda.ListarPorTipo<Caminhao>(); break;
        case "6": revenda.ListarPorTipo<Utilitario>(); break;
        default: Console.WriteLine("\n⚠ Tipo inválido."); break;
    }
}

// ── Cadastro de Veículo ────────────────────────────────────────
static void CadastrarVeiculo(Revenda revenda)
{
    Console.WriteLine("\n── Tipo de Veículo ──");
    Console.WriteLine("  1 - Bicicleta");
    Console.WriteLine("  2 - Automóvel");
    Console.WriteLine("  3 - Motocicleta");
    Console.WriteLine("  4 - Caminhonete");
    Console.WriteLine("  5 - Caminhão");
    Console.WriteLine("  6 - Utilitário");
    Console.Write("\nEscolha o tipo: ");

    string tipo = Console.ReadLine()!;

    // Dados comuns a todos os veículos (herdados de Veiculo)
    Console.WriteLine("\n── Dados Gerais ──");
    Console.Write("Marca  : "); string marca = Console.ReadLine()!;
    Console.Write("Modelo : "); string modelo = Console.ReadLine()!;
    Console.Write("Ano    : "); int ano = int.Parse(Console.ReadLine()!);
    Console.Write("Cor    : "); string cor = Console.ReadLine()!;
    Console.Write("Preço  : "); double preco = double.Parse(Console.ReadLine()!);
    Console.Write("Placa  : "); string placa = Console.ReadLine()!;

    // PILAR: HERANÇA + ABSTRAÇÃO
    // Cada objeto criado é de um tipo concreto específico, mas é armazenado
    // como Veiculo na lista — a herança permite esse tratamento unificado.
    switch (tipo)
    {
        case "1":
            Console.WriteLine("\n── Dados da Bicicleta ──");
            Console.Write("Capacidade de Passageiros  : "); int capPassBike = int.Parse(Console.ReadLine()!);
            Console.Write("Tipo (Urbana/Mountain/Speed): "); string tipoBike = Console.ReadLine()!;
            Console.Write("Quantidade de Marchas       : "); int marchas = int.Parse(Console.ReadLine()!);
            revenda.AdicionarVeiculo(new Bicicleta(marca, modelo, ano, cor, preco, placa, capPassBike, tipoBike, marchas));
            break;

        case "2":
            Console.WriteLine("\n── Dados do Automóvel ──");
            Console.Write("Capacidade de Passageiros : "); int capPassAuto = int.Parse(Console.ReadLine()!);
            Console.Write("Número de Portas          : "); int portas = int.Parse(Console.ReadLine()!);
            Console.Write("Combustível               : "); string combAuto = Console.ReadLine()!;
            revenda.AdicionarVeiculo(new Automovel(marca, modelo, ano, cor, preco, placa, capPassAuto, portas, combAuto));
            break;

        case "3":
            Console.WriteLine("\n── Dados da Motocicleta ──");
            Console.Write("Capacidade de Passageiros : "); int capPassMoto = int.Parse(Console.ReadLine()!);
            Console.Write("Cilindradas (cc)          : "); int cilindradas = int.Parse(Console.ReadLine()!);
            revenda.AdicionarVeiculo(new Motocicleta(marca, modelo, ano, cor, preco, placa, capPassMoto, cilindradas));
            break;

        case "4":
            Console.WriteLine("\n── Dados da Caminhonete ──");
            Console.Write("Capacidade de Carga (kg) : "); double cargaCaminhonete = double.Parse(Console.ReadLine()!);
            Console.Write("Tipo de Caçamba          : "); string cacamba = Console.ReadLine()!;
            revenda.AdicionarVeiculo(new Caminhonete(marca, modelo, ano, cor, preco, placa, cargaCaminhonete, cacamba));
            break;

        case "5":
            Console.WriteLine("\n── Dados do Caminhão ──");
            Console.Write("Capacidade de Carga (kg) : "); double cargaCaminhao = double.Parse(Console.ReadLine()!);
            Console.Write("Quantidade de Eixos      : "); int eixos = int.Parse(Console.ReadLine()!);
            Console.Write("Tipo de Carroceria       : "); string carroceria = Console.ReadLine()!;
            revenda.AdicionarVeiculo(new Caminhao(marca, modelo, ano, cor, preco, placa, cargaCaminhao, eixos, carroceria));
            break;

        case "6":
            Console.WriteLine("\n── Dados do Utilitário ──");
            Console.Write("Capacidade de Passageiros : "); int capPassUtil = int.Parse(Console.ReadLine()!);
            Console.Write("Capacidade de Carga (kg)  : "); double cargaUtil = double.Parse(Console.ReadLine()!);
            Console.Write("Número de Portas          : "); int portasUtil = int.Parse(Console.ReadLine()!);
            Console.Write("Combustível               : "); string combUtil = Console.ReadLine()!;
            revenda.AdicionarVeiculo(new Utilitario(marca, modelo, ano, cor, preco, placa, capPassUtil, cargaUtil, portasUtil, combUtil));
            break;

        default:
            Console.WriteLine("\n⚠ Tipo inválido. Veículo não cadastrado.");
            return;
    }

    Console.WriteLine("\n✔ Veículo cadastrado com sucesso!");
}
