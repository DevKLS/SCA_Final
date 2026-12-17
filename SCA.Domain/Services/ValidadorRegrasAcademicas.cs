
using SCA.Domain.Entities;
using SCA.Domain.Enums;
using SCA.Domain.Exceptions;

namespace SCA.Domain.Services;

public static class ValidadorRegrasAcademicas
{
    private const int CapacidadeMaximaInstitucional = 50;
    private const int CapacidadeMinimaTurma = 10;
    private const int LimiteCreditos = 25;
    private const int MinimoAlunosConfirmacao = 10;

    // RN-01: Pré-requisitos.
    public static void ValidarPreRequisitos(
        Aluno aluno,
        Disciplina disciplina)
    {
        foreach (var requisito in disciplina.PreRequisitos)
        {
            bool aprovado = aluno.Matriculas.Any(m =>
                !m.Excluido &&
                m.Status == StatusMatricula.Aprovada &&
                m.Turma.DisciplinaId ==
                    requisito.DisciplinaRequisitoId);

            if (!aprovado)
                throw new RegraNegocioException(
                    $"Pré-requisito não cumprido para {disciplina.Nome}."
                );
        }
    }

    // RN-02: Limite de 25 créditos.
    public static void ValidarLimiteCreditos(
        Aluno aluno,
        Disciplina novaDisciplina,
        int periodoAcademicoId)
    {
        int creditosAtuais = aluno.Matriculas
            .Where(m =>
                !m.Excluido &&
                m.Status == StatusMatricula.Ativa &&
                m.Turma.PeriodoAcademicoId == periodoAcademicoId)
            .Sum(m => m.Turma.Disciplina.Creditos);

        if (creditosAtuais + novaDisciplina.Creditos > LimiteCreditos)
            throw new RegraNegocioException(
                "O limite de 25 créditos por período foi ultrapassado."
            );
    }

    // RN-03: Capacidade da turma.
    public static void ValidarLimiteAlunos(Turma turma)
    {
        if (turma.Capacidade < CapacidadeMinimaTurma ||
            turma.Capacidade > CapacidadeMaximaInstitucional)
            throw new RegraNegocioException(
                "A capacidade deve estar entre 10 e 50 alunos."
            );

        int quantidade = turma.Matriculas.Count(m =>
            !m.Excluido &&
            m.Status == StatusMatricula.Ativa);

        if (quantidade >= turma.Capacidade)
            throw new RegraNegocioException(
                "A turma atingiu sua capacidade máxima."
            );
    }

    // Impedir matrícula duplicada.
    public static void ValidarMatriculaDuplicada(
        Aluno aluno,
        Turma turma)
    {
        bool duplicada = turma.Matriculas.Any(m =>
            !m.Excluido &&
            m.AlunoId == aluno.Id &&
            m.Status == StatusMatricula.Ativa);

        if (duplicada)
            throw new RegraNegocioException(
                "O aluno já possui matrícula ativa nesta turma."
            );
    }

    // RN-04: Mínimo de alunos.
    public static void ValidarConfirmacaoTurma(Turma turma)
    {
        int quantidade = turma.Matriculas.Count(m =>
            !m.Excluido &&
            m.Status == StatusMatricula.Ativa);

        if (quantidade < MinimoAlunosConfirmacao)
            throw new RegraNegocioException(
                "São necessários pelo menos 10 alunos para confirmar a turma."
            );
    }

    // RN-05: Habilitação do professor.
    public static void ValidarProfessorHabilitado(
        Professor professor,
        Disciplina disciplina)
    {
        if (!professor.Ativo || professor.Excluido)
            throw new RegraNegocioException(
                "O professor não está ativo."
            );

        bool habilitado = professor.DisciplinasHabilitadas
            .Any(pd => pd.DisciplinaId == disciplina.Id);

        if (!habilitado)
            throw new RegraNegocioException(
                $"O professor não está habilitado para {disciplina.Nome}."
            );
    }

    // RN-06: Afastamento.
    public static void ValidarAfastamentoProfessor(
        Professor professor,
        PeriodoAcademico periodo)
    {
        bool afastado = professor.Afastamentos.Any(a =>
            a.Situacao == "Ativo" &&
            a.DataInicio.Date <= periodo.DataFim.Date &&
            a.DataFim.Date >= periodo.DataInicio.Date);

        if (afastado)
            throw new RegraNegocioException(
                "O professor possui afastamento neste período."
            );
    }

    // Verificar disponibilidade.
    public static void ValidarDisponibilidadeProfessor(
        Professor professor,
        DayOfWeek dia,
        TimeOnly inicio,
        TimeOnly fim)
    {
        if (inicio >= fim)
            throw new RegraNegocioException(
                "O horário inicial deve ser anterior ao final."
            );

        bool disponivel = professor.Disponibilidades.Any(d =>
            d.ContemHorario(dia, inicio, fim));

        if (!disponivel)
            throw new RegraNegocioException(
                "O professor não possui disponibilidade neste horário."
            );
    }


    // RN-07: Impedir conflitos de horários do professor.
    public static void ValidarConflitoHorarioProfessor(
        Professor professor,
        Turma novaTurma)
    {
        bool conflito = professor.Turmas.Any(t =>
            t.Id != novaTurma.Id &&
            t.PeriodoAcademicoId == novaTurma.PeriodoAcademicoId &&
            t.Status != StatusTurma.Cancelada && t.Status != StatusTurma.Encerrada &&
            t.DiaSemana == novaTurma.DiaSemana &&
            t.HoraInicio < novaTurma.HoraFim &&
            novaTurma.HoraInicio < t.HoraFim);

        if (novaTurma.HoraInicio >= novaTurma.HoraFim)
        {
            throw new RegraNegocioException(
                "O horário inicial deve ser anterior ao horário final."
            );
        }

        if (conflito)
        {
            throw new RegraNegocioException(
                $"O professor {professor.Nome} já possui uma turma " +
                "com conflito de horário."
            );
        }
    }

}