using System;
using FluentMigrator.Runner;
using ResearchBible.Library.Core;

namespace ResearchBible.Library.EntityFramework.Postgres;

internal sealed class StartableMigrationRunner : IStartable
{
    private readonly IMigrationRunner _migrationRunner;

    public StartableMigrationRunner(IMigrationRunner migrationRunner)
    {
        ArgumentNullException.ThrowIfNull(migrationRunner);
        _migrationRunner = migrationRunner;
    }

    public void Run()
    {
        _migrationRunner.MigrateUp();
    }
}