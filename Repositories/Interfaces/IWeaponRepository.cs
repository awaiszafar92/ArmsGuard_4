using ARMSGUARD.Models;

namespace ARMSGUARD.Repositories.Interfaces;

public interface IWeaponRepository : IGenericRepository<Weapon>
{
    Task<IReadOnlyList<Weapon>> SearchAsync(
        string? term,
        string? category,
        string? manufacturer,
        CancellationToken cancellationToken = default);

    Task<Weapon?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetDistinctCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetDistinctManufacturersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Weapon>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<string, int>> GetCategoryCountsAsync(CancellationToken cancellationToken = default);
}
