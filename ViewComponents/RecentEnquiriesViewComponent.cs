using ARMSGUARD.Models;
using ARMSGUARD.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ARMSGUARD.ViewComponents;

public sealed class RecentEnquiriesViewComponent(IMarketplaceEnquiryRepository enquiryRepository) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int count = 5)
    {
        var enquiries = await enquiryRepository.GetRecentAsync(count, HttpContext.RequestAborted);
        return View(enquiries);
    }
}
