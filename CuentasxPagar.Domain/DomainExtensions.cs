using Microsoft.Extensions.DependencyInjection;

namespace CuentasxPagar.Domain;

public static class DomainExtensions
{
    public static void RegisterDomain(this IServiceCollection services)
    {
        services.AddScoped<CommandRouter>();
        
    }
}