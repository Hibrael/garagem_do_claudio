// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

namespace RevendaAutomotiva;
public class RepositorioTransacoes
{
    private List<Transacao> _transacoes = new List<Transacao>();
    private int _proximoId = 1;

    public void Registrar(Transacao t)
    {
        t.Id = _proximoId++;
        t.Data = DateTime.Now;
        _transacoes.Add(t);
    }

    public List<Transacao> ListarTodas() => _transacoes;

    public List<Transacao> ListarVendas() => _transacoes.Where(t => t.Tipo == "Venda").ToList();

    public List<Transacao> ListarCompras() => _transacoes.Where(t => t.Tipo == "Compra").ToList();
}
