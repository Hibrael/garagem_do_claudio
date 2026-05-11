// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin 

namespace RevendaAutomotiva;

public class Transacao
{
    public int Id { get; set; }
    public DateTime Data { get; set; }
    public Veiculo Veiculo { get; set; }
    public Pessoa Cliente { get; set; } 
    public Pessoa Vendedor { get; set; } 
    public double Valor { get; set; }              
    public string Tipo { get; set; } 

    public void ExibirTransacao()
    {
        Console.WriteLine($"ID: {Id} | {Tipo} | Data: {Data.ToShortDateString()}");
        Console.WriteLine($"Veículo: {Veiculo.Modelo} ({Veiculo.Placa})");
        Console.WriteLine($"Cliente: {Cliente.Nome}");
        Console.WriteLine($"Vendedor: {Vendedor.Nome}");
        Console.WriteLine($"Valor:   {Valor:C2}");
    }
}