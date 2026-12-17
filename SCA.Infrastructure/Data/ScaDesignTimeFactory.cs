using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace SCA.Infrastructure.Data;
public class ScaDesignTimeFactory:IDesignTimeDbContextFactory<ScaDbContext>
{
    public ScaDbContext CreateDbContext(string[] args)
    {
        var connection=Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? @"Server=.\SQLEXPRESS01;Database=SCA_Final_DB;Integrated Security=True;TrustServerCertificate=True";
        return new ScaDbContext(new DbContextOptionsBuilder<ScaDbContext>().UseSqlServer(connection).Options);
    }
}
