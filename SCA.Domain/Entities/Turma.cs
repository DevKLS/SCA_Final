
using System.ComponentModel.DataAnnotations;
using SCA.Domain.Enums;

namespace SCA.Domain.Entities;

public class Turma
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    // Novos campos estruturados de horário.
    public DayOfWeek DiaSemana { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFim { get; set; }

    [Required, StringLength(100)]
    public string Local { get; set; } = string.Empty;

    [Range(10, 50)]
    public int Capacidade { get; set; } = 50;

    public StatusTurma Status { get; set; } = StatusTurma.Planejada;

    public int DisciplinaId { get; set; }

    public Disciplina Disciplina { get; set; } = null!;

    public int ProfessorId { get; set; }

    public Professor Professor { get; set; } = null!;

    public int PeriodoAcademicoId { get; set; }

    public PeriodoAcademico PeriodoAcademico { get; set; } = null!;

    public ICollection<Matricula> Matriculas { get; set; }
        = new List<Matricula>();
}