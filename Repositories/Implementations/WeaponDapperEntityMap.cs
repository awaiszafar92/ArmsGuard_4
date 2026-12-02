using ARMSGUARD.Models;
using ARMSGUARD.Repositories.Interfaces;

namespace ARMSGUARD.Repositories.Implementations;

public sealed class WeaponDapperEntityMap : IDapperEntityMap<Weapon>
{
    public string TableName => "dbo.Weapons";
    public string KeyColumn => "WeaponId";
    public IReadOnlyList<string> InsertColumns { get; } = ["Name", "Category", "Manufacturer", "Description", "ImagePath", "CreatedDate"];
    public IReadOnlyList<string> UpdateColumns { get; } = ["Name", "Category", "Manufacturer", "Description", "ImagePath"];

    public int GetId(Weapon entity) => entity.WeaponId;
}