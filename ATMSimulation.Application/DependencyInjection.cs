using ATMSimulation.Application.Interfaces;
using ATMSimulation.Application.UseCases;
using ATMSimulation.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ATMSimulation.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICalculadoraComision>(_ => new CalculadorComisionService());
        services.AddScoped<IRetiroEfectivoService, RetiroEfectivoService>();

        return services;
    }
}
