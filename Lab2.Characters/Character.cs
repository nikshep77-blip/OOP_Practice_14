using OopAssignment.GameSystem.Models;
namespace OopAssignment.GameSystem;

/// <summary>Base character with health, armor, attack and equipment.</summary>
public abstract class Character
{
    private readonly List<Item> _equipment = new();
    private readonly List<Ability> _abilities = new();

public IReadOnlyList<Ability> Abilities => _abilities;
public IReadOnlyList<Item> Equipment => _equipment;
    private bool _defending;
    private readonly Logger _logger;

    protected void Log(string message) => _logger.Write(message);

    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; }
    public string ArtworkUrl { get; set; } = "";
    public string Vision { get; private set; } = "";
    public int Rarity { get; private set; }
    public string Description { get; private set; } = "";
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int Armor { get; private set; }
    public int AttackPower { get; private set; }
    public double Resistance { get; private set; } = 0;
    public int Speed { get; private set; } = 100;
    public bool IsAlive => Health > 0;

    public void ConfigureCombatStats(double resistance, int speed)
    {
        Resistance = Math.Clamp(resistance, 0, 1);
        Speed = Math.Max(1, speed);
    }

    protected Character(string name, int health, int armor, int attackPower, Logger? logger = null)
    {
        _logger = logger ?? new Logger(Console.WriteLine);
        Name = name;
        Health = health;
        MaxHealth = health;
        Armor = armor;
        AttackPower = attackPower;
    }

    /// <summary>Equips an item and applies its statistic bonuses.</summary>
    public void Equip(Item item)
    {
        _equipment.Add(item);
        MaxHealth += item.HealthBonus;
        Health += item.HealthBonus;
        Armor += item.ArmorBonus;
        AttackPower += item.AttackBonus;
        Log($"{Name} equips {item.Name}.");
    }

    /// <summary>Reduces the next incoming hit by additional defense.</summary>
    public void Defend()
    {
        if (!IsAlive) return;
        _defending = true;
        Log($"{Name} takes a defensive stance.");
    }

    /// <summary>Restores health without exceeding the maximum.</summary>
    public void Heal(int amount)
    {
        if (!IsAlive || amount < 0) return;
        Health = Math.Min(MaxHealth, Health + amount);
        Log($"{Name} heals. Health: {Health}/{MaxHealth}.");
    }

    /// <summary>Deals damage to another living character.</summary>
    public void Attack(Character target)
    {
        if (!IsAlive || !target.IsAlive) return;
        Log($"{Name} attacks {target.Name}.");
        target.TakeDamage(AttackPower);
    }

    /// <summary>Applies damage after armor and temporary defense.</summary>
    public void TakeDamage(int rawDamage)
    {
        if (!IsAlive) return;
        int defenseBonus = _defending ? 5 : 0;
        int damage = DamageCalculator.CalculatePhysical(rawDamage, Armor, defenseBonus, Resistance);
        Health = Math.Max(0, Health - damage);
        _defending = false;
        Log($"{Name} takes {damage} damage. Health: {Health}/{MaxHealth}.");
    }

    /// <summary>Uses the character's unique ability.</summary>
    public abstract void UseAbility(Character target);

    public void TakeMagicDamage(int rawDamage)
    {
        if (!IsAlive) return;

        int damage = DamageCalculator.CalculateMagic(
            rawDamage, Resistance);

        Health = Math.Max(0, Health - damage);
        _defending = false;

        Log($"{Name} takes {damage} magic damage. Health: {Health}/{MaxHealth}.");
    }
    public void AddAbility(Ability ability)
{
    if (_abilities.Exists(a => a.Id == ability.Id))
        return;

    _abilities.Add(ability);
    Log($"{Name} learns {ability.Name}.");
}
// Memento: РїРµСЂСЃРѕРЅР°Р¶ СЃС‚РІРѕСЂСЋС” С‚Р° РІС–РґРЅРѕРІР»СЋС” С–РЅРєР°РїСЃСѓР»СЊРѕРІР°РЅРёР№ Р·РЅС–РјРѕРє СЃС‚Р°РЅСѓ.
public Memento CreateMemento() => new Memento(ToModel());
public void RestoreMemento(Memento snapshot) => RestoreState(snapshot.ToModel());

public sealed class Memento
{
    private readonly string _snapshot;
    internal Memento(CharacterModel model) =>
        _snapshot = System.Text.Json.JsonSerializer.Serialize(model);
    public CharacterModel ToModel() =>
        System.Text.Json.JsonSerializer.Deserialize<CharacterModel>(_snapshot)!;
}

public CharacterModel ToModel()
{
    return new CharacterModel
    {
        Id = Id,
        Name = Name,
        Vision = Vision,
        Rarity = Rarity,
        Description = Description,
        ArtworkUrl = ArtworkUrl,
        Type = GetType().Name,
        Health = Health,
        MaxHealth = MaxHealth,
        Armor = Armor,
        AttackPower = AttackPower,
        Resistance = Resistance,
        Speed = Speed,
        IsDefending = _defending,
        Equipment = _equipment.ToList(),
       Abilities = _abilities.Select(a => a.ToModel()).ToList()
    };
}

public void RestoreState(CharacterModel model)
{
    Vision = model.Vision;
    Rarity = model.Rarity;
    Description = model.Description;
    ArtworkUrl = model.ArtworkUrl;
    Health = model.Health;
    MaxHealth = model.MaxHealth;
    Armor = model.Armor;
    AttackPower = model.AttackPower;
    Resistance = Math.Clamp(model.Resistance, 0, 1);
    Speed = Math.Max(1, model.Speed);
    _defending = model.IsDefending;

    _equipment.Clear();
    _equipment.AddRange(model.Equipment);

    ;
_abilities.Clear();

foreach (var ability in model.Abilities)
{
    _abilities.Add(Ability.FromModel(ability));
}
    }
}







