using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SCA.Domain.Entities;
using SCA.Infrastructure.Identity;

namespace SCA.Infrastructure.Data;
public class ScaDbContext(DbContextOptions<ScaDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Professor> Professores => Set<Professor>();
    public DbSet<Disciplina> Disciplinas => Set<Disciplina>();
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();
    public DbSet<PeriodoAcademico> PeriodosAcademicos => Set<PeriodoAcademico>();
    public DbSet<Avaliacao> Avaliacoes => Set<Avaliacao>();
    public DbSet<Frequencia> Frequencias => Set<Frequencia>();
    public DbSet<PreRequisito> PreRequisitos => Set<PreRequisito>();
    public DbSet<DisponibilidadeProfessor> Disponibilidades => Set<DisponibilidadeProfessor>();
    public DbSet<AfastamentoProfessor> Afastamentos => Set<AfastamentoProfessor>();
    public DbSet<ProfessorDisciplina> Habilitacoes => Set<ProfessorDisciplina>();
    public DbSet<PrazoLancamento> Prazos => Set<PrazoLancamento>();
    public DbSet<HistoricoEscolar> SolicitacoesHistorico => Set<HistoricoEscolar>();
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Aluno>().HasIndex(x=>x.MatriculaAcademica).IsUnique();
        b.Entity<Aluno>().HasIndex(x=>x.CPF).IsUnique();
        b.Entity<Professor>().HasIndex(x=>x.Matricula).IsUnique();
        b.Entity<Disciplina>().HasIndex(x=>x.Codigo).IsUnique();
        b.Entity<PeriodoAcademico>().HasIndex(x=>x.Codigo).IsUnique();
        b.Entity<Turma>().HasIndex(x=>x.Codigo).IsUnique();
        b.Entity<Turma>().ToTable(t=>t.HasCheckConstraint("CK_Capacidade","[Capacidade] BETWEEN 10 AND 50"));
        b.Entity<Matricula>().HasIndex(x=>new {x.AlunoId,x.TurmaId}).IsUnique();
        b.Entity<Matricula>().Property(x=>x.MediaFinal).HasPrecision(5,2);
        b.Entity<Matricula>().Property(x=>x.PercentualFrequencia).HasPrecision(5,2);
        b.Entity<Avaliacao>().HasIndex(x=>new {x.MatriculaId,x.Tipo}).IsUnique();
        b.Entity<Avaliacao>().Property(x=>x.Nota).HasPrecision(4,2);
        b.Entity<Avaliacao>().ToTable(t=>t.HasCheckConstraint("CK_Nota","CAST([Nota] AS decimal(4,2)) BETWEEN 0 AND 10"));
        b.Entity<Frequencia>().HasIndex(x=>x.MatriculaId).IsUnique();
        b.Entity<Frequencia>().Property(x=>x.PercentualPresenca).HasPrecision(5,2);
        b.Entity<Frequencia>().ToTable(t=>t.HasCheckConstraint("CK_Frequencia","[AulasPresentes] BETWEEN 0 AND [TotalAulas]"));
        b.Entity<PreRequisito>().HasIndex(x=>new {x.DisciplinaId,x.DisciplinaRequisitoId}).IsUnique();
        b.Entity<PreRequisito>().HasOne(x=>x.Disciplina).WithMany(x=>x.PreRequisitos).HasForeignKey(x=>x.DisciplinaId);
        b.Entity<PreRequisito>().HasOne(x=>x.DisciplinaRequisito).WithMany().HasForeignKey(x=>x.DisciplinaRequisitoId);
        b.Entity<ProfessorDisciplina>().HasIndex(x=>new {x.ProfessorId,x.DisciplinaId}).IsUnique();
        b.Entity<DisponibilidadeProfessor>().HasIndex(x=>new {x.ProfessorId,x.DiaSemana,x.HoraInicio}).IsUnique();
        b.Entity<PrazoLancamento>().HasIndex(x=>new {x.PeriodoAcademicoId,x.Tipo}).IsUnique();
        b.Entity<ApplicationUser>().HasOne<Aluno>().WithMany().HasForeignKey(x=>x.AlunoId);
        b.Entity<ApplicationUser>().HasOne<Professor>().WithMany().HasForeignKey(x=>x.ProfessorId);
        // Sem filtro global: históricos preservam vínculos com cadastros excluídos.
        // Exclusões funcionais e filtros de acesso são aplicados pelo serviço.
        foreach(var fk in b.Model.GetEntityTypes()
            .Where(e=>e.ClrType.Namespace == typeof(Aluno).Namespace)
            .SelectMany(e=>e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
