using System.Text.RegularExpressions;
using ARMSGUARD.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace ARMSGUARD.Repositories.Implementations;

public class DapperRepository<TEntity>(
    IConfiguration configuration,
    IDapperEntityMap<TEntity> entityMap) : IGenericRepository<TEntity>
    where TEntity : class
{
    private static readonly Regex IdentifierPattern = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly string _table = QuoteTableName(entityMap.TableName);
    private readonly string _keyColumn = QuoteIdentifier(entityMap.KeyColumn);
    private readonly string[] _insertColumns = entityMap.InsertColumns.Select(QuoteIdentifier).ToArray();
    private readonly string[] _updateColumns = entityMap.UpdateColumns.Select(QuoteIdentifier).ToArray();

    protected string TableName => _table;
    protected string KeyColumn => _keyColumn;
    protected string SelectColumns => string.Join(", ", new[] { _keyColumn }.Concat(_insertColumns));

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var sql = $"SELECT {SelectColumns} FROM {_table} ORDER BY {_keyColumn};";
        await using var connection = CreateConnection();
        var rows = await connection.QueryAsync<TEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.AsList();
    }

    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var sql = $"SELECT {SelectColumns} FROM {_table} WHERE {_keyColumn} = @Id;";
        await using var connection = CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<TEntity>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public virtual async Task<int> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var columnList = string.Join(", ", _insertColumns);
        var parameterList = string.Join(", ", entityMap.InsertColumns.Select(column => $"@{column}"));
        var sql = $"INSERT INTO {_table} ({columnList}) OUTPUT INSERTED.{_keyColumn} VALUES ({parameterList});";
        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(sql, entity, cancellationToken: cancellationToken));
    }

    public virtual async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var assignments = string.Join(", ", entityMap.UpdateColumns.Select((column, index) => $"{_updateColumns[index]} = @{column}"));
        var sql = $"UPDATE {_table} SET {assignments} WHERE {_keyColumn} = @Id;";
        var parameters = new DynamicParameters(entity);
        parameters.Add("Id", entityMap.GetId(entity));
        await using var connection = CreateConnection();
        return await connection.ExecuteAsync(new CommandDefinition(sql, parameters, cancellationToken: cancellationToken)) == 1;
    }

    public virtual async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var sql = $"DELETE FROM {_table} WHERE {_keyColumn} = @Id;";
        await using var connection = CreateConnection();
        return await connection.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken)) == 1;
    }

    protected SqlConnection CreateConnection()
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Configure the DefaultConnection connection string before using the Dapper repository.");
        }

        return new SqlConnection(connectionString);
    }

    protected static string EscapeLikePattern(string value) =>
        value
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_")
            .Replace("[", @"\[");

    private static string QuoteTableName(string tableName) =>
        string.Join('.', tableName.Split('.').Select(QuoteIdentifier));

    private static string QuoteIdentifier(string identifier)
    {
        if (!IdentifierPattern.IsMatch(identifier))
        {
            throw new InvalidOperationException($"Invalid Dapper entity-map identifier '{identifier}'.");
        }

        return $"[{identifier}]";
    }
}
