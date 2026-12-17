
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class Professor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A matrícula funcional é obrigatória.")]
    [StringLength(20)]
    public string Matricula { get; set; } = string.Empty;

    public ICollection<ProfessorDisciplina> DisciplinasHabilitadas
    { get; set; } = new List<ProfessorDisciplina>();

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Endereco { get; set; }

    [Phone]
    [StringLength(20)]
    public string? Telefone { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [Required]
    [StringLength(100)]
    public string Titulacao { get; set; } = string.Empty;

    public string? FormaContratacao { get; set; }

    [StringLength(1000)]
    public string? CurriculoResumido { get; set; }

    public bool Ativo { get; set; } = true;

    public bool Excluido { get; set; }

    public ICollection<Turma> Turmas { get; set; }
        = new List<Turma>();

    public ICollection<DisponibilidadeProfessor> Disponibilidades
    { get; set; } = new List<DisponibilidadeProfessor>();

    public ICollection<AfastamentoProfessor> Afastamentos
    { get; set; } = new List<AfastamentoProfessor>();
}