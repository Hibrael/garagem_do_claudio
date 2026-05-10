// Autores: [COLOQUE O NOME DOS PARTICIPANTES AQUI]

namespace RevendaAutomotiva
{
    public abstract class DePassageiros : Veiculo
    {
        public int CapacidadePassageiros { get; set; }

        public DePassageiros(string marca, string modelo, int ano, string cor, double preco, string placa, int capacidadePassageiros)
            : base(marca, modelo, ano, cor, preco, placa)
        {
            CapacidadePassageiros = capacidadePassageiros;
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"  Capacidade de Passageiros: {CapacidadePassageiros}");
        }
    }

    public abstract class DeCarga : Veiculo
    {
        public double CapacidadeCargaKg { get; set; }

        public DeCarga(string marca, string modelo, int ano, string cor, double preco, string placa, double capacidadeCargaKg)
            : base(marca, modelo, ano, cor, preco, placa)
        {
            CapacidadeCargaKg = capacidadeCargaKg;
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"  Capacidade de Carga: {CapacidadeCargaKg} kg");
        }
    }

    public abstract class DeMisto : Veiculo
    {
        public int CapacidadePassageiros { get; set; }
        public double CapacidadeCargaKg { get; set; }

        public DeMisto(string marca, string modelo, int ano, string cor, double preco, string placa, int capacidadePassageiros, double capacidadeCargaKg)
            : base(marca, modelo, ano, cor, preco, placa)
        {
            CapacidadePassageiros = capacidadePassageiros;
            CapacidadeCargaKg = capacidadeCargaKg;
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"  Capacidade de Passageiros: {CapacidadePassageiros}");
            Console.WriteLine($"  Capacidade de Carga: {CapacidadeCargaKg} kg");
        }
    }
}
