using System.ComponentModel.DataAnnotations;

namespace ARMSGUARD.Models;

public sealed class MarketplaceEnquiry
{
    public int EnquiryId { get; set; }

    [Required, StringLength(120)]
    public string ItemName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string RequesterEmail { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Status { get; set; } = MarketplaceEnquiryStatuses.Submitted;

    public DateTime CreatedDate { get; set; }
}

public static class MarketplaceEnquiryStatuses
{
    public const string Submitted = "Submitted";
    public const string UnderReview = "Under Review";
    public const string Responded = "Responded";
    public const string Closed = "Closed";

    public static IReadOnlyList<string> All { get; } =
    [
        Submitted,
        UnderReview,
        Responded,
        Closed
    ];

    public static bool IsValid(string? status) => All.Contains(status, StringComparer.Ordinal);
}
