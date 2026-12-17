
namespace SCA.Domain.Services;

public static class ValidadorCPF
{
    public static bool Validar(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        cpf = new string(cpf.Where(char.IsDigit).ToArray());

        if (cpf.Length != 11)
            return false;

        if (cpf.Distinct().Count() == 1)
            return false;

        int[] pesosPrimeiroDigito =
            { 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        int[] pesosSegundoDigito =
            { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        int soma = 0;

        for (int i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * pesosPrimeiroDigito[i];

        int resto = soma % 11;
        int primeiroDigito = resto < 2 ? 0 : 11 - resto;

        if (cpf[9] - '0' != primeiroDigito)
            return false;

        soma = 0;

        for (int i = 0; i < 10; i++)
            soma += (cpf[i] - '0') * pesosSegundoDigito[i];

        resto = soma % 11;
        int segundoDigito = resto < 2 ? 0 : 11 - resto;

        return cpf[10] - '0' == segundoDigito;
    }
}
