// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

namespace RevendaAutomotiva
{
    // PILAR: ABSTRAÇÃO
    // Veiculo é uma classe abstrata — define a estrutura base de todo veículo
    // mas não pode ser instanciada diretamente. Representa o conceito genérico de veículo.

    // PILAR: HERANÇA
    // Veiculo assina o contrato da interface IExibivel.
    // O método ExibirDados() é abstract — obriga TODAS as subclasses concretas
    // a fornecerem sua própria implementação, satisfazendo o contrato da interface.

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
        // Método abstract: não tem implementação aqui.
        // Cada subclasse concreta É OBRIGADA a implementar ExibirDados(),
        // cumprindo ao mesmo tempo o contrato da interface IExibivel.
        public abstract void ExibirDados();

        // PILAR: ENCAPSULAMENTO
        // Método protected — exibe os dados comuns do veículo.
        // Acessível apenas pelas subclasses, não pelo código externo.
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
