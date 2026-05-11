// Autores: Hibrael Andre Cidade Xavier, Enzo Rosa, Álvaro Feltrin
using System.Text.RegularExpressions;

namespace RevendaAutomotiva;

public static class Validacoes
    {
        public static bool ValidarPlaca(string placa)
        {
            return Regex.IsMatch(placa, @"^[a-zA-Z]{3}[0-9][a-zA-Z0-9][0-9]{2}$");
        }

        public static bool ValidarTelefone(string telefone)
            {
                if (string.IsNullOrWhiteSpace(telefone)) return false;

                string padrao = @"^((?\d{2})?\s?)?(9?\d{4}-?\d{4})$";

                return Regex.IsMatch(telefone, padrao);
            }

        public static bool ValidarCpf(string cpf)
        {
            return Regex.IsMatch(cpf, @"^\d{11}$");
        }
    }
