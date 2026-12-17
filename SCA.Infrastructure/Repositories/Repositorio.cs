using System.Data;
using Microsoft.EntityFrameworkCore;
using SCA.Application.Interfaces;
using SCA.Infrastructure.Data;
namespace SCA.Infrastructure.Repositories;
public class Repositorio(ScaDbContext db) : IRepositorio
{
    public IQueryable<T> Consultar<T>() where T:class => db.Set<T>();
    public void Adicionar<T>(T entidade) where T:class => db.Add(entidade);
    public void Remover<T>(T entidade) where T:class => db.Remove(entidade);
    public void Executar(Action acao)
    {
        using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
        try { acao(); db.SaveChanges(); tx.Commit(); }
        catch { tx.Rollback(); db.ChangeTracker.Clear(); throw; }
    }
}
