namespace ARMSGUARD.Repositories.Interfaces;

public interface IDapperEntityMap<TEntity> where TEntity : class
{
    string TableName { get; }
    string KeyColumn { get; }
    IReadOnlyList<string> InsertColumns { get; }
    IReadOnlyList<string> UpdateColumns { get; }
    int GetId(TEntity entity);
}