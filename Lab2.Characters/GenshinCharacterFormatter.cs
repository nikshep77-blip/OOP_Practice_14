using OopAssignment.TextSystem;

namespace OopAssignment.GameSystem;

public static class GenshinCharacterFormatter
{
    public static string Format(Character character)
    {
        var document = new Text();

        var heading = new Heading(character.Name, 1);
        document.Add(heading);

        var information = new Heading("Information", 2);

        information.Add(new Paragraph(
            $"Element: {character.Vision}"));

        information.Add(new Paragraph(
            $"Rarity: {character.Rarity}"));

        information.Add(new Paragraph(
            character.Description));

        document.Add(information);

        var statistics = new Heading("Statistics", 2);

        statistics.Add(new Paragraph(
            $"Health: {character.Health}/{character.MaxHealth}"));

        statistics.Add(new Paragraph(
            $"Armor: {character.Armor}"));

        statistics.Add(new Paragraph(
            $"Attack: {character.AttackPower}"));

        document.Add(statistics);

        var abilities = new Heading("Abilities", 2);

        foreach (var ability in character.Abilities)
        {
            abilities.Add(new Heading(ability.Name, 3));
            abilities.Add(new Paragraph(ability.Description));
        }

        document.Add(abilities);
var equipment = new Heading("Equipment", 2);

if (character.Equipment.Count == 0)
{
    equipment.Add(new Paragraph("No equipment"));
}
else
{
    foreach (var item in character.Equipment)
    {
        equipment.Add(new Paragraph(
            $"{item.Name} (Attack bonus: +{item.AttackBonus})"));
    }
}

document.Add(equipment);


        return document.Render();
    }
}