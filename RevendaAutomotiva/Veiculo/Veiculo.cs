// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

namespace RevendaAutomotiva
{
    // PILAR: ABSTRAÇÃO

    // PILAR: HERANÇA

    public abstract class Veiculo : IExibivel
    {
        // PILAR: ENCAPSULAMENTO
        // Atributos expostos como propriedades com get/set.
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public string Cor { get; set; }
        public double Preco { get; set; }
        public string Placa { get; set; }

        public Veiculo(string marca, string modelo, int ano, string cor, double preco, string placa)
        {
            Marca = marca;
            Modelo = modelo;
            Ano = ano;
            Cor = cor;
            Preco = preco;
            Placa = placa;
        }

        // PILAR: ABSTRAÇÃO + POLIMORFISMO
               public abstract void ExibirDados();

        // PILAR: ENCAPSULAMENTO
        protected void ExibirDadosBase()
        {
            Console.WriteLine($"  Marca   : {Marca}");
            Console.WriteLine($"  Modelo  : {Modelo}");
            Console.WriteLine($"  Ano     : {Ano}");
            Console.WriteLine($"  Cor     : {Cor}");
            Console.WriteLine($"  Preço   : R$ {Preco:F2}");
            Console.WriteLine($"  Placa   : {Placa}");
        }
    }
}
