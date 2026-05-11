// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
namespace RevendaAutomotiva;

public abstract class Pessoa
{
    public string Nome { get; set; }
    public string CPF { get; set; }
    public string Telefone { get; set; }

    public Pessoa() { }
    protected Pessoa(
        string nome,
        string cpf,
        string telefone
    )
    {
        Nome = nome;
        CPF = cpf;
        Telefone = telefone;
    }

    public virtual void ExibirDados()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"CPF: {CPF}");
        Console.WriteLine($"Telefone: {Telefone}");
    }
}