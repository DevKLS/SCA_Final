
using System.ComponentModel.DataAnnotations;
using SCA.Domain.Enums;

namespace SCA.Domain.Entities;

public class Avaliacao
{
    public int Id { get; set; }

    public TipoAvaliacao Tipo { get; set; }

    [Range(typeof(decimal), "0", "10")]
    public decimal Nota { get; set; }

    public DateTime DataLancamento { get; set; }
        = DateTime.UtcNow;

    public int MatriculaId { get; set; }

    public Matricula Matricula { get; set; } = null!;
}