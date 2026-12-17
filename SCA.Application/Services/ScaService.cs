using System.ComponentModel.DataAnnotations;
using SCA.Application.DTOs;
using SCA.Application.Interfaces;
using SCA.Domain.Entities;
using SCA.Domain.Enums;
using SCA.Domain.Exceptions;
using SCA.Domain.Services;

namespace SCA.Application.Services;

public class ScaService(IRepositorio repo)
{
    private IQueryable<T> Q<T>() where T:class => repo.Consultar<T>();
    private static void Exigir(bool ok,string msg) { if(!ok) throw new RegraNegocioException(msg); }
    private static void Validar(object entidade) =>
        Validator.ValidateObject(entidade,new ValidationContext(entidade),true);
    private T Obter<T>(int id) where T:class => Q<T>().SingleOrDefault(PorId<T>(id)) ??
        throw new KeyNotFoundException($"{typeof(T).Name} {id} não encontrado.");
    // Os predicados abaixo são traduzíveis pelo EF; a sobrecarga genérica
    // usa uma expressão de propriedade, evitando reflexão dentro da consulta.
    private static System.Linq.Expressions.Expression<Func<T,bool>> PorId<T>(int id)
    {
        var p=System.Linq.Expressions.Expression.Parameter(typeof(T),"x");
        return System.Linq.Expressions.Expression.Lambda<Func<T,bool>>(
            System.Linq.Expressions.Expression.Equal(
                System.Linq.Expressions.Expression.Property(p,"Id"),
                System.Linq.Expressions.Expression.Constant(id)),p);
    }
    private Aluno AlunoAtivo(int id) { var a=Obter<Aluno>(id); Exigir(!a.Excluido,"Aluno excluído."); return a; }
    private Professor ProfessorAtivo(int id) { var p=Obter<Professor>(id); Exigir(p.Ativo&&!p.Excluido,"Professor inativo."); return p; }
    private Disciplina DisciplinaAtiva(int id) { var d=Obter<Disciplina>(id); Exigir(!d.Excluido,"Disciplina excluída."); return d; }
    private int IdAluno(Acesso a,Entrada e) => a.Perfil=="Aluno"
        ? a.AlunoId??throw new UnauthorizedAccessException("Usuário sem aluno vinculado.") : e.Inteiro("aluno");
    private int IdProfessor(Acesso a,Entrada e) => a.Perfil=="Professor"
        ? a.ProfessorId??throw new UnauthorizedAccessException("Usuário sem professor vinculado.") : e.Inteiro("professor");
    private void Propriedade(Acesso a,Matricula m)
    {
        if(a.Perfil=="Aluno" && a.AlunoId!=m.AlunoId) throw new UnauthorizedAccessException();
        if(a.Perfil=="Professor" && a.ProfessorId!=Obter<Turma>(m.TurmaId).ProfessorId) throw new UnauthorizedAccessException();
    }
    private void Prazo(Turma t,TipoLancamento tipo)
    {
        Exigir(t.Status==StatusTurma.Aberta,"Turma não confirmada ou encerrada.");
        var p=Q<PrazoLancamento>().SingleOrDefault(x=>x.PeriodoAcademicoId==t.PeriodoAcademicoId&&x.Tipo==tipo);
        Exigir(p!=null,"Prazo não cadastrado.");
        p!.PeriodoAcademico=Obter<PeriodoAcademico>(t.PeriodoAcademicoId);
        ValidadorPrazoLancamento.Validar(p,DateTime.Now);
    }
    public void Executar(string modulo,string acao, Dictionary<string,string> valores,Acesso acesso)
    {
        var m=Catalogo.Obter(modulo,acesso);
        var operacao=m.Acoes.SingleOrDefault(x=>x.Codigo==acao)??throw new KeyNotFoundException("Operação inexistente.");
        acesso.Exigir(operacao.Perfis);
        var e=new Entrada(valores);
        repo.Executar(()=>
        {
            switch(modulo)
            {
                case "alunos": Alunos(acao,e); break;
                case "professores": Professores(acao,e); break;
                case "disciplinas": Disciplinas(acao,e); break;
                case "periodos": Periodos(acao,e); break;
                case "disponibilidade": Disponibilidade(e,acesso); break;
                case "turmas": Turmas(acao,e); break;
                case "matriculas": Matriculas(acao,e,acesso); break;
                case "historicos": Historicos(acao,e,acesso); break;
                default: throw new KeyNotFoundException();
            }
            repo.Adicionar(new Auditoria {UsuarioId=acesso.UsuarioId,Operacao=$"{modulo}/{acao}",
                Detalhes="Operação acadêmica realizada com sucesso."});
        });
    }
    private void Alunos(string acao,Entrada e)
    {
        var a=acao=="criar"?new Aluno():AlunoAtivo(e.Inteiro("id"));
        if(acao=="excluir")
        {
            Exigir(!Q<Matricula>().Any(x=>x.AlunoId==a.Id&&x.Status==StatusMatricula.Ativa),"Cancele as inscrições ativas antes da exclusão.");
            a.Excluido=true; a.Situacao="Inativo"; return;
        }
        a.MatriculaAcademica=e.Texto("codigo",20); a.Nome=e.Texto("nome",150,3);
        a.CPF=new string(e.Texto("cpf",14).Where(c=>c>='0'&&c<='9').ToArray());
        Exigir(ValidadorCPF.Validar(a.CPF),"CPF inválido.");
        Exigir(!Q<Aluno>().Any(x=>x.Id!=a.Id&&(x.MatriculaAcademica==a.MatriculaAcademica||x.CPF==a.CPF)),"Matrícula ou CPF já cadastrado.");
        a.Email=e.Opcional("email"); a.Telefone=e.Opcional("telefone",20); a.Endereco=e.Opcional("endereco",250);
        Validar(a); if(acao=="criar") repo.Adicionar(a);
    }
    private void Professores(string acao,Entrada e)
    {
        if(acao=="afastamento")
        {
            var p=ProfessorAtivo(e.Inteiro("professor"));
            var af=new AfastamentoProfessor{ProfessorId=p.Id,DataInicio=e.Data("inicio"),DataFim=e.Data("fim"),Motivo=e.Texto("motivo",250)};
            af.ValidarDatas();
            Exigir(!Q<Turma>().Any(t=>t.ProfessorId==p.Id&&(t.Status==StatusTurma.Aberta||t.Status==StatusTurma.Planejada)
                &&t.PeriodoAcademico.DataInicio<=af.DataFim&&t.PeriodoAcademico.DataFim>=af.DataInicio),"Realoque as turmas no período antes de registrar o afastamento.");
            Validar(af); repo.Adicionar(af); return;
        }
        if(acao=="habilitar")
        {
            var p=ProfessorAtivo(e.Inteiro("professor")); var d=DisciplinaAtiva(e.Inteiro("disciplina"));
            Exigir(!Q<ProfessorDisciplina>().Any(x=>x.ProfessorId==p.Id&&x.DisciplinaId==d.Id),"Habilitação já cadastrada.");
            repo.Adicionar(new ProfessorDisciplina{ProfessorId=p.Id,DisciplinaId=d.Id}); return;
        }
        var professor=acao=="criar"?new Professor():ProfessorAtivo(e.Inteiro("id"));
        if(acao=="excluir")
        {
            Exigir(!Q<Turma>().Any(x=>x.ProfessorId==professor.Id&&(x.Status==StatusTurma.Aberta||x.Status==StatusTurma.Planejada)),"Professor possui turmas ativas.");
            professor.Excluido=true; professor.Ativo=false; return;
        }
        professor.Matricula=e.Texto("codigo",20); professor.Nome=e.Texto("nome",150,3);
        Exigir(!Q<Professor>().Any(x=>x.Id!=professor.Id&&x.Matricula==professor.Matricula),"Matrícula funcional já cadastrada.");
        professor.Titulacao=e.Texto("titulacao",100); professor.FormaContratacao=e.Texto("contrato",100);
        professor.Email=e.Opcional("email"); professor.Telefone=e.Opcional("telefone",20); professor.Endereco=e.Opcional("endereco",250); professor.CurriculoResumido=e.Opcional("curriculo",1000);
        Validar(professor); if(acao=="criar") repo.Adicionar(professor);
    }
    private void Disciplinas(string acao,Entrada e)
    {
        if(acao=="requisito")
        {
            var d=DisciplinaAtiva(e.Inteiro("disciplina")); var r=DisciplinaAtiva(e.Inteiro("requisito"));
            var links=Q<PreRequisito>().ToList();
            var visitados=new HashSet<int>();
            bool Chega(int id) => id==d.Id || (visitados.Add(id)&&links.Where(x=>x.DisciplinaId==id).Any(x=>Chega(x.DisciplinaRequisitoId)));
            Exigir(!Chega(r.Id),"Pré-requisito circular.");
            Exigir(!links.Any(x=>x.DisciplinaId==d.Id&&x.DisciplinaRequisitoId==r.Id),"Pré-requisito já cadastrado.");
            repo.Adicionar(new PreRequisito{DisciplinaId=d.Id,DisciplinaRequisitoId=r.Id}); return;
        }
        var disciplina=acao=="criar"?new Disciplina():DisciplinaAtiva(e.Inteiro("id"));
        if(acao=="excluir")
        {
            Exigir(!Q<Turma>().Any(x=>x.DisciplinaId==disciplina.Id&&(x.Status==StatusTurma.Aberta||x.Status==StatusTurma.Planejada)),"Disciplina possui turmas ativas.");
            Exigir(!Q<PreRequisito>().Any(x=>x.DisciplinaRequisitoId==disciplina.Id&&!x.Disciplina.Excluido),"Disciplina ainda é pré-requisito.");
            disciplina.Excluido=true;return;
        }
        disciplina.Codigo=e.Texto("codigo",20); disciplina.Nome=e.Texto("nome",150,3);
        Exigir(!Q<Disciplina>().Any(x=>x.Id!=disciplina.Id&&x.Codigo==disciplina.Codigo),"Código já cadastrado.");
        disciplina.Creditos=e.Inteiro("creditos",1,25); disciplina.CargaHoraria=e.Inteiro("carga",1,1000); disciplina.Descricao=e.Opcional("descricao",1000);
        Validar(disciplina); if(acao=="criar") repo.Adicionar(disciplina);
    }
    private void Periodos(string acao,Entrada e)
    {
        if(acao=="criar")
        {
            var novo=new PeriodoAcademico{Codigo=e.Texto("codigo",20),Nome=e.Texto("nome",30,3),DataInicio=e.Data("inicio").Date,DataFim=e.Data("fim").Date};
            Exigir(!Q<PeriodoAcademico>().Any(x=>x.Codigo==novo.Codigo),"Código já cadastrado.");
            novo.ValidarDatas(); Validar(novo);repo.Adicionar(novo);return;
        }
        if(acao=="prazo")
        {
            var periodo=Obter<PeriodoAcademico>(e.Inteiro("periodo")); var tipo=e.EnumValor<TipoLancamento>("tipo");
            Exigir(periodo.Status is StatusPeriodoAcademico.Planejado or StatusPeriodoAcademico.Aberto,"Período encerrado ou cancelado.");
            var prazo=Q<PrazoLancamento>().SingleOrDefault(x=>x.PeriodoAcademicoId==periodo.Id&&x.Tipo==tipo);
            if(prazo==null){prazo=new PrazoLancamento{PeriodoAcademicoId=periodo.Id,Tipo=tipo};repo.Adicionar(prazo);}
            prazo.PeriodoAcademico=periodo;prazo.DataLimite=e.Data("limite");prazo.Validar();return;
        }
        var p=Obter<PeriodoAcademico>(e.Inteiro("id"));
        if(acao=="abrir"){p.Abrir();return;}
        Exigir(!Q<Turma>().Any(x=>x.PeriodoAcademicoId==p.Id&&(x.Status==StatusTurma.Aberta||x.Status==StatusTurma.Planejada)),"Existem turmas abertas ou planejadas.");
        if(acao=="encerrar")p.Encerrar();else p.Cancelar();
    }
    private void Disponibilidade(Entrada e,Acesso a)
    {
        var p=ProfessorAtivo(IdProfessor(a,e));
        var d=new DisponibilidadeProfessor{ProfessorId=p.Id,DiaSemana=e.EnumValor<DayOfWeek>("dia"),HoraInicio=e.Hora("inicio"),HoraFim=e.Hora("fim")};
        Exigir(d.HoraInicio<d.HoraFim,"Horário de início deve ser anterior ao fim.");
        Exigir(!Q<DisponibilidadeProfessor>().Any(x=>x.ProfessorId==p.Id&&x.DiaSemana==d.DiaSemana&&x.HoraInicio<d.HoraFim&&d.HoraInicio<x.HoraFim),"Disponibilidade sobreposta.");
        repo.Adicionar(d);
    }
    private void ValidarAlocacao(Turma t)
    {
        var p=ProfessorAtivo(t.ProfessorId); var d=DisciplinaAtiva(t.DisciplinaId); var periodo=Obter<PeriodoAcademico>(t.PeriodoAcademicoId);
        Exigir(periodo.Status is StatusPeriodoAcademico.Aberto or StatusPeriodoAcademico.Planejado,"Período indisponível.");
        Exigir(t.HoraInicio<t.HoraFim,"Horário inválido.");
        Exigir(Q<ProfessorDisciplina>().Any(x=>x.ProfessorId==p.Id&&x.DisciplinaId==d.Id),"RN-05: professor não habilitado.");
        Exigir(!Q<AfastamentoProfessor>().Any(x=>x.ProfessorId==p.Id&&x.Situacao=="Ativo"&&x.DataInicio<=periodo.DataFim&&x.DataFim>=periodo.DataInicio),"RN-06: professor afastado.");
        Exigir(Q<DisponibilidadeProfessor>().Any(x=>x.ProfessorId==p.Id&&x.DiaSemana==t.DiaSemana&&x.HoraInicio<=t.HoraInicio&&x.HoraFim>=t.HoraFim),"Professor sem disponibilidade.");
        Exigir(!Q<Turma>().Any(x=>x.Id!=t.Id&&x.PeriodoAcademicoId==t.PeriodoAcademicoId&&(x.Status==StatusTurma.Aberta||x.Status==StatusTurma.Planejada)&&x.DiaSemana==t.DiaSemana&&x.HoraInicio<t.HoraFim&&t.HoraInicio<x.HoraFim&&(x.ProfessorId==t.ProfessorId||x.Local==t.Local)),"Conflito de professor ou sala.");
    }
    private void Turmas(string acao,Entrada e)
    {
        var t=acao=="criar"?new Turma():Obter<Turma>(e.Inteiro("id"));
        var inscricoes=Q<Matricula>().Where(x=>x.TurmaId==t.Id);
        if(acao=="confirmar")
        {
            Exigir(t.Status==StatusTurma.Planejada,"Turma já confirmada ou encerrada.");
            Exigir(Obter<PeriodoAcademico>(t.PeriodoAcademicoId).Status==StatusPeriodoAcademico.Aberto,"Abra o período acadêmico.");
            Exigir(inscricoes.Count(x=>x.Status==StatusMatricula.Ativa)>=10,"RN-04: mínimo de 10 alunos.");
            ValidarAlocacao(t);t.Status=StatusTurma.Aberta;return;
        }
        if(acao=="encerrar")
        {
            Exigir(t.Status==StatusTurma.Aberta&&!inscricoes.Any(x=>x.Status==StatusMatricula.Ativa),"A turma deve estar aberta e todas as inscrições concluídas.");
            t.Status=StatusTurma.Encerrada;return;
        }
        if(acao=="excluir")
        {
            Exigir(t.Status==StatusTurma.Planejada,"Só turma não aberta pode ser excluída.");
            foreach(var m in inscricoes.Where(x=>x.Status==StatusMatricula.Ativa).ToList()) m.Status=StatusMatricula.Cancelada;
            t.Status=StatusTurma.Cancelada;return;
        }
        Exigir(t.Status==StatusTurma.Planejada&&!inscricoes.Any(x=>x.Status==StatusMatricula.Ativa),"Somente turmas planejadas sem inscrições podem ser alteradas.");
        t.Codigo=e.Texto("codigo",20);t.Nome=e.Texto("nome",100,3);t.DisciplinaId=e.Inteiro("disciplina");t.ProfessorId=e.Inteiro("professor");t.PeriodoAcademicoId=e.Inteiro("periodo");
        t.DiaSemana=e.EnumValor<DayOfWeek>("dia");t.HoraInicio=e.Hora("inicio");t.HoraFim=e.Hora("fim");t.Local=e.Texto("local",100);t.Capacidade=e.Inteiro("capacidade",10,50);
        Exigir(!Q<Turma>().Any(x=>x.Id!=t.Id&&x.Codigo==t.Codigo),"Código de turma já cadastrado.");
        Validar(t);ValidarAlocacao(t);if(acao=="criar")repo.Adicionar(t);
    }
    private void Matriculas(string acao,Entrada e,Acesso a)
    {
        if(acao=="criar")
        {
            var aluno=AlunoAtivo(IdAluno(a,e));var t=Obter<Turma>(e.Inteiro("turma"));var d=DisciplinaAtiva(t.DisciplinaId);
            Exigir(t.Status is StatusTurma.Planejada or StatusTurma.Aberta,"Turma indisponível.");
            Exigir(Obter<PeriodoAcademico>(t.PeriodoAcademicoId).EstaVigente(DateTime.Now),"Período de inscrição indisponível.");
            var ativas=Q<Matricula>().Where(x=>x.Status==StatusMatricula.Ativa);
            Exigir(!ativas.Any(x=>x.AlunoId==aluno.Id&&x.TurmaId==t.Id),"Inscrição duplicada.");
            Exigir(!ativas.Any(x=>x.AlunoId==aluno.Id&&x.Turma.PeriodoAcademicoId==t.PeriodoAcademicoId&&(x.Turma.DisciplinaId==d.Id||(x.Turma.DiaSemana==t.DiaSemana&&x.Turma.HoraInicio<t.HoraFim&&t.HoraInicio<x.Turma.HoraFim))),"Disciplina duplicada ou conflito de horário.");
            Exigir(ativas.Count(x=>x.TurmaId==t.Id)<t.Capacidade,"RN-03: turma lotada.");
            var creditos=ativas.Where(x=>x.AlunoId==aluno.Id&&x.Turma.PeriodoAcademicoId==t.PeriodoAcademicoId).Select(x=>(int?)x.Turma.Disciplina.Creditos).Sum()??0;
            Exigir(creditos+d.Creditos<=25,"RN-02: máximo de 25 créditos.");
            var requisitos=Q<PreRequisito>().Where(x=>x.DisciplinaId==d.Id).Select(x=>x.DisciplinaRequisitoId).ToList();
            var aprovadas=Q<Matricula>().Where(x=>x.AlunoId==aluno.Id&&x.Status==StatusMatricula.Aprovada).Select(x=>x.Turma.DisciplinaId).ToList();
            Exigir(requisitos.All(aprovadas.Contains),"RN-01: pré-requisito não cumprido.");
            var anterior=Q<Matricula>().SingleOrDefault(x=>x.AlunoId==aluno.Id&&x.TurmaId==t.Id);
            if(anterior==null)repo.Adicionar(new Matricula{AlunoId=aluno.Id,TurmaId=t.Id});
            else {Exigir(anterior.Status==StatusMatricula.Cancelada,"Inscrição já registrada.");anterior.Status=StatusMatricula.Ativa;anterior.DataInscricao=DateTime.UtcNow;}
            return;
        }
        var m=Obter<Matricula>(e.Inteiro(acao=="cancelar"?"id":"matricula"));Propriedade(a,m);
        Exigir(m.Status==StatusMatricula.Ativa,"Inscrição não está ativa.");
        var turma=Obter<Turma>(m.TurmaId);
        var notas=Q<Avaliacao>().Where(x=>x.MatriculaId==m.Id).ToList();
        var freq=Q<Frequencia>().SingleOrDefault(x=>x.MatriculaId==m.Id);
        if(acao=="cancelar")
        {
            Exigir(turma.Status is StatusTurma.Planejada or StatusTurma.Aberta,"Turma indisponível.");
            Exigir(Obter<PeriodoAcademico>(turma.PeriodoAcademicoId).EstaVigente(DateTime.Now),"Período de inscrição indisponível.");
            Exigir(notas.Count==0&&freq==null,"Inscrição com registros acadêmicos não pode ser cancelada por este fluxo.");
            if(turma.Status==StatusTurma.Aberta)
                Exigir(Q<Matricula>().Count(x=>x.TurmaId==turma.Id&&x.Status==StatusMatricula.Ativa)>10,"Turma confirmada deve manter 10 inscritos.");
            m.Status=StatusMatricula.Cancelada;return;
        }
        if(acao=="nota")
        {
            Prazo(turma,TipoLancamento.Avaliacao);
            var tipo=e.EnumValor<TipoAvaliacao>("tipo");var valor=e.Decimal("nota",0,10);
            if(tipo==TipoAvaliacao.P3){var media=CalculadoraResultadoAcademico.CalcularMediaP1P2(notas);Exigir(media>=5&&media<7,"P3 somente para média de 5 a menos de 7.");}
            var nota=notas.SingleOrDefault(x=>x.Tipo==tipo);
            if(nota==null){nota=new Avaliacao{MatriculaId=m.Id,Tipo=tipo};repo.Adicionar(nota);}
            nota.Nota=valor;nota.DataLancamento=DateTime.UtcNow;return;
        }
        if(acao=="frequencia")
        {
            Prazo(turma,TipoLancamento.Frequencia);
            var total=e.Inteiro("total",1,1000);var presentes=e.Inteiro("presentes",0,total);
            if(freq==null){freq=new Frequencia{MatriculaId=m.Id};repo.Adicionar(freq);}
            freq.TotalAulas=total;freq.AulasPresentes=presentes;freq.PercentualPresenca=freq.CalcularPercentual();freq.DataAtualizacao=DateTime.UtcNow;
            m.PercentualFrequencia=freq.PercentualPresenca;return;
        }
        Prazo(turma,TipoLancamento.Avaliacao);
        Exigir(freq!=null&&freq.TotalAulas>0,"Registre a frequência antes de concluir.");
        var mediaInicial=CalculadoraResultadoAcademico.CalcularMediaP1P2(notas);
        var prova=notas.SingleOrDefault(x=>x.Tipo==TipoAvaliacao.P3);
        decimal? mediaP3=prova==null?null:Math.Round((mediaInicial+prova.Nota)/2m,2,MidpointRounding.AwayFromZero);
        var resultado=CalculadoraResultadoAcademico.CalcularResultado(notas,freq!.PercentualPresenca,mediaP3);
        Exigir(resultado!=ResultadoAcademico.EmAndamento,"P3 ainda não lançada.");
        m.MediaFinal=mediaInicial>=5&&mediaInicial<7&&mediaP3.HasValue?mediaP3:mediaInicial;
        m.Status=resultado switch {ResultadoAcademico.Aprovado=>StatusMatricula.Aprovada,ResultadoAcademico.ReprovadoPorFrequencia=>StatusMatricula.ReprovadaPorFrequencia,_=>StatusMatricula.ReprovadaPorNota};
    }
    private void Historicos(string acao,Entrada e,Acesso a)
    {
        if(acao=="solicitar")
        {
            var aluno=AlunoAtivo(IdAluno(a,e));
            Exigir(!Q<HistoricoEscolar>().Any(x=>x.AlunoId==aluno.Id&&x.Resultado=="Solicitado"),"Já existe solicitação em aberto.");
            repo.Adicionar(new HistoricoEscolar{AlunoId=aluno.Id});return;
        }
        var h=Obter<HistoricoEscolar>(e.Inteiro("id"));Exigir(h.Resultado=="Solicitado","Solicitação já atendida.");
        h.Resultado="Emitido";h.DataEmissao=DateTime.UtcNow;
    }
    private static string S(object? v)=>v switch {null=>"",DateTime d=>d.ToString("dd/MM/yyyy HH:mm"),TimeOnly h=>h.ToString("HH:mm"),decimal n=>n.ToString("0.00"),_=>v.ToString()??""};
    private static string[] R(params object?[] valores)=>valores.Select(S).ToArray();
    public Tabela Listar(string modulo,Acesso a)
    {
        Catalogo.Obter(modulo,a);
        switch(modulo)
        {
            case "alunos":
                return new(["ID","Matrícula","Nome","CPF","E-mail","Telefone","Endereço","Situação"],Q<Aluno>().OrderBy(x=>x.Nome).AsEnumerable().Select(x=>R(x.Id,x.MatriculaAcademica,x.Nome,x.CPF,x.Email,x.Telefone,x.Endereco,x.Excluido?"Excluído":"Ativo")).ToList());
            case "professores":
                var afastamentos=Q<AfastamentoProfessor>().ToList();
                var habilitacoes=Q<ProfessorDisciplina>().Select(x=>new{x.ProfessorId,x.DisciplinaId}).ToList();
                return new(["ID","Matrícula","Nome","Titulação","Contratação","E-mail","Telefone","Endereço","Currículo","Habilitações (IDs)","Afastamentos","Situação"],
                Q<Professor>().OrderBy(x=>x.Nome).AsEnumerable().Select(x=>R(x.Id,x.Matricula,x.Nome,x.Titulacao,x.FormaContratacao,x.Email,x.Telefone,x.Endereco,x.CurriculoResumido,string.Join(", ",habilitacoes.Where(h=>h.ProfessorId==x.Id).Select(h=>h.DisciplinaId)),string.Join("; ",afastamentos.Where(af=>af.ProfessorId==x.Id).Select(af=>$"{af.DataInicio:dd/MM/yyyy} a {af.DataFim:dd/MM/yyyy}")),x.Excluido?"Excluído":"Ativo")).ToList());
            case "disciplinas":
                var requisitos=Q<PreRequisito>().Select(x=>new{x.DisciplinaId,x.DisciplinaRequisitoId}).ToList();
                return new(["ID","Código","Nome","Créditos","Carga horária","Descrição","Pré-requisitos (IDs)","Situação"],
                Q<Disciplina>().Where(x=>!x.Excluido||a.Perfil=="DRA"||a.Perfil=="Admin").OrderBy(x=>x.Nome).AsEnumerable().Select(x=>R(x.Id,x.Codigo,x.Nome,x.Creditos,x.CargaHoraria,x.Descricao,string.Join(", ",requisitos.Where(r=>r.DisciplinaId==x.Id).Select(r=>r.DisciplinaRequisitoId)),x.Excluido?"Excluída":"Ativa")).ToList());
            case "periodos":
                var prazos=Q<PrazoLancamento>().ToList();
                return new(["ID","Código","Nome","Início","Fim","Status","Prazos"],Q<PeriodoAcademico>().OrderByDescending(x=>x.DataInicio).AsEnumerable().Select(x=>R(x.Id,x.Codigo,x.Nome,x.DataInicio.Date,x.DataFim.Date,x.Status,string.Join("; ",prazos.Where(p=>p.PeriodoAcademicoId==x.Id).Select(p=>$"{p.Tipo}: {S(p.DataLimite)}")))).ToList());
            case "disponibilidade":
                return new(["ID","Professor ID","Professor","Dia","Início","Fim"],Q<DisponibilidadeProfessor>().Where(x=>a.Perfil!="Professor"||x.ProfessorId==a.ProfessorId).Select(x=>new{x.Id,x.ProfessorId,Nome=x.Professor.Nome,x.DiaSemana,x.HoraInicio,x.HoraFim}).AsEnumerable().Select(x=>R(x.Id,x.ProfessorId,x.Nome,x.DiaSemana,x.HoraInicio,x.HoraFim)).ToList());
            case "turmas":
                return new(["ID","Código","Turma","Disciplina","Professor","Período","Dia","Início","Fim","Local","Capacidade","Inscritos ativos","Status"],
                    Q<Turma>().Where(x=>(a.Perfil!="Professor"||x.ProfessorId==a.ProfessorId)&&(a.Perfil!="Aluno"||(x.Status==StatusTurma.Aberta||x.Status==StatusTurma.Planejada))).Select(x=>new{x.Id,x.Codigo,x.Nome,Disciplina=x.Disciplina.Nome,Professor=x.Professor.Nome,Periodo=x.PeriodoAcademico.Codigo,x.DiaSemana,x.HoraInicio,x.HoraFim,x.Local,x.Capacidade,Inscritos=x.Matriculas.Count(m=>m.Status==StatusMatricula.Ativa),x.Status}).AsEnumerable().Select(x=>R(x.Id,x.Codigo,x.Nome,x.Disciplina,x.Professor,x.Periodo,x.DiaSemana,x.HoraInicio,x.HoraFim,x.Local,x.Capacidade,x.Inscritos,x.Status)).ToList());
            case "matriculas":
                return Inscricoes(a,false);
            case "historicos":
                return new(["ID solicitação","Aluno ID","Aluno","Solicitação","Emissão","Status"],
                    Q<HistoricoEscolar>().Where(x=>a.Perfil!="Aluno"||x.AlunoId==a.AlunoId).Select(x=>new{x.Id,x.AlunoId,Nome=x.Aluno.Nome,x.DataSolicitacao,x.DataEmissao,x.Resultado}).AsEnumerable().Select(x=>R(x.Id,x.AlunoId,x.Nome,x.DataSolicitacao,x.DataEmissao,x.Resultado)).ToList());
            case "auditoria":
                return new(["ID","Usuário","Operação","Data UTC","Detalhes"],Q<Auditoria>().OrderByDescending(x=>x.Id).Take(500).AsEnumerable().Select(x=>R(x.Id,x.UsuarioId,x.Operacao,x.DataHora,x.Detalhes)).ToList());
            default: throw new KeyNotFoundException();
        }
    }
    public Tabela Inscricoes(Acesso a,bool apenasHistorico)
    {
        a.Exigir(apenasHistorico?["Aluno","DRA"]:["Aluno","DRA","Professor","Coordenacao"]);
        var q=Q<Matricula>().Where(x=>(a.Perfil!="Aluno"||x.AlunoId==a.AlunoId)&&(a.Perfil!="Professor"||x.Turma.ProfessorId==a.ProfessorId));
        if(apenasHistorico)q=q.Where(x=>x.Status==StatusMatricula.Aprovada||x.Status==StatusMatricula.ReprovadaPorNota||x.Status==StatusMatricula.ReprovadaPorFrequencia);
        return new(["ID","Aluno ID","Aluno","Turma","Disciplina","Período","P1","P2","P3","Frequência %","Média P1/P2","Média final","Status"],
            q.OrderBy(x=>x.TurmaId).Select(x=>new{x.Id,x.AlunoId,Aluno=x.Aluno.Nome,Turma=x.Turma.Codigo,Disciplina=x.Turma.Disciplina.Nome,Periodo=x.Turma.PeriodoAcademico.Codigo,
                P1=x.Avaliacoes.Where(n=>n.Tipo==TipoAvaliacao.P1).Select(n=>(decimal?)n.Nota).FirstOrDefault(),
                P2=x.Avaliacoes.Where(n=>n.Tipo==TipoAvaliacao.P2).Select(n=>(decimal?)n.Nota).FirstOrDefault(),
                P3=x.Avaliacoes.Where(n=>n.Tipo==TipoAvaliacao.P3).Select(n=>(decimal?)n.Nota).FirstOrDefault(),x.PercentualFrequencia,x.MediaFinal,x.Status})
            .AsEnumerable().Select(x=>R(x.Id,x.AlunoId,x.Aluno,x.Turma,x.Disciplina,x.Periodo,x.P1,x.P2,x.P3,x.PercentualFrequencia,x.P1.HasValue&&x.P2.HasValue?Math.Round((x.P1.Value+x.P2.Value)/2m,2):null,x.MediaFinal,x.Status)).ToList());
    }
}
