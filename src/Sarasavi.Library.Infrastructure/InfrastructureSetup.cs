using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sarasavi.Library.Application;

namespace Sarasavi.Library.Infrastructure;

public static class InfrastructureSetup
{
    public static IServiceCollection AddLibraryInfrastructure(this IServiceCollection services, string databasePath, TimeProvider? timeProvider = null)
    {
        var directory = Path.GetDirectoryName(databasePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);
        services.AddPooledDbContextFactory<LibraryDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath};Foreign Keys=True"));
        services.AddSingleton(timeProvider ?? TimeProvider.System);
        services.AddTransient<ILibraryService, LibraryService>();
        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider provider, CancellationToken cancellationToken = default)
    {
        await using var scope = provider.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<LibraryDbContext>>();
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await db.Database.MigrateAsync(cancellationToken);
    }
}
