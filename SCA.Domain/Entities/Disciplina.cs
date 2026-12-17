
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class Disciplina
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O código é obrigatório.")]
    [StringLength(20)]
    public string Codigo { get; set; } = string.Empty;

    public ICollection<ProfessorDisciplina> ProfessoresHabilitados
    { get; set; } = new List<ProfessorDisciplina>();

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;

    [Range(1, 1000)]
    public int CargaHoraria { get; set; }

    [Range(1, 25)]
    public int Creditos { get; set; }

    [StringLength(1000)]
    public string? Descricao { get; set; }

    public bool Excluido { get; set; }

    public ICollection<Turma> Turmas { get; set; }
        = new List<Turma>();

    public ICollection<PreRequisito> PreRequisitos { get; set; }
        = new List<PreRequisito>();
}
