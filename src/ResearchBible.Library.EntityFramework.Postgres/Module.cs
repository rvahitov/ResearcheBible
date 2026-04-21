using FluentMigrator.Runner;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ResearchBible.Library.Core;
using ResearchBible.Library.EntityFramework.Migrations;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.EntityFramework.Postgres;

public static class Module
{
    private const string ConnectionStringName = "LibraryDb";

    public static void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<NpgsqlDataSource>(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString(ConnectionStringName);
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ConnectionStringNotProvidedException(ConnectionStringName);
            }

            var builder = new NpgsqlDataSourceBuilder(connectionString);
            return builder.Build();
        });
        RegisterDataContext(services);
        RegisterMigrationRunner(services);
    }

    private static void RegisterDataContext(IServiceCollection services)
    {
        services.AddDbContext<LibraryDataContext>((sp, builder) =>
        {
            var dataSource = sp.GetRequiredService<NpgsqlDataSource>();
            builder.UseNpgsql(dataSource);
        });
    }

    private static void RegisterMigrationRunner(IServiceCollection services)
    {
        services
            .AddFluentMigratorCore()
            .ConfigureRunner(rc => rc.AddPostgres()
                .WithGlobalConnectionString(sp =>
                {
                    var connectionString = sp.GetRequiredService<IConfiguration>()
                        .GetConnectionString(ConnectionStringName);
                    return connectionString;
                })
                .ScanIn(typeof(TextUnitTable).Assembly).For.Migrations()
                .ScanIn(typeof(Module).Assembly).For.All());
        services.AddTransient<IStartable, StartableMigrationRunner>();
    }
}