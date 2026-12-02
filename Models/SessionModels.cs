namespace ARMSGUARD.Models;

public sealed record RecentWeaponSessionItem(
    string Id,
    string Name,
    string Category,
    string Manufacturer,
    string ImagePath,
    DateTime ViewedAtUtc);

public sealed record SavedWeaponSessionItem(
    string Id,
    string Name,
    string Category,
    string Manufacturer,
    string ImagePath,
    DateTime SavedAtUtc);

public sealed record CatalogFilterSessionState(
    string? Term,
    string? Category,
    string? Manufacturer)
{
    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(Term)
        || !string.IsNullOrWhiteSpace(Category)
        || !string.IsNullOrWhiteSpace(Manufacturer);
}

public sealed record AdminSessionSnapshot(
    string? SignedInEmail,
    string? DisplayName,
    string? Role,
    DateTime? SessionStartedAtUtc,
    string? LastVisitedSection,
    int ActionsPerformed,
    int RecentWeaponsCount,
    int SavedWeaponsCount,
    string SessionIdPreview);

public sealed class WeaponCatalogViewModel
{
    public IReadOnlyList<Weapon> Weapons { get; init; } = [];
    public IReadOnlyList<string> Categories { get; init; } = [];
    public IReadOnlyList<string> Manufacturers { get; init; } = [];
    public CatalogFilterSessionState ActiveFilters { get; init; } = new(null, null, null);
    public IReadOnlySet<string> SavedWeaponIds { get; init; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
}

public sealed class MarketplaceIndexViewModel
{
    public IReadOnlyList<Weapon> Weapons { get; init; } = [];
    public IReadOnlyList<string> Categories { get; init; } = [];
    public IReadOnlyList<MarketplaceEnquiry> UserEnquiries { get; init; } = [];
    public IReadOnlySet<string> SavedWeaponIds { get; init; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
}
