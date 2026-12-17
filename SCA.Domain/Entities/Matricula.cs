
using System.ComponentModel.DataAnnotations;
using SCA.Domain.Enums;

namespace SCA.Domain.Entities;

public class Matricula
{
    public int Id { get; set; }

    public DateTime DataInscricao { get; set; }
        = DateTime.UtcNow;

    public StatusMatricula Status { get; set; } = StatusMatricula.Ativa;

    [Range(0, 10)]
    public decimal? MediaFinal { get; set; }

    [Range(0, 100)]
    public decimal PercentualFrequencia { get; set; }

    public bool Excluido { get; set; }

    public int AlunoId { get; set; }
    public Aluno Aluno { get; set; } = null!;

    public int TurmaId { get; set; }
    public Turma Turma { get; set; } = null!;

    public ICollection<Avaliacao> Avaliacoes { get; set; }
        = new List<Avaliacao>();

    public Frequencia? Frequencia { get; set; }
}