using ARMSGUARD.Models;

namespace ARMSGUARD.Services;

public interface IUserSessionService
{
    void RecordWeaponView(RecentWeaponSessionItem item);
    IReadOnlyList<RecentWeaponSessionItem> GetRecentlyViewedWeapons();
    void ClearRecentlyViewedWeapons();

    bool ToggleSavedWeapon(SavedWeaponSessionItem item);
    void RemoveSavedWeapon(string id);
    void ClearSavedWeapons();
    IReadOnlyList<SavedWeaponSessionItem> GetSavedWeapons();
    bool IsWeaponSaved(string id);

    void SaveCatalogFilters(CatalogFilterSessionState filters);
    CatalogFilterSessionState GetCatalogFilters();
    void ClearCatalogFilters();

    void RecordLogin(string email, string displayName, string role);
    void RecordAdminVisit(string sectionName);
    void IncrementAdminAction();
    AdminSessionSnapshot GetAdminSessionSnapshot();
    void ClearSession();
}
