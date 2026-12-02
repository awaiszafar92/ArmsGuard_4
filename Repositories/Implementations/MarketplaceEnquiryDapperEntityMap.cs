using ARMSGUARD.Models;
using ARMSGUARD.Repositories.Interfaces;

namespace ARMSGUARD.Repositories.Implementations;

public sealed class MarketplaceEnquiryDapperEntityMap : IDapperEntityMap<MarketplaceEnquiry>
{
    public string TableName => "dbo.MarketplaceEnquiries";
    public string KeyColumn => "EnquiryId";
    public IReadOnlyList<string> InsertColumns { get; } = ["ItemName", "RequesterEmail", "Status", "CreatedDate"];
    public IReadOnlyList<string> UpdateColumns { get; } = ["Status"];

    public int GetId(MarketplaceEnquiry entity) => entity.EnquiryId;
}
