
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class Aluno
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A matrícula é obrigatória.")]
    [StringLength(20)]
    public string MatriculaAcademica { get; set; } = string.Empty;

    public ICollection<HistoricoEscolar> SolicitacoesHistorico { get; set; } = new List<HistoricoEscolar>();

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [StringLength(14)]
    public string CPF { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [Phone]
    [StringLength(20)]
    public string? Telefone { get; set; }

    [StringLength(250)]
    public string? Endereco { get; set; }

    public DateTime? DataNascimento { get; set; }

    [StringLength(30)]
    public string Situacao { get; set; } = "Ativo";

    public bool Excluido { get; set; }

    public ICollection<Matricula> Matriculas { get; set; }
        = new List<Matricula>();
}