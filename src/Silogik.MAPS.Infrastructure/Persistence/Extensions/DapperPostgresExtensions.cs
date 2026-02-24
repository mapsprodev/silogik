using Dapper;
using System.Data;
using System.Reflection;

namespace Silogik.MAPS.Infrastructure.Persistence.Extensions
{
    public static class DapperPostgresExtensions
    {
        /// <summary>
        /// Ejecuta una Función de PostgreSQL que retorna un valor escalar (int, bool, string)
        /// Construye dinámicamente: SELECT NombreFuncion(@param1, @param2...)
        /// </summary>
        public static async Task<T?> ExecuteFunctionScalarAsync<T>(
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

        /// <summary>
        /// Ejecuta una Función de PostgreSQL que retorna filas (Tabla)
        /// Construye dinámicamente: SELECT * FROM NombreFuncion(@param1, @param2...)
        /// </summary>
        public static async Task<T?> QuerySingleAsync<T>(
            this IDbConnection connection,
            string functionName,
            object parameters)
        {
            var sql = BuildFunctionCall(functionName.ToLower(), parameters, isTableValued: true);

            var row = await connection.QuerySingleAsync<T>(
                sql
            );

            if(row is null)
            return default;

            return row;

        }

        public static async Task<IEnumerable<T>?> QueryFunctionAsync<T>(
           this IDbConnection connection,
           string functionName,
           object parameters)
        {
            var sql = BuildFunctionCall(functionName.ToLower(), parameters, isTableValued: true);

            var rows = await connection.QueryAsync<T>(
                sql
            );

            if (rows is null)
                return default;

            return rows;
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


        /// <summary>
        /// Construye un CommandDefinition para invocar una función de PostgreSQL.
        /// - Si isTableValued = true -> SELECT * FROM schema.fn(@p1, @p2)
        /// - Si isTableValued = false -> SELECT schema.fn(@p1, @p2)
        /// </summary>
        public static CommandDefinition BuildFunctionCommand(
            string functionName,
            object? parameters = null,
            bool isTableValued = false,
            IDbTransaction? transaction = null,
            int? commandTimeout = null,
            CancellationToken cancellationToken = default,
            bool toLower = true,
            bool quoteIdentifiers = false)
        {
            if (string.IsNullOrWhiteSpace(functionName))
                throw new ArgumentException("functionName es requerido.", nameof(functionName));

            var fn = NormalizeFunctionName(functionName, toLower, quoteIdentifiers);
            var args = BuildNamedArgs(parameters);

            // SELECT * FROM schema.fn(@a, @b)  |  SELECT schema.fn(@a, @b)
            var sql = isTableValued
                ? $"select * from {fn}({args})"
                : $"select {fn}({args})";

            return new CommandDefinition(
                commandText: sql,
                parameters: parameters,
                transaction: transaction,
                commandTimeout: commandTimeout,
                cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Variante para funciones escalares: return CommandDefinition con SELECT schema.fn(@a,...).
        /// Útil con ExecuteScalarAsync<T>;.
        /// </summary>
        public static CommandDefinition BuildScalarFunctionCommand(
            string functionName,
            object? parameters = null,
            IDbTransaction? transaction = null,
            int? commandTimeout = null,
            CancellationToken cancellationToken = default,
            bool toLower = true,
            bool quoteIdentifiers = false)
            => BuildFunctionCommand(functionName, parameters, isTableValued: false, transaction, commandTimeout, cancellationToken, toLower, quoteIdentifiers);

        // ======================== Helpers internos ========================

        private static string NormalizeFunctionName(string functionName, bool toLower, bool quoteIdentifiers)
        {
            // Soporta "schema.fn" o solo "fn"
            var parts = functionName.Trim();

            if (toLower && !quoteIdentifiers)
                parts = parts.ToLowerInvariant();

            if (!quoteIdentifiers)
                return parts; // sin quoting

            // Con quoting: "schema"."fn" o "fn"
            var tokens = parts.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (tokens.Length == 1)
                return $"\"{tokens[0]}\"";
            if (tokens.Length == 2)
                return $"\"{tokens[0]}\".\"{tokens[1]}\"";

            throw new ArgumentException($"Nombre de función no válido: {functionName}. Use schema.fn o fn.");
        }

        /// <summary>
        /// Construye la lista de placeholders usando los nombres de las propiedades públicas del objeto parameters:
        /// @Prop1, @Prop2, ...
        /// - Si parameters es null -> ""
        /// - Si es DynamicParameters -> no hay una API pública para enumerar nombres; devuelve cadena vacía (pasa parámetros como están).
        /// </summary>
        private static string BuildNamedArgs(object? parameters)
        {
            if (parameters is null) return string.Empty;

            if (parameters is DynamicParameters)
            {
                // No hay una forma pública de enumerar sus nombres. Recomendación:
                // - Pasa anonymous object para generar los placeholders, O
                // - Escribe la llamada con placeholders a mano.
                return string.Empty;
            }

            var props = parameters.GetType()
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead)
                .Select(p => "@" + p.Name);

            return string.Join(", ", props);
        }

    }
}
