using ARMSGUARD.Services;
using Microsoft.AspNetCore.Mvc;

namespace ARMSGUARD.ViewComponents;

public sealed class SessionStatusBadgeViewComponent(IUserSessionService sessionService) : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var savedCount = sessionService.GetSavedWeapons().Count;
        var recentCount = sessionService.GetRecentlyViewedWeapons().Count;
        return View(new SessionStatusBadgeViewModel(savedCount, recentCount));
    }
}

public sealed record SessionStatusBadgeViewModel(int SavedCount, int RecentCount);
