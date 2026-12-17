
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class ProfessorDisciplina
{
    public int Id { get; set; }

    [Required]
    public int ProfessorId { get; set; }

    public Professor Professor { get; set; } = null!;

    [Required]
    public int DisciplinaId { get; set; }

    public Disciplina Disciplina { get; set; } = null!;
}
