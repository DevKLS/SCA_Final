
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class AfastamentoProfessor
{
    public int Id { get; set; }

    [Required]
    public DateTime DataInicio { get; set; }

    [Required]
    public DateTime DataFim { get; set; }

    [Required]
    [StringLength(250)]
    public string Motivo { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Situacao { get; set; } = "Ativo";

    public int ProfessorId { get; set; }

    public Professor Professor { get; set; } = null!;

    public void ValidarDatas()
    {
        if (DataFim.Date < DataInicio.Date)
        {
            throw new ArgumentException(
                "A data final não pode ser anterior à inicial."
            );
        }

        if (string.IsNullOrWhiteSpace(Motivo))
        {
            throw new ArgumentException(
                "O motivo do afastamento é obrigatório."
            );
        }
    }

    public bool VerificarVigencia(DateTime data)
    {
        return Situacao == "Ativo" &&
               data.Date >= DataInicio.Date &&
               data.Date <= DataFim.Date;
    }

    public bool SobrepoePeriodo(
        DateTime inicio,
        DateTime fim)
    {
        return Situacao == "Ativo" &&
               DataInicio.Date <= fim.Date &&
               DataFim.Date >= inicio.Date;
    }
}