// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
namespace RevendaAutomotiva;
public class RepositorioPessoas
{
    private List<Pessoa> pessoas = new List<Pessoa>();

    public void CadastrarPessoa(Pessoa pessoa)
    {
         if (!Validacoes.ValidarCpf(pessoa.CPF))
    {
        throw new ArgumentException("O CPF informado é inválido.");
    }
        pessoas.Add(pessoa);
    }

    public List<Pessoa> SelecionarTodos()
    {
        return pessoas;
    }

    public Pessoa? SelecionarPorCpf(string cpf)
    {
        return pessoas.FirstOrDefault(p => p.CPF == cpf);
    }

    public Pessoa? SelecionarPorMatricula(string matricula)
    {
        var vendedores = SelecionarTodos().OfType<Vendedor>().ToList();
        return vendedores.FirstOrDefault(p => p.Matricula == matricula);
    }

    public bool CpfJaExiste(string cpf, string cpfOriginal)
    {
        return pessoas.Exists(l => l.CPF == cpf && l.CPF != cpfOriginal);
    }

    

    public void RemoverPessoa(string cpf)
    {
        var pessoa = SelecionarPorCpf(cpf);
        if (pessoa != null)
            pessoas.Remove(pessoa);
    }
}
