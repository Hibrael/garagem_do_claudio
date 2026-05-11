// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
namespace RevendaAutomotiva;
public class Cliente : Pessoa
{
    public string Endereco { get; set; }

     public Cliente() { }
    public Cliente(
        string nome,
        string cpf,
        string telefone,
        string endereco
    ) : base(nome, cpf, telefone)
    {
        Endereco = endereco;
    }

    public override void ExibirDados()
    {
        base.ExibirDados();

        Console.WriteLine($"Endereço: {Endereco}");
    }
}
