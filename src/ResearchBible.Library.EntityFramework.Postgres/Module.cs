using FluentMigrator.Runner;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ResearchBible.Library.Core;
using ResearchBible.Library.EntityFramework.Migrations;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.EntityFramework.Postgres;

public static class Module
{
    private const string ConnectionStringName = "Postgres";

    public static void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ConnectionStringNotProvidedException(ConnectionStringName);
        }

        RegisterDataContext(services, connectionString);
        RegisterMigrationRunner(services, connectionString);
    }

    private static void RegisterDataContext(IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LibraryDataContext>(b => b.UseNpgsql(connectionString));
    }

    private static void RegisterMigrationRunner(IServiceCollection services, string connectionString)
    {
        services
            .AddFluentMigratorCore()
            .ConfigureRunner(rc =>
                rc.AddPostgres()
                    .WithGlobalConnectionString(connectionString)
                    .ScanIn(typeof(TextUnitTable).Assembly).For.Migrations()
                    .ScanIn(typeof(Module).Assembly).For.All()
            );
        services.AddTransient<IStartable, StartableMigrationRunner>();
    }
}