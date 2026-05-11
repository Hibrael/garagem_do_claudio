// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

namespace RevendaAutomotiva;

public class TelaPrincipal
{

    public static void MostrarMenu()
    {
            Console.Clear();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("|         Garagem do KikonZ        |");
            Console.WriteLine("----------------------------------------");

            Console.WriteLine();

            Console.WriteLine("1 - Controle de Clientes");
            Console.WriteLine("2 - Controle de Vendedores");
            Console.WriteLine("3 - Controle de Veículos");
            Console.WriteLine("4 - Transações");
            Console.WriteLine("5 - Sair");

    }
}