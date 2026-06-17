using CryptidRegistry.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CryptidRegistry.Tests;

public sealed class CryptidApiFactory : WebApplicationFactory<Program>
{
    private SqliteConnection _connection = null!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Open a connection to an in-memory SQLite database and KEEP IT OPEN.
        // The database lives only while at least one connection is open.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        builder.ConfigureServices(services =>
        {
            // Remove the app's real DbContext registration, the file-based SQLite one.
            services.RemoveAll<DbContextOptions<CryptidDbContext>>();

            // Re-register the DbContext to use our in-memory connection instead.
            services.AddDbContext<CryptidDbContext>(options =>
                options.UseSqlite(_connection));

            // Build the schema once, so the in-memory database has the tables.
            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CryptidDbContext>();
            db.Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _connection?.Dispose();
    }
}