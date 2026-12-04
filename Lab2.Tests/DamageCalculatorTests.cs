using Xunit;
using OopAssignment.GameSystem;

namespace Lab2.Tests;

public class DamageCalculatorTests
{
    [Theory]
    [InlineData(20, 5, 0, 0.0, 15)]
    [InlineData(5, 10, 0, 0.0, 0)]
    [InlineData(20, 5, 5, 0.0, 10)]
    [InlineData(20, 0, 0, 0.5, 10)]
    [InlineData(20, 0, 0, 1.0, 0)]
    public void PhysicalDamage_IsCalculatedCorrectly(
        int attack, int armor, int defense,
        double resistance, int expected)
    {
        Assert.Equal(expected,
            DamageCalculator.CalculatePhysical(
                attack, armor, defense, resistance));
    }

    [Theory]
    [InlineData(20, 0.0, 20)]
    [InlineData(20, 0.5, 10)]
    [InlineData(20, 1.0, 0)]
    public void MagicDamage_IsCalculatedCorrectly(
        int attack, double resistance, int expected)
    {
        Assert.Equal(expected,
            DamageCalculator.CalculateMagic(
                attack, resistance));
    }
}
