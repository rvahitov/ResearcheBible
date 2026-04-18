using Microsoft.Extensions.DependencyInjection;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.EntityFramework.Port;

namespace ResearchBible.Library.EntityFramework;

public static class Module
{
    public static void RegisterServices(IServiceCollection services)
    {
        services.AddTransient<TextUnitRepository>(sp =>
        {
            var dbContext = sp.GetRequiredService<LibraryDataContext>();
            return new TextUnitRepository(dbContext);
        });
        services.AddTransient<IAggregateRootRepository<TextUnit, TextUnitId>>(sp =>
            sp.GetRequiredService<TextUnitRepository>()
        );
        services.AddTransient<ITextUnitRepository>(sp => sp.GetRequiredService<TextUnitRepository>());
    }
}