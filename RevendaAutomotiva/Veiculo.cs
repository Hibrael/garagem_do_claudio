// Autores: [COLOQUE O NOME DOS PARTICIPANTES AQUI]

namespace RevendaAutomotiva
{
    public abstract class Veiculo
    {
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

        public virtual void ExibirDados()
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
