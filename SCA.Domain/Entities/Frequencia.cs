
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class Frequencia
{
    public int Id { get; set; }

    [Range(0, int.MaxValue)]
    public int TotalAulas { get; set; }

    [Range(0, int.MaxValue)]
    public int AulasPresentes { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal PercentualPresenca { get; set; }

    public DateTime DataAtualizacao { get; set; }
        = DateTime.UtcNow;

    public int MatriculaId { get; set; }

    public Matricula Matricula { get; set; } = null!;

    public decimal CalcularPercentual()
    {
        if (TotalAulas <= 0)
            return 0;

        return Math.Round(
            (decimal)AulasPresentes / TotalAulas * 100,
            2
        );
    }

    public void RegistrarPresenca(bool presente)
    {
        TotalAulas++;

        if (presente)
            AulasPresentes++;

        PercentualPresenca = CalcularPercentual();
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool VerificarFrequenciaMinima(decimal minimo = 75)
    {
        return PercentualPresenca >= minimo;
    }
}