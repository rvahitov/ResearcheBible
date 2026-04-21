using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var postgresUser = builder.AddParameter("PostgresUser", secret: true);
var postgresPwd = builder.AddParameter("PostgresPassword", secret: true);
var mediatrLicense = builder.AddParameter("mediatr-license", secret: true);


var postgres = builder
    .AddPostgres("postgres", userName: postgresUser, password: postgresPwd)
    .WithPgWeb()
    .WithDataVolume(isReadOnly: false);

var libraryDb = postgres.AddDatabase("LibraryDb");

builder.AddProject<Projects.ResearchBible_Library_Service>("Library")
    .WithEnvironment("MEDIATR_LICENSE", mediatrLicense)
    .WaitFor(libraryDb)
    .WithReference(libraryDb);

builder.Build().Run();