using ARMSGUARD.Models;

namespace ARMSGUARD.Repositories.Interfaces;

public interface IMarketplaceEnquiryRepository : IGenericRepository<MarketplaceEnquiry>
{
    Task<IReadOnlyList<MarketplaceEnquiry>> GetByRequesterEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MarketplaceEnquiry>> GetByStatusAsync(string status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MarketplaceEnquiry>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<string, int>> GetStatusCountsAsync(CancellationToken cancellationToken = default);
}
