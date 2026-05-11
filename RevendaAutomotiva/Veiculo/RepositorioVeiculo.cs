// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
namespace RevendaAutomotiva;
public class RepositorioVeiculo
{
    private List<Veiculo> veiculos = new List<Veiculo>();

    public void CadastrarVeiculo(Veiculo veiculo)
    {
         if (!Validacoes.ValidarPlaca(veiculo.Placa))
    {
        throw new ArgumentException("A placa informada é inválida.");
    }
        veiculos.Add(veiculo);
    }

    public List<Veiculo> ListarTodos()
    {
        return veiculos;
    }

    public Veiculo? SelecionarPorPlaca(string placa)
    {
        return veiculos.FirstOrDefault(v => v.Placa == placa);
    }
    public void RemoverVeiculo(string placa)
    {
        var veiculo = SelecionarPorPlaca(placa);
        if (veiculo != null)
            veiculos.Remove(veiculo);
    }

    public List<T> ListarPorTipo<T>() where T : Veiculo
    {
        return veiculos.OfType<T>().ToList();
    }

    public int TotalVeiculos() => veiculos.Count;

    public void Adicionar(Veiculo v) => veiculos.Add(v);

}
