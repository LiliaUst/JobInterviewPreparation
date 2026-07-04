using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests.ContentDecks;

public class LocalDbFixture : IAsyncLifetime
{
    private readonly string _databaseName = $"LiliaTest_{Guid.NewGuid():N}";

    public string ConnectionString => $@"Server=(localdb)\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;TrustServerCertificate=True;";

    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new AppDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await using var db = CreateContext();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureDeletedAsync();
    }
}
