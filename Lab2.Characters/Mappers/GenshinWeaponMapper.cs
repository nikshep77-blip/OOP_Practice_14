using Lab2.Infra;

namespace OopAssignment.GameSystem;

public static class GenshinWeaponMapper
{
    public static Item Map(GenshinWeaponDto dto)
    {
        return new Item(
            dto.Name,
            0,
            0,
            dto.BaseAttack);
    }
}