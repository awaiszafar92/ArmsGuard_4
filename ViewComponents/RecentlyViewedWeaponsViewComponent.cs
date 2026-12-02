using ARMSGUARD.Models;
using ARMSGUARD.Services;
using Microsoft.AspNetCore.Mvc;

namespace ARMSGUARD.ViewComponents;

public sealed class RecentlyViewedWeaponsViewComponent(IUserSessionService sessionService) : ViewComponent
{
    public IViewComponentResult Invoke(string? currentId = null, int maxItems = 4, bool showEmptyPrompt = false)
    {
        var items = sessionService.GetRecentlyViewedWeapons()
            .Where(item => string.IsNullOrWhiteSpace(currentId)
                || !string.Equals(item.Id, currentId, StringComparison.OrdinalIgnoreCase))
            .Take(Math.Clamp(maxItems, 1, 6))
            .ToList();

        var model = new RecentlyViewedWeaponsViewModel(items, showEmptyPrompt);
        return View(model);
    }
}

public sealed record RecentlyViewedWeaponsViewModel(
    IReadOnlyList<RecentWeaponSessionItem> Items,
    bool ShowEmptyPrompt);
