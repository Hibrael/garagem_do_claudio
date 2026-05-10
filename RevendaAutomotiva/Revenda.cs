// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

using System.Linq;

namespace RevendaAutomotiva
{
    // PILAR: ENCAPSULAMENTO
    // A classe Revenda controla o acesso à lista de veículos.
    // O List<Veiculo> é privado — ninguém de fora pode manipulá-lo diretamente.
    // Somente os métodos públicos da classe permitem adicionar e listar veículos.

    public class Revenda
    {
        public string Nome { get; set; }
        public string CNPJ { get; set; }
        public string Endereco { get; set; }
        public string Telefone { get; set; }

        // PILAR: ENCAPSULAMENTO
        // Lista única de veículos, privada — acesso controlado pelos métodos da classe.
        private List<Veiculo> _veiculos = new List<Veiculo>();

        public Revenda(string nome, string cnpj, string endereco, string telefone)
        {
            Nome = nome;
            CNPJ = cnpj;
            Endereco = endereco;
            Telefone = telefone;
        }

        public void AdicionarVeiculo(Veiculo veiculo)
        {
            _veiculos.Add(veiculo);
        }

        public void ExibirDados()
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine($"  Revenda  : {Nome}");
            Console.WriteLine($"  CNPJ     : {CNPJ}");
            Console.WriteLine($"  Endereço : {Endereco}");
            Console.WriteLine($"  Telefone : {Telefone}");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }

        // PILAR: POLIMORFISMO
        // Ao chamar veiculo.ExibirDados() em um List<Veiculo>,
        // o C# executa o método da classe concreta real de cada objeto
        // (Automovel, Motocicleta, etc.) mesmo sem saber o tipo exato.
        // Isso é polimorfismo em ação.
        public void ListarVeiculos()
        {
            if (_veiculos.Count == 0)
            {
                Console.WriteLine("\n  Nenhum veículo cadastrado no pátio.");
                return;
            }

            Console.WriteLine($"\n══ Veículos no Pátio ({_veiculos.Count}) ══");
            for (int i = 0; i < _veiculos.Count; i++)
            {
                Console.WriteLine($"\n  #{i + 1}");
                _veiculos[i].ExibirDados(); // Polimorfismo: chama o método correto de cada tipo
                Console.WriteLine("  ──────────────────────────────────────");
            }
        }

        // PILAR: POLIMORFISMO + ENCAPSULAMENTO
        // Filtra a lista interna por tipo concreto usando o operador 'is',
        // sem expor a lista diretamente para quem chama o método.
        public void ListarPorTipo<T>() where T : Veiculo
        {
            var filtrados = _veiculos.Where(v => v is T).ToList();

            if (filtrados.Count == 0)
            {
                Console.WriteLine($"\n  Nenhum veículo do tipo solicitado encontrado.");
                return;
            }

            string nomeTipo = typeof(T).Name;
            Console.WriteLine($"\n══ {nomeTipo}s no Pátio ({filtrados.Count}) ══");
            for (int i = 0; i < filtrados.Count; i++)
            {
                Console.WriteLine($"\n  #{i + 1}");
                filtrados[i].ExibirDados();
                Console.WriteLine("  ──────────────────────────────────────");
            }
        }

        public int TotalVeiculos() => _veiculos.Count;
    }
}
