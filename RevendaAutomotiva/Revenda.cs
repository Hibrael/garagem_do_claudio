// Autores: [COLOQUE O NOME DOS PARTICIPANTES AQUI]

namespace RevendaAutomotiva
{
    public class Revenda
    {
        public string Nome { get; set; }
        public string CNPJ { get; set; }
        public string Endereco { get; set; }
        public string Telefone { get; set; }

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
                _veiculos[i].ExibirDados();
                Console.WriteLine("  ──────────────────────────────────────");
            }
        }

        public int TotalVeiculos() => _veiculos.Count;
    }
}
