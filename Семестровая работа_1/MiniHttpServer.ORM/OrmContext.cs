namespace MiniHttpServer.ORM;

using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Npgsql;

/// <summary>
/// Реализация IOrmContext для PostgreSQL.
/// Внутри разделена на три приватных компонента:
/// QueryBuilder — строит SQL и параметры,
/// RowMapper — превращает строки результата в объекты C#,
/// Naming — общие правила имён и работы с типами.
/// </summary>
public sealed class OrmContext : IOrmContext
{
    private readonly string _connectionString;

    public OrmContext(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync<T>(
        string tableName,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        var (sql, parameters) = QueryBuilder.SelectAll(tableName);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = Prepare(sql, parameters, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return RowMapper.MapAll<T>(reader);
    }

    public async Task<int> InsertAsync<T>(
        string tableName,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        var (sql, parameters) = QueryBuilder.Insert(tableName, entity);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = Prepare(sql, parameters, connection);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> UpdateAsync<T>(
        string tableName,
        int id,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        var (sql, parameters) = QueryBuilder.Update(tableName, id, entity);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = Prepare(sql, parameters, connection);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> DeleteAsync(
        string tableName,
        int id,
        CancellationToken cancellationToken = default)
    {
        var (sql, parameters) = QueryBuilder.Delete(tableName, id);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = Prepare(sql, parameters, connection);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetFilteredAsync<T>(
        string tableName,
        string? search,
        string[]? colors,
        string[]? types,
        string[]? rarities,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        var (sql, parameters) = QueryBuilder.SelectByName(tableName, search, colors, types, rarities);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = Prepare(sql, parameters, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return RowMapper.MapAll<T>(reader);
    }

    public async Task<IReadOnlyList<T>> GetFilteredPagedAsync<T>(
        string tableName,
        string? search,
        string[]? colors,
        string[]? types,
        string[]? rarities,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        int offset = (page - 1) * pageSize;
        var (sql, parameters) = QueryBuilder.SelectByNamePaged(
            tableName, search, colors, types, rarities, pageSize, offset);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = Prepare(sql, parameters, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return RowMapper.MapAll<T>(reader);
    }

    public async Task<int> CountFilteredAsync(
        string tableName,
        string? search,
        string[]? colors,
        string[]? types,
        string[]? rarities,
        CancellationToken cancellationToken = default)
    {
        var (sql, parameters) = QueryBuilder.CountByName(tableName, search, colors, types, rarities);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = Prepare(sql, parameters, connection);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    private static NpgsqlCommand Prepare(
        string sql,
        Dictionary<string, object?> parameters,
        NpgsqlConnection connection)
    {
        var command = new NpgsqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }

    internal static class QueryBuilder
    {
        private static string BuildSearchWhere(string? search, Dictionary<string, object?> parameters)
        {
            if (string.IsNullOrWhiteSpace(search))
                return "";

            parameters["@search"] = $"%{search}%";
            return " WHERE (name ILIKE @search OR traits ILIKE @search OR effect ILIKE @search)";
        }

        private static void AppendFilterConditions(
            string[]? colors, string[]? types, string[]? rarities,
            StringBuilder sql, Dictionary<string, object?> parameters)
        {
            var conditions = new List<string>();

            if (colors != null && colors.Length > 0)
            {
                conditions.Add("color::text = ANY(@colors)");
                parameters["@colors"] = colors;
            }

            if (types != null && types.Length > 0)
            {
                conditions.Add("card_type::text = ANY(@types)");
                parameters["@types"] = types;
            }

            if (rarities != null && rarities.Length > 0)
            {
                conditions.Add("rarity::text = ANY(@rarities)");
                parameters["@rarities"] = rarities;
            }

            if (conditions.Count > 0)
            {
                if (sql.ToString().Contains("WHERE"))
                {
                    sql.Append(" AND ");
                }
                else
                {
                    sql.Append(" WHERE ");
                }
                sql.Append(string.Join(" AND ", conditions));
            }
        }

        public static (string Sql, Dictionary<string, object?> Parameters) SelectByName(
            string tableName, string? search, string[]? colors, string[]? types, string[]? rarities)
        {
            string safe = Naming.SafeIdentifier(tableName);
            var parameters = new Dictionary<string, object?>();
            var sql = new StringBuilder($"SELECT * FROM {safe}");
            sql.Append(BuildSearchWhere(search, parameters));
            AppendFilterConditions(colors, types, rarities, sql, parameters);
            return (sql.ToString(), parameters);
        }

        public static (string Sql, Dictionary<string, object?> Parameters) SelectByNamePaged(
            string tableName, string? search, string[]? colors, string[]? types, string[]? rarities,
            int limit, int offset)
        {
            string safe = Naming.SafeIdentifier(tableName);
            var parameters = new Dictionary<string, object?>();
            var sql = new StringBuilder($"SELECT * FROM {safe}");
            sql.Append(BuildSearchWhere(search, parameters));
            AppendFilterConditions(colors, types, rarities, sql, parameters);
            sql.Append(" LIMIT @limit OFFSET @offset");
            parameters["@limit"] = limit;
            parameters["@offset"] = offset;
            return (sql.ToString(), parameters);
        }

        public static (string Sql, Dictionary<string, object?> Parameters) CountByName(
            string tableName, string? search, string[]? colors, string[]? types, string[]? rarities)
        {
            string safe = Naming.SafeIdentifier(tableName);
            var parameters = new Dictionary<string, object?>();
            var sql = new StringBuilder($"SELECT COUNT(*) FROM {safe}");
            sql.Append(BuildSearchWhere(search, parameters));
            AppendFilterConditions(colors, types, rarities, sql, parameters);
            return (sql.ToString(), parameters);
        }

        public static (string Sql, Dictionary<string, object?> Parameters) SelectAll(
            string tableName)
        {
            string safe = Naming.SafeIdentifier(tableName);
            return ($"SELECT * FROM {safe}", new Dictionary<string, object?>());
        }

        public static (string Sql, Dictionary<string, object?> Parameters) Insert<T>(
            string tableName,
            T entity)
            where T : class
        {
            string safe = Naming.SafeIdentifier(tableName);
            var props = Naming.WritableProperties(typeof(T))
                .Where(p => p.Name != "Id")
                .ToArray();

            if (props.Length == 0)
                throw new InvalidOperationException(
                    $"Модель {typeof(T).Name} не имеет свойств для вставки.");

            var columns = string.Join(", ",
                props.Select(p => Naming.SafeIdentifier(Naming.ToColumnName(p.Name))));
            var placeholders = string.Join(", ",
                props.Select(p => $"@{p.Name}"));

            var sql = $"INSERT INTO {safe} ({columns}) VALUES ({placeholders})";

            var parameters = new Dictionary<string, object?>();
            foreach (var p in props)
                parameters[$"@{p.Name}"] = p.GetValue(entity);

            return (sql, parameters);
        }

        public static (string Sql, Dictionary<string, object?> Parameters) Update<T>(
            string tableName,
            int id,
            T entity)
            where T : class
        {
            string safe = Naming.SafeIdentifier(tableName);
            var props = Naming.WritableProperties(typeof(T))
                .Where(p => p.Name != "Id")
                .ToArray();

            var setClause = string.Join(", ",
                props.Select(p =>
                    $"{Naming.SafeIdentifier(Naming.ToColumnName(p.Name))} = @{p.Name}"));

            var sql = $"UPDATE {safe} SET {setClause} WHERE id = @Id";

            var parameters = new Dictionary<string, object?>();
            foreach (var p in props)
                parameters[$"@{p.Name}"] = p.GetValue(entity);
            parameters["@Id"] = id;

            return (sql, parameters);
        }

        public static (string Sql, Dictionary<string, object?> Parameters) Delete(
            string tableName,
            int id)
        {
            string safe = Naming.SafeIdentifier(tableName);
            var parameters = new Dictionary<string, object?> { { "@Id", id } };
            return ($"DELETE FROM {safe} WHERE id = @Id", parameters);
        }
    }

    internal static class RowMapper
    {
        public static IReadOnlyList<T> MapAll<T>(NpgsqlDataReader reader)
            where T : class, new()
        {
            var result = new List<T>();
            var props = Naming.WritableProperties(typeof(T));
            var columnIndexes = ReadColumnIndexes(reader);

            while (reader.Read())
                result.Add(MapRow<T>(reader, props, columnIndexes));

            return result;
        }

        private static Dictionary<string, int> ReadColumnIndexes(NpgsqlDataReader reader)
        {
            var indexes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < reader.FieldCount; i++)
                indexes[reader.GetName(i)] = i;
            return indexes;
        }

        private static T MapRow<T>(
            NpgsqlDataReader reader,
            PropertyInfo[] props,
            Dictionary<string, int> columnIndexes)
            where T : class, new()
        {
            var entity = new T();

            foreach (var prop in props)
            {
                string columnName = Naming.ToColumnName(prop.Name);
                if (!columnIndexes.TryGetValue(columnName, out int ordinal))
                    continue;

                object? value = ReadValue(reader, ordinal, prop.PropertyType);
                prop.SetValue(entity, value);
            }

            return entity;
        }

        private static object? ReadValue(
            NpgsqlDataReader reader,
            int ordinal,
            Type targetType)
        {
            if (reader.IsDBNull(ordinal))
            {
                bool nullable = !targetType.IsValueType ||
                                Nullable.GetUnderlyingType(targetType) != null;
                return nullable ? null : Activator.CreateInstance(targetType);
            }

            object dbValue = reader.GetValue(ordinal);
            Type underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (underlying.IsInstanceOfType(dbValue))
                return dbValue;

            if (underlying.IsEnum)
                return Enum.ToObject(underlying, dbValue);

            return Convert.ChangeType(dbValue, underlying);
        }
    }

    internal static class Naming
    {
        public static string SafeIdentifier(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier) ||
                !Regex.IsMatch(identifier, @"^[A-Za-z_][A-Za-z0-9_]*$"))
            {
                throw new ArgumentException(
                    $"Недопустимое имя SQL-идентификатора: {identifier}",
                    nameof(identifier));
            }

            return $"\"{identifier.ToLowerInvariant()}\"";
        }

        public static string ToColumnName(string propertyName)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < propertyName.Length; i++)
            {
                char c = propertyName[i];
                if (char.IsUpper(c) && i > 0)
                    sb.Append('_');
                sb.Append(char.ToLowerInvariant(c));
            }

            return sb.ToString();
        }

        public static PropertyInfo[] WritableProperties(Type type) =>
            type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanWrite && p.SetMethod?.IsPublic == true)
                .ToArray();
    }
}