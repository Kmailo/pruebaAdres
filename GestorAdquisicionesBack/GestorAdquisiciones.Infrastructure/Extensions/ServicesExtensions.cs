using GestorAdquisiciones.Domain.Ports;
using GestorAdquisiciones.Infrastructure.Adapters;
using Microsoft.Extensions.DependencyInjection;

namespace ApiActivacionesCredito.Infrastructure.Extensions;
public static class RepositorioExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddTransient(typeof(IAdquisicionRepository), typeof(AdquisicionRepository));
        services.AddTransient(typeof(IHistorialAdquisicionRepository), typeof(HistorialAdquisicionRepository));

        return services;
    }

}
