// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

namespace RevendaAutomotiva;

public class Program
{
    static void Main()
    {
        var repoPessoas = new RepositorioPessoas();
        var repoVeiculo = new RepositorioVeiculo();

        var telaCliente = new TelaCliente(repoPessoas);
        var telaVendedor = new TelaVendedor(repoPessoas);
        var telaVeiculo = new TelaVeiculo(repoVeiculo);
        var telaTransacao = new TelaTransacao(repoPessoas, repoVeiculo);

        int opcao;

        TelaPrincipal.Intruducao();
        do
        {
            TelaPrincipal.MostrarMenu();
            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: telaCliente.MostrarMenu(); break;
                case 2: telaVendedor.MostrarMenu(); break;
                case 3: telaVeiculo.MostrarMenu(); break;
                case 4: telaTransacao.MostrarMenu(); break;
            }

        } while (opcao != 5);
    }
}
