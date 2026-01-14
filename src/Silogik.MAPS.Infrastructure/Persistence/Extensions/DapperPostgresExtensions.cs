using System.Data;
using Dapper;

namespace Silogik.MAPS.Infrastructure.Persistence.Extensions
{
    public static class DapperPostgresExtensions
    {
        /// <summary>
        /// Ejecuta una Función de PostgreSQL que retorna un valor escalar (int, bool, string)
        /// Construye dinámicamente: SELECT NombreFuncion(@param1, @param2...)
        /// </summary>
        public static async Task<T> ExecuteFunctionScalarAsync<T>(
            this IDbConnection connection,
            string functionName,
            object parameters)
        {
            var sql = BuildFunctionCall(functionName.ToLower(), parameters);
            return await connection.ExecuteScalarAsync<T>(sql, parameters);
        }

        /// <summary>
        /// Ejecuta una Función de PostgreSQL que retorna filas (Tabla)
        /// Construye dinámicamente: SELECT * FROM NombreFuncion(@param1, @param2...)
        /// </summary>
        public static async Task<IEnumerable<TReturn>> QueryFunctionAsync<TFirst, TSecond, TReturn>(
            this IDbConnection connection,
            string functionName,
            Func<TFirst, TSecond, TReturn> map,
            object parameters,
            string splitOn = "Id")
        {
            var sql = BuildFunctionCall(functionName.ToLower(), parameters, isTableValued: true);

            return await connection.QueryAsync(
                sql,
                map,
                parameters,
                splitOn: splitOn
            );
        }

        // Método privado que construye el string SQL usando Reflexión ligera
        private static string BuildFunctionCall(string functionName, object parameters, bool isTableValued = false)
        {
            // Obtenemos los nombres de las propiedades del objeto anónimo (ej: p_email, p_password)
            var propertyNames = parameters.GetType()
                .GetProperties()
                .Select(p => "@" + p.Name);

            var paramList = string.Join(", ", propertyNames);

            // Si retorna tabla: SELECT * FROM funcion(...)
            // Si es escalar: SELECT funcion(...)
            return isTableValued
                ? $"SELECT * FROM {functionName}({paramList})"
                : $"SELECT {functionName}({paramList})";
        }
    }
}
