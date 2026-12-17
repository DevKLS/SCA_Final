using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SCA.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(150)]
    public string NomeCompleto { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;
    public int? AlunoId { get; set; }
    public int? ProfessorId { get; set; }
}
