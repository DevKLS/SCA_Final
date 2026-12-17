using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SCA.Application.DTOs;
using SCA.Application.Interfaces;
using SCA.Application.Services;
using SCA.Domain.Entities;
using SCA.Infrastructure.Data;
using SCA.Infrastructure.Identity;
using SCA.Infrastructure.Repositories;
using System.Security.Claims;

namespace SCA.Infrastructure;
public static class Configuracao
{
    public static readonly string[] Perfis=["Admin","DRA","DRH","Coordenacao","Professor","Aluno"];
    public static IServiceCollection AddSca(this IServiceCollection servicos,IConfiguration config)
    {
        var conexao=config.GetConnectionString("DefaultConnection")??throw new InvalidOperationException("Configure DefaultConnection.");
        servicos.AddDbContext<ScaDbContext>(o=>
        {
            if(config["Sca:Provider"]=="Sqlite") o.UseSqlite(conexao);
            else o.UseSqlServer(conexao);
        });
        servicos.AddScoped<IRepositorio,Repositorio>();
        servicos.AddScoped<ScaService>();
        servicos.AddScoped<Contas>();
        return servicos;
    }
    public static async Task InicializarSca(this IServiceProvider provedor,IConfiguration config)
    {
        using var scope=provedor.CreateScope();
        var db=scope.ServiceProvider.GetRequiredService<ScaDbContext>();
        if(db.Database.IsSqlite())await db.Database.EnsureCreatedAsync();
        else await db.Database.MigrateAsync();
        var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach(var perfil in Perfis)
            if(!await roles.RoleExistsAsync(perfil))
            {
                var r=await roles.CreateAsync(new IdentityRole(perfil));
                if(!r.Succeeded)throw new InvalidOperationException(string.Join("; ",r.Errors.Select(e=>e.Description)));
            }
        var email=config["Sca:AdminEmail"];var senha=config["Sca:AdminPassword"];
        if(!string.IsNullOrWhiteSpace(email)&&!string.IsNullOrWhiteSpace(senha))
        {
            var users=scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            if(await users.FindByEmailAsync(email)==null)
            {
                var admin=new ApplicationUser{UserName=email,Email=email,NomeCompleto="Administrador",EmailConfirmed=true};
                var r=await users.CreateAsync(admin,senha);
                if(!r.Succeeded)throw new InvalidOperationException(string.Join("; ",r.Errors.Select(e=>e.Description)));
                var rr=await users.AddToRoleAsync(admin,"Admin");
                if(!rr.Succeeded){await users.DeleteAsync(admin);throw new InvalidOperationException("Falha ao criar perfil inicial.");}
            }
        }
    }
}
public class Contas(UserManager<ApplicationUser> users,ScaDbContext db)
{
    public async Task<Acesso> AcessoAsync(ClaimsPrincipal principal)
    {
        var u=await users.GetUserAsync(principal)??throw new UnauthorizedAccessException();
        if(!u.Ativo)throw new UnauthorizedAccessException();
        var roles=await users.GetRolesAsync(u);
        var perfil=roles.SingleOrDefault()??throw new UnauthorizedAccessException("Usuário sem perfil.");
        if(perfil=="Aluno"&&!await db.Alunos.AnyAsync(x=>x.Id==u.AlunoId&&!x.Excluido))throw new UnauthorizedAccessException();
        if(perfil=="Professor"&&!await db.Professores.AnyAsync(x=>x.Id==u.ProfessorId&&!x.Excluido&&x.Ativo))throw new UnauthorizedAccessException();
        return new(u.Id,perfil,u.AlunoId,u.ProfessorId);
    }
    public async Task CriarAsync(string nome,string email,string senha,string perfil,int? vinculo,Acesso a)
    {
        a.Exigir("Admin");
        if(!Configuracao.Perfis.Contains(perfil)||nome.Trim().Length<3||nome.Length>150)throw new ArgumentException("Nome ou perfil inválido.");
        if(perfil=="Aluno"&&(!vinculo.HasValue||!await db.Alunos.AnyAsync(x=>x.Id==vinculo&&!x.Excluido)||await users.Users.AnyAsync(x=>x.AlunoId==vinculo)))throw new ArgumentException("Aluno inválido ou já vinculado.");
        if(perfil=="Professor"&&(!vinculo.HasValue||!await db.Professores.AnyAsync(x=>x.Id==vinculo&&!x.Excluido&&x.Ativo)||await users.Users.AnyAsync(x=>x.ProfessorId==vinculo)))throw new ArgumentException("Professor inválido ou já vinculado.");
        var u=new ApplicationUser{UserName=email,Email=email,NomeCompleto=nome.Trim(),EmailConfirmed=true,
            AlunoId=perfil=="Aluno"?vinculo:null,ProfessorId=perfil=="Professor"?vinculo:null};
        var r=await users.CreateAsync(u,senha);
        if(!r.Succeeded)throw new ArgumentException(string.Join("; ",r.Errors.Select(x=>x.Description)));
        var role=await users.AddToRoleAsync(u,perfil);
        if(!role.Succeeded){await users.DeleteAsync(u);throw new ArgumentException("Não foi possível atribuir o perfil.");}
        db.Auditorias.Add(new Auditoria{UsuarioId=a.UsuarioId,Operacao="contas/criar",Detalhes="Conta institucional criada."});await db.SaveChangesAsync();
    }
}
