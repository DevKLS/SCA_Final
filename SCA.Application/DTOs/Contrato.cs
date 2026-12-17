using SCA.Domain.Exceptions;
using System.Globalization;
namespace SCA.Application.DTOs;

public record Acesso(string UsuarioId, string Perfil, int? AlunoId = null, int? ProfessorId = null)
{
    public bool Permite(params string[] perfis) => Perfil == "Admin" || perfis.Contains(Perfil);
    public void Exigir(params string[] perfis)
    {
        if(!Permite(perfis)) throw new UnauthorizedAccessException("Perfil sem permissão.");
    }
}
public record Campo(string Chave, string Rotulo, string Tipo = "text", bool Obrigatorio = true, string[]? Opcoes = null);
public record Acao(string Codigo, string Titulo, string[] Perfis, Campo[] Campos);
public record Modulo(string Codigo, string Titulo, string[] Perfis, Acao[] Acoes);
public record Tabela(string[] Colunas, List<string[]> Linhas);
public class Entrada(Dictionary<string,string> valores)
{
    public string Texto(string chave, int max = 150, int min = 1)
    {
        var s = valores.GetValueOrDefault(chave,"").Trim();
        if(s.Length < min || s.Length > max) throw new RegraNegocioException($"{chave}: informe de {min} a {max} caracteres.");
        return s;
    }
    public string? Opcional(string k, int max = 150) => Texto(k,max,0) is var s && s != "" ? s : null;
    public int Inteiro(string k, int min=1, int max=int.MaxValue)
    {
        if(!int.TryParse(Texto(k),out var n) || n<min || n>max) throw new RegraNegocioException($"{k}: informe um número entre {min} e {max}.");
        return n;
    }
    public decimal Decimal(string k, decimal min, decimal max)
    {
        if(!decimal.TryParse(Texto(k).Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var n)||n<min||n>max)
            throw new RegraNegocioException($"{k}: valor inválido.");
        return n;
    }
    public DateTime Data(string k) => DateTime.TryParse(Texto(k),CultureInfo.InvariantCulture,DateTimeStyles.None,out var d)
        ? d : throw new RegraNegocioException($"{k}: data inválida.");
    public TimeOnly Hora(string k) => TimeOnly.TryParse(Texto(k),CultureInfo.InvariantCulture,DateTimeStyles.None,out var h)
        ? h : throw new RegraNegocioException($"{k}: horário inválido.");
    public T EnumValor<T>(string k) where T:struct,Enum =>
        Enum.TryParse<T>(Texto(k),true,out var e)&&Enum.IsDefined(e) ? e : throw new RegraNegocioException($"{k}: opção inválida.");
}
