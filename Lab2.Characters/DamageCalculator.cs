namespace OopAssignment.GameSystem;

public static class DamageCalculator
{
    public static int CalculatePhysical(
        int attack, int armor,
        int defenseBonus = 0,
        double resistance = 0)
    {
        resistance = Math.Clamp(resistance, 0, 1);

        double damage = Math.Max(
            0, attack - armor - defenseBonus);

        return (int)Math.Floor(
            damage * (1 - resistance));
    }

    public static int CalculateMagic(
        int attack, double resistance = 0)
    {
        resistance = Math.Clamp(resistance, 0, 1);

        return (int)Math.Floor(
            Math.Max(0, attack) * (1 - resistance));
    }
}
