using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CryptidRegistry.Infrastructure.Persistence;

public class DesignTimeCryptidDbContextFactory : IDesignTimeDbContextFactory<CryptidDbContext>
{
    public CryptidDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<CryptidDbContext>()
            .UseSqlite("Data Source=cryptids.db")
            .Options;

        return new CryptidDbContext(options);
    }
}
