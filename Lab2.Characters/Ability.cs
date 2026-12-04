
using System;
using OopAssignment.GameSystem.Models;

namespace OopAssignment.GameSystem;

public sealed class Ability
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public string Type { get; }

    private readonly IAbilityStrategy _effect;

    public Ability(
        string id,
        string name,
        string description,
        Action<Character, Character>? effect = null,
        string type = "special")
    {
        Id = id;
        Name = name;
        Description = description;
        Type = type;

        _effect = effect is null ? CreateEffect(type) : new DelegateAbilityStrategy(effect);
    }

    private static IAbilityStrategy CreateEffect(string type)
    {
        return type switch
        {
            "heal" => new HealAbilityStrategy(),
            "special" => new SpecialAbilityStrategy(),
            _ => throw new ArgumentException("Unknown ability type.")
        };
    }

    public void Execute(Character actor, Character target)
    {
        _effect.Execute(actor, target);
    }

    public AbilityModel ToModel()
    {
        return new AbilityModel
        {
            Id = Id,
            Name = Name,
            Description = Description,
            Type = Type
        };
    }

    public static Ability FromModel(AbilityModel model)
    {
        return new Ability(
            model.Id,
            model.Name,
            model.Description,
            type: model.Type);
    }
}
