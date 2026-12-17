
using SCA.Domain.Entities;
using SCA.Domain.Enums;
using SCA.Domain.Exceptions;

namespace SCA.Domain.Services;

public static class CalculadoraResultadoAcademico
{
    private const decimal MediaAprovacaoDireta = 7.0m;
    private const decimal MediaMinimaP3 = 5.0m;
    private const decimal MediaAprovacaoP3 = 6.0m;
    private const decimal FrequenciaMinima = 75.0m;

    // RN-07, RN-08 e RN-09
    // Calcula a média de P1 e P2.
    public static decimal CalcularMediaP1P2(
        IEnumerable<Avaliacao> avaliacoes)
    {
        if (avaliacoes is null)
            throw new RegraNegocioException(
                "A lista de avaliações não pode ser nula."
            );

        var lista = avaliacoes.ToList();

        var p1 = lista.Where(a =>
            a.Tipo == TipoAvaliacao.P1).ToList();

        var p2 = lista.Where(a =>
            a.Tipo == TipoAvaliacao.P2).ToList();

        if (p1.Count != 1 || p2.Count != 1)
        {
            throw new RegraNegocioException(
                "Deve existir exatamente uma avaliação P1 e uma P2."
            );
        }

        if (p1[0].Nota < 0 || p1[0].Nota > 10 ||
            p2[0].Nota < 0 || p2[0].Nota > 10)
        {
            throw new RegraNegocioException(
                "As notas devem estar entre 0 e 10."
            );
        }

        return Math.Round(
            (p1[0].Nota + p2[0].Nota) / 2m,
            2,
            MidpointRounding.AwayFromZero
        );
    }

    // RN-07 a RN-11
    // Determina o resultado acadêmico.
    public static ResultadoAcademico CalcularResultado(
        IEnumerable<Avaliacao> avaliacoes,
        decimal percentualFrequencia,
        decimal? mediaFinalP3 = null)
    {
        if (avaliacoes is null)
            throw new RegraNegocioException(
                "A lista de avaliações não pode ser nula."
            );

        if (percentualFrequencia < 0 ||
            percentualFrequencia > 100)
        {
            throw new RegraNegocioException(
                "A frequência deve estar entre 0 e 100."
            );
        }

        if (mediaFinalP3.HasValue &&
            (mediaFinalP3.Value < 0 ||
             mediaFinalP3.Value > 10))
        {
            throw new RegraNegocioException(
                "A média final deve estar entre 0 e 10."
            );
        }

        var lista = avaliacoes.ToList();

        var p3 = lista.Where(a =>
            a.Tipo == TipoAvaliacao.P3).ToList();

        if (p3.Count > 1)
        {
            throw new RegraNegocioException(
                "Não pode existir mais de uma avaliação P3."
            );
        }

        // RN-11: frequência mínima de 75%.
        if (percentualFrequencia < FrequenciaMinima)
            return ResultadoAcademico.ReprovadoPorFrequencia;

        decimal media = CalcularMediaP1P2(lista);

        // RN-09: média inferior a 5.
        if (media < MediaMinimaP3)
            return ResultadoAcademico.ReprovadoPorNota;

        // RN-07: aprovação direta.
        if (media >= MediaAprovacaoDireta)
            return ResultadoAcademico.Aprovado;

        // RN-08: necessidade de P3.
        if (!mediaFinalP3.HasValue)
            return ResultadoAcademico.EmAndamento;

        // RN-10: resultado após P3.
        return mediaFinalP3.Value >= MediaAprovacaoP3
            ? ResultadoAcademico.Aprovado
            : ResultadoAcademico.ReprovadoPorNota;
    }
}
