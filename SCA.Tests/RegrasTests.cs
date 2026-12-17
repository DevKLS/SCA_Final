using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SCA.Application.DTOs;
using SCA.Application.Services;
using SCA.Domain.Entities;
using SCA.Domain.Enums;
using SCA.Domain.Exceptions;
using SCA.Domain.Services;
using SCA.Infrastructure.Data;
using SCA.Infrastructure.Repositories;
namespace SCA.Tests;

public class RegrasTests
{
    private static Avaliacao[] Provas(decimal p1,decimal p2)=>[new(){Tipo=TipoAvaliacao.P1,Nota=p1},new(){Tipo=TipoAvaliacao.P2,Nota=p2}];
    [Theory]
    [InlineData(7,7,75,ResultadoAcademico.Aprovado)]
    [InlineData(8,8,74,ResultadoAcademico.ReprovadoPorFrequencia)]
    [InlineData(4,5,100,ResultadoAcademico.ReprovadoPorNota)]
    [InlineData(5,5,100,ResultadoAcademico.EmAndamento)]
    [InlineData(6,6,100,ResultadoAcademico.EmAndamento)]
    public void Resultado(decimal p1,decimal p2,decimal frequencia,ResultadoAcademico esperado)
        => Assert.Equal(esperado,CalculadoraResultadoAcademico.CalcularResultado(Provas(p1,p2),frequencia));
    [Theory]
    [InlineData(6,ResultadoAcademico.Aprovado)]
    [InlineData(5.99,ResultadoAcademico.ReprovadoPorNota)]
    public void ResultadoFinal(decimal final,ResultadoAcademico esperado)
        => Assert.Equal(esperado,CalculadoraResultadoAcademico.CalcularResultado(Provas(6,6),75,final));
    [Fact] public void CPFValidoEInvalido(){Assert.True(ValidadorCPF.Validar("529.982.247-25"));Assert.False(ValidadorCPF.Validar("11111111111"));}
    [Fact] public void Frequencia(){var f=new Frequencia{TotalAulas=20,AulasPresentes=15};Assert.Equal(75m,f.CalcularPercentual());}
    [Fact] public void PrazoExpirado()
    {
        var hoje=DateTime.Now;
        var p=new PeriodoAcademico{DataInicio=hoje.AddDays(-2),DataFim=hoje.AddDays(2),Status=StatusPeriodoAcademico.Aberto};
        Assert.Throws<RegraNegocioException>(()=>ValidadorPrazoLancamento.Validar(new PrazoLancamento{PeriodoAcademico=p,DataLimite=hoje.AddHours(-1)},hoje));
    }
    [Fact] public void LimiteEPreRequisito()
    {
        var d=new Disciplina{Id=2,Creditos=5,PreRequisitos=[new(){DisciplinaRequisitoId=1}]};
        var aluno=new Aluno{Id=1,Matriculas=[new(){Status=StatusMatricula.Ativa,Turma=new(){PeriodoAcademicoId=1,Disciplina=new(){Creditos=21}}}]};
        Assert.Throws<RegraNegocioException>(()=>ValidadorRegrasAcademicas.ValidarLimiteCreditos(aluno,d,1));
        Assert.Throws<RegraNegocioException>(()=>ValidadorRegrasAcademicas.ValidarPreRequisitos(aluno,d));
        var turma=new Turma{Capacidade=50,Matriculas=Enumerable.Range(1,50).Select(i=>new Matricula{AlunoId=i,Status=StatusMatricula.Ativa}).ToList()};
        Assert.Throws<RegraNegocioException>(()=>ValidadorRegrasAcademicas.ValidarLimiteAlunos(turma));
    }
    [Fact] public void FluxoCompletoComBancoRelacional()
    {
        using var connection=new SqliteConnection("Data Source=:memory:");connection.Open();
        using var db=new ScaDbContext(new DbContextOptionsBuilder<ScaDbContext>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        var sca=new ScaService(new Repositorio(db));var admin=new Acesso("teste","Admin");
        void Op(string m,string o,params string[] v)=>sca.Executar(m,o,Enumerable.Range(0,v.Length/2).ToDictionary(i=>v[2*i],i=>v[2*i+1]),admin);
        var p=new Professor{Matricula="P1",Nome="Docente Teste",Titulacao="Mestre"};
        var d=new Disciplina{Codigo="D1",Nome="Programação",Creditos=5,CargaHoraria=80};
        var periodo=new PeriodoAcademico{Codigo="2026-2",Nome="Semestre",DataInicio=DateTime.Today.AddDays(-2),DataFim=DateTime.Today.AddDays(4),Status=StatusPeriodoAcademico.Aberto};
        db.AddRange(p,d,periodo);db.SaveChanges();
        db.AddRange(new ProfessorDisciplina{ProfessorId=p.Id,DisciplinaId=d.Id},new DisponibilidadeProfessor{ProfessorId=p.Id,DiaSemana=DayOfWeek.Monday,HoraInicio=new(8,0),HoraFim=new(12,0)});
        for(int i=0;i<11;i++)db.Alunos.Add(new Aluno{MatriculaAcademica="A"+i,Nome="Aluno Teste "+i,CPF=i.ToString("D11")});
        db.SaveChanges();
        Op("periodos","prazo","periodo",periodo.Id.ToString(),"tipo","Avaliacao","limite",DateTime.Now.AddDays(1).ToString("s"));
        Op("periodos","prazo","periodo",periodo.Id.ToString(),"tipo","Frequencia","limite",DateTime.Now.AddDays(1).ToString("s"));
        Op("turmas","criar","codigo","T1","nome","Turma Teste","disciplina",d.Id.ToString(),"professor",p.Id.ToString(),"periodo",periodo.Id.ToString(),"dia","Monday","inicio","08:00","fim","10:00","local","Sala 1","capacidade","10");
        var t=db.Turmas.Single();var tid=t.Id.ToString();
        Assert.Throws<RegraNegocioException>(()=>Op("turmas","confirmar","id",tid));
        var ids=db.Alunos.OrderBy(a=>a.Id).Select(a=>a.Id).ToList();
        foreach(var id in ids.Take(10))Op("matriculas","criar","aluno",id.ToString(),"turma",tid);
        Assert.Throws<RegraNegocioException>(()=>Op("matriculas","criar","aluno",ids.Last().ToString(),"turma",tid));
        Assert.Throws<RegraNegocioException>(()=>Op("matriculas","criar","aluno",ids[0].ToString(),"turma",tid));
        Op("turmas","confirmar","id",tid);
        Assert.Equal(StatusTurma.Aberta,db.Turmas.Single().Status);
        var m=db.Matriculas.First();var mid=m.Id.ToString();
        Assert.Throws<UnauthorizedAccessException>(()=>sca.Executar("matriculas","nota",new(){{"matricula",mid},{"tipo","P1"},{"nota","9"}},new Acesso("a","Aluno",m.AlunoId)));
        Op("matriculas","nota","matricula",mid,"tipo","P1","nota","6");
        Op("matriculas","nota","matricula",mid,"tipo","P2","nota","6");
        Op("matriculas","nota","matricula",mid,"tipo","P3","nota","8");
        Op("matriculas","frequencia","matricula",mid,"total","20","presentes","15");
        Op("matriculas","finalizar","matricula",mid);
        Assert.Equal(StatusMatricula.Aprovada,db.Matriculas.Single(x=>x.Id==m.Id).Status);
        Assert.Equal(7m,db.Matriculas.Single(x=>x.Id==m.Id).MediaFinal);
        Assert.Single(sca.Inscricoes(new Acesso("a","Aluno",m.AlunoId),true).Linhas);
        Assert.Empty(sca.Inscricoes(new Acesso("b","Aluno",ids.Last()),true).Linhas);
        Assert.True(db.Auditorias.Count()>=16);
    }
}
