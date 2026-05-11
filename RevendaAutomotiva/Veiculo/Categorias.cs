// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

namespace RevendaAutomotiva
{
    // PILAR: HERANÇA

    public abstract class DePassageiros : Veiculo
    {
        // PILAR: ENCAPSULAMENTO
        public int CapacidadePassageiros { get; set; }

        public DePassageiros(string marca, string modelo, int ano, string cor, double preco, string placa, int capacidadePassageiros)
            : base(marca, modelo, ano, cor, preco, placa)
        {
            CapacidadePassageiros = capacidadePassageiros;
        }


        // PILAR: ENCAPSULAMENTO
        protected void ExibirDadosCategoria()
        {
            ExibirDadosBase();
            Console.WriteLine($"  Capacidade de Passageiros: {CapacidadePassageiros}");
        }
    }

    public abstract class DeCarga : Veiculo
    {
        // PILAR: ENCAPSULAMENTO
        public double CapacidadeCargaKg { get; set; }

        public DeCarga(string marca, string modelo, int ano, string cor, double preco, string placa, double capacidadeCargaKg)
            : base(marca, modelo, ano, cor, preco, placa)
        {
            CapacidadeCargaKg = capacidadeCargaKg;
        }

        protected void ExibirDadosCategoria()
        {
            ExibirDadosBase();
            Console.WriteLine($"  Capacidade de Carga: {CapacidadeCargaKg} kg");
        }
    }

    public abstract class DeMisto : Veiculo
    {
        // PILAR: ENCAPSULAMENTO
        public int CapacidadePassageiros { get; set; }
        public double CapacidadeCargaKg { get; set; }

        public DeMisto(string marca, string modelo, int ano, string cor, double preco, string placa, int capacidadePassageiros, double capacidadeCargaKg)
            : base(marca, modelo, ano, cor, preco, placa)
        {
            CapacidadePassageiros = capacidadePassageiros;
            CapacidadeCargaKg = capacidadeCargaKg;
        }

        protected void ExibirDadosCategoria()
        {
            ExibirDadosBase();
            Console.WriteLine($"  Capacidade de Passageiros: {CapacidadePassageiros}");
            Console.WriteLine($"  Capacidade de Carga: {CapacidadeCargaKg} kg");
        }
    }
}
