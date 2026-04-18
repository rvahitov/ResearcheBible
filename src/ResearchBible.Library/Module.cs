using Microsoft.Extensions.DependencyInjection;

namespace ResearchBible.Library;

public static class Module
{
    public static void RegisterServices(IServiceCollection services)
    {
        services.AddMediatR(mc => { mc.RegisterServicesFromAssembly(typeof(Module).Assembly); });
    }
}