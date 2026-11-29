using Microsoft.Extensions.DependencyInjection;

namespace MTSS.Simulation;

public static class SimulationModuleExtensions
{
    public static IServiceCollection AddMtssSimulation(this IServiceCollection services)
    {
        // Les services du moteur de simulation (MOD-11 / MOD-12) seront enregistres ici.
        return services;
    }
}
