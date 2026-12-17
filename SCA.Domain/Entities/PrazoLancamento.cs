
using System.ComponentModel.DataAnnotations;
using SCA.Domain.Enums;
using SCA.Domain.Exceptions;

namespace SCA.Domain.Entities;

public class PrazoLancamento
{
    public int Id { get; set; }

    public TipoLancamento Tipo { get; set; }

    [Required]
    public DateTime DataLimite { get; set; }

    public bool Ativo { get; set; } = true;

    public int PeriodoAcademicoId { get; set; }

    public PeriodoAcademico PeriodoAcademico { get; set; } = null!;

    public bool EstaDentroDoPrazo(DateTime dataHora)
    {
        if (!Ativo || PeriodoAcademico is null)
            return false;

        if (PeriodoAcademico.Status !=
            StatusPeriodoAcademico.Aberto)
            return false;

        return dataHora <= DataLimite &&
               dataHora.Date >= PeriodoAcademico.DataInicio.Date &&
               dataHora.Date <= PeriodoAcademico.DataFim.Date;
    }

    public void Validar()
    {
        if (DataLimite == default)
        {
            throw new RegraNegocioException(
                "A data limite do lançamento é obrigatória."
            );
        }

        if (PeriodoAcademico is null)
        {
            throw new RegraNegocioException(
                "O prazo precisa estar associado a um período acadêmico."
            );
        }

        if (DataLimite.Date < PeriodoAcademico.DataInicio.Date ||
            DataLimite.Date > PeriodoAcademico.DataFim.Date)
        {
            throw new RegraNegocioException(
                "A data limite precisa estar dentro do período acadêmico."
            );
        }
    }
}
