using Microsoft.Extensions.DependencyInjection;
using Silogik.MAPS.Application.Interfaces;
using Silogik.MAPS.Application.Services;

namespace Silogik.MAPS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}