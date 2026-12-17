
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class HistoricoEscolar
{
    public int Id { get; set; }

    public DateTime DataSolicitacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataEmissao { get; set; }

    

    [Required]
    [StringLength(50)]
    public string Resultado { get; set; } = "Solicitado";

    [Required]
    public int AlunoId { get; set; }

    public Aluno Aluno { get; set; } = null!;
}
