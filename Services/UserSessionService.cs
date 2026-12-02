using ARMSGUARD.Models;

namespace ARMSGUARD.Services;

public sealed class UserSessionService(IHttpContextAccessor httpContextAccessor) : IUserSessionService
{
    private const string RecentWeaponsKey = "ArmsGuard.RecentWeapons";
    private const string SavedWeaponsKey = "ArmsGuard.SavedWeapons";
    private const string CatalogFiltersKey = "ArmsGuard.CatalogFilters";
    private const string SignedInEmailKey = "ArmsGuard.SignedInEmail";
    private const string DisplayNameKey = "ArmsGuard.DisplayName";
    private const string UserRoleKey = "ArmsGuard.UserRole";
    private const string SessionStartedKey = "ArmsGuard.SessionStartedAtUtc";
    private const string AdminLastSectionKey = "ArmsGuard.Admin.LastSection";
    private const string AdminActionsCountKey = "ArmsGuard.Admin.ActionsCount";
    private const int MaxRecentItems = 6;
    private const int MaxSavedItems = 20;

    private ISession? Session => httpContextAccessor.HttpContext?.Session;

    public void RecordWeaponView(RecentWeaponSessionItem item)
    {
        if (Session is null)
        {
            return;
        }

        var items = GetRecentlyViewedWeapons()
            .Where(existing => !string.Equals(existing.Id, item.Id, StringComparison.OrdinalIgnoreCase))
            .Prepend(item)
            .Take(MaxRecentItems)
            .ToList();

        Session.SetJson(RecentWeaponsKey, items);
    }

    public IReadOnlyList<RecentWeaponSessionItem> GetRecentlyViewedWeapons()
    {
        if (Session is null)
        {
            return [];
        }

        return Session.GetJson<List<RecentWeaponSessionItem>>(RecentWeaponsKey) ?? [];
    }

    public void ClearRecentlyViewedWeapons() => Session?.Remove(RecentWeaponsKey);

    public bool ToggleSavedWeapon(SavedWeaponSessionItem item)
    {
        if (Session is null)
        {
            return false;
        }

        var items = GetSavedWeapons().ToList();
        var existingIndex = items.FindIndex(existing =>
            string.Equals(existing.Id, item.Id, StringComparison.OrdinalIgnoreCase));

        if (existingIndex >= 0)
        {
            items.RemoveAt(existingIndex);
            Session.SetJson(SavedWeaponsKey, items);
            return false;
        }

        items.Insert(0, item);
        if (items.Count > MaxSavedItems)
        {
            items = items.Take(MaxSavedItems).ToList();
        }

        Session.SetJson(SavedWeaponsKey, items);
        return true;
    }

    public void RemoveSavedWeapon(string id)
    {
        if (Session is null || string.IsNullOrWhiteSpace(id))
        {
            return;
        }

        var items = GetSavedWeapons()
            .Where(existing => !string.Equals(existing.Id, id, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Session.SetJson(SavedWeaponsKey, items);
    }

    public void ClearSavedWeapons() => Session?.Remove(SavedWeaponsKey);

    public IReadOnlyList<SavedWeaponSessionItem> GetSavedWeapons()
    {
        if (Session is null)
        {
            return [];
        }

        return Session.GetJson<List<SavedWeaponSessionItem>>(SavedWeaponsKey) ?? [];
    }

    public bool IsWeaponSaved(string id) =>
        !string.IsNullOrWhiteSpace(id)
        && GetSavedWeapons().Any(item => string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase));

    public void SaveCatalogFilters(CatalogFilterSessionState filters)
    {
        if (Session is null)
        {
            return;
        }

        if (!filters.HasActiveFilters)
        {
            Session.Remove(CatalogFiltersKey);
            return;
        }

        Session.SetJson(CatalogFiltersKey, filters);
    }

    public CatalogFilterSessionState GetCatalogFilters()
    {
        if (Session is null)
        {
            return new CatalogFilterSessionState(null, null, null);
        }

        return Session.GetJson<CatalogFilterSessionState>(CatalogFiltersKey)
            ?? new CatalogFilterSessionState(null, null, null);
    }

    public void ClearCatalogFilters() => Session?.Remove(CatalogFiltersKey);

    public void RecordLogin(string email, string displayName, string role)
    {
        if (Session is null)
        {
            return;
        }

        Session.SetString(SignedInEmailKey, email);
        Session.SetString(DisplayNameKey, displayName);
        Session.SetString(UserRoleKey, role);
        Session.SetString(SessionStartedKey, DateTime.UtcNow.ToString("O"));
        Session.SetInt32(AdminActionsCountKey, 0);
    }

    public void RecordAdminVisit(string sectionName)
    {
        if (Session is null)
        {
            return;
        }

        EnsureSessionStart();
        Session.SetString(AdminLastSectionKey, sectionName);
    }

    public void IncrementAdminAction()
    {
        if (Session is null)
        {
            return;
        }

        EnsureSessionStart();
        var current = Session.GetInt32(AdminActionsCountKey) ?? 0;
        Session.SetInt32(AdminActionsCountKey, current + 1);
    }

    public AdminSessionSnapshot GetAdminSessionSnapshot()
    {
        var session = Session;
        if (session is null)
        {
            return new AdminSessionSnapshot(null, null, null, null, null, 0, 0, 0, "Unavailable");
        }

        EnsureSessionStart();
        var startedText = session.GetString(SessionStartedKey);
        DateTime? startedAt = DateTime.TryParse(startedText, out var parsed)
            ? DateTime.SpecifyKind(parsed.ToUniversalTime(), DateTimeKind.Utc)
            : null;

        var sessionId = session.Id;
        var preview = string.IsNullOrEmpty(sessionId)
            ? "New"
            : sessionId.Length <= 8
                ? sessionId
                : $"{sessionId[..4]}…{sessionId[^4..]}";

        var user = httpContextAccessor.HttpContext?.User;
        return new AdminSessionSnapshot(
            SignedInEmail: session.GetString(SignedInEmailKey) ?? user?.Identity?.Name,
            DisplayName: session.GetString(DisplayNameKey) ?? user?.Identity?.Name,
            Role: session.GetString(UserRoleKey) ?? (user?.IsInRole("Administrator") == true ? "Administrator" : "User"),
            SessionStartedAtUtc: startedAt,
            LastVisitedSection: session.GetString(AdminLastSectionKey) ?? "Dashboard",
            ActionsPerformed: session.GetInt32(AdminActionsCountKey) ?? 0,
            RecentWeaponsCount: GetRecentlyViewedWeapons().Count,
            SavedWeaponsCount: GetSavedWeapons().Count,
            SessionIdPreview: preview);
    }

    public void ClearSession() => Session?.Clear();

    private void EnsureSessionStart()
    {
        if (Session is not null && string.IsNullOrEmpty(Session.GetString(SessionStartedKey)))
        {
            Session.SetString(SessionStartedKey, DateTime.UtcNow.ToString("O"));
        }
    }
}
