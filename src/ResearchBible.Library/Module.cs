using System;
using Microsoft.Extensions.DependencyInjection;

namespace ResearchBible.Library;

public static class Module
{
    public static void RegisterServices(IServiceCollection services)
    {
        var license = Environment.GetEnvironmentVariable("MEDIATR_LICENSE");
        services.AddMediatR(mc =>
        {
            mc.RegisterServicesFromAssembly(typeof(Module).Assembly);
            if (!string.IsNullOrWhiteSpace(license))
            {
                mc.LicenseKey = license;
            }
        });
    }
}