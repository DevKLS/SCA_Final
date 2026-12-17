
using SCA.Domain.Entities;
using SCA.Domain.Exceptions;

namespace SCA.Domain.Services;

public static class ValidadorPrazoLancamento
{
    public static void Validar(
        PrazoLancamento prazo,
        DateTime dataHoraLancamento)
    {
        if (prazo is null)
        {
            throw new RegraNegocioException(
                "Não existe prazo cadastrado para este lançamento."
            );
        }

        if (!prazo.Ativo)
        {
            throw new RegraNegocioException(
                "O prazo para lançamento está desativado."
            );
        }

        if (prazo.PeriodoAcademico is null)
        {
            throw new RegraNegocioException(
                "O prazo não possui período acadêmico associado."
            );
        }

        prazo.Validar();

        if (dataHoraLancamento.Date <
            prazo.PeriodoAcademico.DataInicio.Date ||
            dataHoraLancamento.Date >
            prazo.PeriodoAcademico.DataFim.Date)
        {
            throw new RegraNegocioException(
                "O lançamento está fora do período acadêmico."
            );
        }

        if (!prazo.EstaDentroDoPrazo(dataHoraLancamento))
        {
            throw new RegraNegocioException(
                $"O prazo para lançamento de {prazo.Tipo} foi encerrado."
            );
        }
    }
}
