// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
namespace RevendaAutomotiva;

public class Vendedor : Pessoa
{
    public string Matricula { get; set; }

    public Vendedor() { } 
    public Vendedor(
        string nome,
        string cpf,
        string telefone,
        string matricula
    ) : base(nome, cpf, telefone)
    {
        Matricula = matricula;
    }
    public override void ExibirDados()
    {
        base.ExibirDados();
    }
}