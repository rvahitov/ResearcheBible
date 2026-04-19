using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ResearchBible.Library.Core;
using EntityFrameworkModule = ResearchBible.Library.EntityFramework.Module;
using PostgresModule = ResearchBible.Library.EntityFramework.Postgres.Module;
using DomainModule = ResearchBible.Library.Module;

var builder = WebApplication.CreateBuilder(args);
EntityFrameworkModule.RegisterServices(builder.Services);
PostgresModule.RegisterServices(builder.Services, builder.Configuration);
DomainModule.RegisterServices(builder.Services);

builder.Services.AddFastEndpoints().SwaggerDocument(o =>
{
    o.AutoTagPathSegmentIndex = 2;
    o.UsePropertyNamingPolicy = false;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();
app.UseFastEndpoints().UseSwaggerGen();

using (var scope = app.Services.CreateScope())
{
    foreach (var startable in scope.ServiceProvider.GetServices<IStartable>())
    {
        startable.Run();
    }
}


app.Run();