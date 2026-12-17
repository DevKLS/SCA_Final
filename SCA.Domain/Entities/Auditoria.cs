
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class Auditoria
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Operacao { get; set; } = string.Empty;

    public DateTime DataHora { get; set; }
        = DateTime.UtcNow;

    [Required]
    [StringLength(1000)]
    public string Detalhes { get; set; } = string.Empty;

    [StringLength(450)]
    public string? UsuarioId { get; set; }
}