using OopAssignment.GameSystem.Models;

namespace OopAssignment.GameSystem;

public static class CharacterMapper
{
    public static Character FromModel(
        CharacterModel model, Logger? logger = null)
    {
        Character character = model.Type switch
        {
            "Warrior" => new Warrior(model.Name, logger)
            {
                Id = model.Id
            },

            "Mage" => new Mage(model.Name, logger)
            {
                Id = model.Id
            },

            _ => throw new NotSupportedException(
                "Unknown character type.")
        };

        character.RestoreMemento(new Character.Memento(model));

        return character;
    }
}