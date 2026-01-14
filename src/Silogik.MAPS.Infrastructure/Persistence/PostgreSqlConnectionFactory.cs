using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Silogik.MAPS.Application.Common.Interfaces;

namespace Silogik.MAPS.Infrastructure.Persistence;

public class PostgreSqlConnectionFactory : IDbConnectionFactory
{
    private readonly IConfiguration _configuration;

    public PostgreSqlConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection CreateConnection()
    {
        // Obtenemos el connection string del appsettings.json
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        
        // Retornamos una nueva conexión de Npgsql
        return new NpgsqlConnection(connectionString);
    }
}