
using System.ComponentModel.DataAnnotations;
using SCA.Domain.Enums;
using SCA.Domain.Exceptions;

namespace SCA.Domain.Entities;

public class PeriodoAcademico
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Descricao { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime DataFim { get; set; }

    public StatusPeriodoAcademico Status { get; set; }
        = StatusPeriodoAcademico.Planejado;

    public ICollection<Turma> Turmas { get; set; }
        = new List<Turma>();

    public void ValidarDatas()
    {
        if (DataFim.Date <= DataInicio.Date)
        {
            throw new RegraNegocioException(
                "A data final não pode ser anterior à data inicial."
            );
        }
    }

    public void Abrir()
    {
        ValidarDatas();

        if (Status != StatusPeriodoAcademico.Planejado)
        {
            throw new RegraNegocioException(
                "Somente períodos planejados podem ser abertos."
            );
        }

        Status = StatusPeriodoAcademico.Aberto;
    }

    public void Encerrar()
    {
        if (Status != StatusPeriodoAcademico.Aberto)
        {
            throw new RegraNegocioException(
                "Somente períodos abertos podem ser encerrados."
            );
        }

        Status = StatusPeriodoAcademico.Encerrado;
    }

    public void Cancelar()
    {
        if (Status == StatusPeriodoAcademico.Encerrado)
        {
            throw new RegraNegocioException(
                "Um período encerrado não pode ser cancelado."
            );
        }

        if (Status == StatusPeriodoAcademico.Cancelado)
        {
            throw new RegraNegocioException(
                "O período já está cancelado."
            );
        }

        Status = StatusPeriodoAcademico.Cancelado;
    }

    public bool EstaVigente(DateTime data)
    {
        return Status == StatusPeriodoAcademico.Aberto &&
               data.Date >= DataInicio.Date &&
               data.Date <= DataFim.Date;
    }
}