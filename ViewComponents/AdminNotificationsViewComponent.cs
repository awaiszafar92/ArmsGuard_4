using ARMSGUARD.Models;
using ARMSGUARD.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ARMSGUARD.ViewComponents;

public sealed class AdminNotificationsViewComponent(IMarketplaceEnquiryRepository enquiryRepository) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var cancellationToken = HttpContext.RequestAborted;
        var pendingCount = await enquiryRepository.GetPendingCountAsync(cancellationToken);
        var recent = await enquiryRepository.GetRecentAsync(4, cancellationToken);
        return View(new AdminNotificationsViewModel(pendingCount, recent));
    }
}

public sealed record AdminNotificationsViewModel(
    int PendingCount,
    IReadOnlyList<MarketplaceEnquiry> RecentEnquiries);
