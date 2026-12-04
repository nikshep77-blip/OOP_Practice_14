using Xunit;
using OopAssignment.GameSystem;

namespace Lab2.Tests;

public class CombatStatsTests
{
    [Fact]
    public void CombatStats_AreSavedInModel()
    {
        var character = new Mage("Astra");

        character.ConfigureCombatStats(0.25, 150);

        var model = character.ToModel();

        Assert.Equal(0.25, model.Resistance);
        Assert.Equal(150, model.Speed);
    }

    [Fact]
    public void CombatStats_AreRestoredFromMemento()
    {
        var character = new Mage("Astra");

        character.ConfigureCombatStats(0.25, 150);

        var snapshot = character.CreateMemento();

        character.ConfigureCombatStats(0, 100);

        character.RestoreMemento(snapshot);

        Assert.Equal(0.25, character.Resistance);
        Assert.Equal(150, character.Speed);
    }

    [Fact]
    public void CombatStats_AreLimitedToValidRange()
    {
        var character = new Mage("Astra");

        character.ConfigureCombatStats(2, 0);

        Assert.Equal(1.0, character.Resistance);
        Assert.Equal(1, character.Speed);
    }
}
