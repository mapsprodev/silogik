using Microsoft.Extensions.DependencyInjection;
using Silogik.MAPS.Application.Common.Interfaces;
using Silogik.MAPS.Domain.Interfaces;
using Silogik.MAPS.Infrastructure.Persistence;
using Silogik.MAPS.Infrastructure.Persistence.Repositories;
using Silogik.MAPS.Infrastructure.Authentication;
using Silogik.MAPS.Infrastructure.Services; 

namespace Silogik.MAPS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {

        // 1. Conexión a BD
        services.AddScoped<IDbConnectionFactory, PostgreSqlConnectionFactory>();

        // 2. Repositorios
        services.AddScoped<IUserRepository, UserRepository>();

        // 3. Servicios de Infraestructura
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }
}