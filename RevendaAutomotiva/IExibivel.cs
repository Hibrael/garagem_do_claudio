// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin

// PILAR: ABSTRAÇÃO
// A interface IExibivel define um contrato que garante que qualquer classe
// que a implemente terá obrigatoriamente o método ExibirDados().
// Ela expõe O QUE o objeto deve fazer, sem dizer COMO ele faz.

namespace RevendaAutomotiva
{
    public interface IExibivel
    {
        void ExibirDados();
    }
}
