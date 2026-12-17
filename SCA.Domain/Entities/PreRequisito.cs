
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class PreRequisito
{
    public int Id { get; set; }

    [Required]
    public int DisciplinaId { get; set; }

    public Disciplina Disciplina { get; set; } = null!;

    [Required]
    public int DisciplinaRequisitoId { get; set; }

    public Disciplina DisciplinaRequisito { get; set; } = null!;
}
