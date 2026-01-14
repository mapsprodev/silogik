using System.Data;

namespace Silogik.MAPS.Application.Common.Interfaces;

public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y retorna una conexión a base de datos abierta o lista para usarse.
    /// </summary>
    IDbConnection CreateConnection();
}