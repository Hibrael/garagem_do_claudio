// Autores: [COLOQUE O NOME DOS PARTICIPANTES AQUI]

namespace RevendaAutomotiva
{
    // ── DePassageiros ──────────────────────────────────────────

    public class Bicicleta : DePassageiros
    {
        public string Tipo { get; set; }   // Urbana, Mountain, Speed
        public int QtdMarchas { get; set; }

        public Bicicleta(string marca, string modelo, int ano, string cor, double preco, string placa,
                         int capacidadePassageiros, string tipo, int qtdMarchas)
            : base(marca, modelo, ano, cor, preco, placa, capacidadePassageiros)
        {
            Tipo = tipo;
            QtdMarchas = qtdMarchas;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("  [BICICLETA]");
            base.ExibirDados();
            Console.WriteLine($"  Tipo    : {Tipo}");
            Console.WriteLine($"  Marchas : {QtdMarchas}");
        }
    }

    public class Automovel : DePassageiros
    {
        public int NumPortas { get; set; }
        public string Combustivel { get; set; }

        public Automovel(string marca, string modelo, int ano, string cor, double preco, string placa,
                         int capacidadePassageiros, int numPortas, string combustivel)
            : base(marca, modelo, ano, cor, preco, placa, capacidadePassageiros)
        {
            NumPortas = numPortas;
            Combustivel = combustivel;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("  [AUTOMÓVEL]");
            base.ExibirDados();
            Console.WriteLine($"  Portas      : {NumPortas}");
            Console.WriteLine($"  Combustível : {Combustivel}");
        }
    }

    public class Motocicleta : DePassageiros
    {
        public int Cilindradas { get; set; }

        public Motocicleta(string marca, string modelo, int ano, string cor, double preco, string placa,
                           int capacidadePassageiros, int cilindradas)
            : base(marca, modelo, ano, cor, preco, placa, capacidadePassageiros)
        {
            Cilindradas = cilindradas;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("  [MOTOCICLETA]");
            base.ExibirDados();
            Console.WriteLine($"  Cilindradas : {Cilindradas} cc");
        }
    }

    // ── DeCarga ────────────────────────────────────────────────

    public class Caminhonete : DeCarga
    {
        public string TipoCacamba { get; set; }

        public Caminhonete(string marca, string modelo, int ano, string cor, double preco, string placa,
                           double capacidadeCargaKg, string tipoCacamba)
            : base(marca, modelo, ano, cor, preco, placa, capacidadeCargaKg)
        {
            TipoCacamba = tipoCacamba;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("  [CAMINHONETE]");
            base.ExibirDados();
            Console.WriteLine($"  Tipo de Caçamba : {TipoCacamba}");
        }
    }

    public class Caminhao : DeCarga
    {
        public int QtdEixos { get; set; }
        public string TipoCarroceria { get; set; }

        public Caminhao(string marca, string modelo, int ano, string cor, double preco, string placa,
                        double capacidadeCargaKg, int qtdEixos, string tipoCarroceria)
            : base(marca, modelo, ano, cor, preco, placa, capacidadeCargaKg)
        {
            QtdEixos = qtdEixos;
            TipoCarroceria = tipoCarroceria;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("  [CAMINHÃO]");
            base.ExibirDados();
            Console.WriteLine($"  Eixos       : {QtdEixos}");
            Console.WriteLine($"  Carroceria  : {TipoCarroceria}");
        }
    }

    // ── DeMisto ────────────────────────────────────────────────

    public class Utilitario : DeMisto
    {
        public int NumPortas { get; set; }
        public string Combustivel { get; set; }

        public Utilitario(string marca, string modelo, int ano, string cor, double preco, string placa,
                          int capacidadePassageiros, double capacidadeCargaKg, int numPortas, string combustivel)
            : base(marca, modelo, ano, cor, preco, placa, capacidadePassageiros, capacidadeCargaKg)
        {
            NumPortas = numPortas;
            Combustivel = combustivel;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("  [UTILITÁRIO]");
            base.ExibirDados();
            Console.WriteLine($"  Portas      : {NumPortas}");
            Console.WriteLine($"  Combustível : {Combustivel}");
        }
    }
}
