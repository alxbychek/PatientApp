using Microsoft.Extensions.DependencyInjection;
using PatientApp.Application.Services.Implementations;
using PatientApp.Application.Services.Interfaces;

namespace PatientApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPatientService, PatientService>();
        return services;
    }
}
