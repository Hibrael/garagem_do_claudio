// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

namespace RevendaAutomotiva
{
    // PILAR: HERANÇA
    // Cada classe concreta herda da sua categoria intermediária.

    // PILAR: POLIMORFISMO
    // Cada classe implementa ExibirDados() de forma própria,
    // cumprindo o contrato da interface IExibivel definido em Veiculo.
    // Ao chamar ExibirDados() via referência Veiculo, o C# executa
    // o método correto de cada tipo concreto — isso é polimorfismo.

    // ── DePassageiros ──────────────────────────────────────────

    public class Bicicleta : DePassageiros
    {
        // PILAR: ENCAPSULAMENTO
        public string Tipo { get; set; }
        public int QtdMarchas { get; set; }

        public Bicicleta(string marca, string modelo, int ano, string cor, double preco, string placa,
                         int capacidadePassageiros, string tipo, int qtdMarchas)
            : base(marca, modelo, ano, cor, preco, placa, capacidadePassageiros)
        {
            Tipo = tipo;
            QtdMarchas = qtdMarchas;
        }

        // PILAR: POLIMORFISMO — implementação obrigatória do contrato IExibivel
        public override void ExibirDados()
        {
            Console.WriteLine("  [BICICLETA]");
            ExibirDadosCategoria();
            Console.WriteLine($"  Tipo    : {Tipo}");
            Console.WriteLine($"  Marchas : {QtdMarchas}");
        }
    }

    public class Automovel : DePassageiros
    {
        // PILAR: ENCAPSULAMENTO
        public int NumPortas { get; set; }
        public string Combustivel { get; set; }

        public Automovel(string marca, string modelo, int ano, string cor, double preco, string placa,
                         int capacidadePassageiros, int numPortas, string combustivel)
            : base(marca, modelo, ano, cor, preco, placa, capacidadePassageiros)
        {
            NumPortas = numPortas;
            Combustivel = combustivel;
        }

        // PILAR: POLIMORFISMO — implementação obrigatória do contrato IExibivel
        public override void ExibirDados()
        {
            Console.WriteLine("  [AUTOMÓVEL]");
            ExibirDadosCategoria();
            Console.WriteLine($"  Portas      : {NumPortas}");
            Console.WriteLine($"  Combustível : {Combustivel}");
        }
    }

    public class Motocicleta : DePassageiros
    {
        // PILAR: ENCAPSULAMENTO
        public int Cilindradas { get; set; }

        public Motocicleta(string marca, string modelo, int ano, string cor, double preco, string placa,
                           int capacidadePassageiros, int cilindradas)
            : base(marca, modelo, ano, cor, preco, placa, capacidadePassageiros)
        {
            Cilindradas = cilindradas;
        }

        // PILAR: POLIMORFISMO — implementação obrigatória do contrato IExibivel
        public override void ExibirDados()
        {
            Console.WriteLine("  [MOTOCICLETA]");
            ExibirDadosCategoria();
            Console.WriteLine($"  Cilindradas : {Cilindradas} cc");
        }
    }

    // ── DeCarga ────────────────────────────────────────────────

    public class Caminhonete : DeCarga
    {
        // PILAR: ENCAPSULAMENTO
        public string TipoCacamba { get; set; }

        public Caminhonete(string marca, string modelo, int ano, string cor, double preco, string placa,
                           double capacidadeCargaKg, string tipoCacamba)
            : base(marca, modelo, ano, cor, preco, placa, capacidadeCargaKg)
        {
            TipoCacamba = tipoCacamba;
        }

        // PILAR: POLIMORFISMO — implementação obrigatória do contrato IExibivel
        public override void ExibirDados()
        {
            Console.WriteLine("  [CAMINHONETE]");
            ExibirDadosCategoria();
            Console.WriteLine($"  Tipo de Caçamba : {TipoCacamba}");
        }
    }

    public class Caminhao : DeCarga
    {
        // PILAR: ENCAPSULAMENTO
        public int QtdEixos { get; set; }
        public string TipoCarroceria { get; set; }

        public Caminhao(string marca, string modelo, int ano, string cor, double preco, string placa,
                        double capacidadeCargaKg, int qtdEixos, string tipoCarroceria)
            : base(marca, modelo, ano, cor, preco, placa, capacidadeCargaKg)
        {
            QtdEixos = qtdEixos;
            TipoCarroceria = tipoCarroceria;
        }

        // PILAR: POLIMORFISMO — implementação obrigatória do contrato IExibivel
        public override void ExibirDados()
        {
            Console.WriteLine("  [CAMINHÃO]");
            ExibirDadosCategoria();
            Console.WriteLine($"  Eixos       : {QtdEixos}");
            Console.WriteLine($"  Carroceria  : {TipoCarroceria}");
        }
    }

    // ── DeMisto ────────────────────────────────────────────────

    public class Utilitario : DeMisto
    {
        // PILAR: ENCAPSULAMENTO
        public int NumPortas { get; set; }
        public string Combustivel { get; set; }

        public Utilitario(string marca, string modelo, int ano, string cor, double preco, string placa,
                          int capacidadePassageiros, double capacidadeCargaKg, int numPortas, string combustivel)
            : base(marca, modelo, ano, cor, preco, placa, capacidadePassageiros, capacidadeCargaKg)
        {
            NumPortas = numPortas;
            Combustivel = combustivel;
        }

        // PILAR: POLIMORFISMO — implementação obrigatória do contrato IExibivel
        public override void ExibirDados()
        {
            Console.WriteLine("  [UTILITÁRIO]");
            ExibirDadosCategoria();
            Console.WriteLine($"  Portas      : {NumPortas}");
            Console.WriteLine($"  Combustível : {Combustivel}");
        }
    }
}
