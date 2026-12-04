using OopAssignment.GameSystem.Models;

namespace OopAssignment.GameSystem;

/// <summary>Coordinates the original demonstration scenario.</summary>
public sealed class Game(Logger logger)
{
    private readonly Logger _logger = logger;

    private GameConfig _config = new();
    private readonly List<Turn> _history = new();
    private readonly Queue<Character> _turnQueue = new();

    public IReadOnlyList<Turn> History => _history.AsReadOnly();
    public int Round { get; private set; }

    public bool IsFinished { get; private set; }

    public Character? Winner { get; private set; }

    public IReadOnlyList<Character> Participants =>
        _config.Characters.AsReadOnly();

    public Character? CurrentCharacter =>
        _turnQueue.Count > 0 ? _turnQueue.Peek() : null;

    public void StartGame(GameConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        _config = config;
        _history.Clear();
        _turnQueue.Clear();
        Round = 0;
        IsFinished = false;
        Winner = null;

        BeginRound();
    }

    private bool CheckGameFinished()
    {
        var active = _config.Characters
            .Where(c => c.IsAlive)
            .ToList();

        if (active.Count == 0 ||
            (_config.Characters.Count > 1 && active.Count == 1))
        {
            IsFinished = true;
            Winner = active.SingleOrDefault();
            _turnQueue.Clear();

            _logger.Write(Winner is null
                ? "Game finished."
                : $"Winner: {Winner.Name}");

            return true;
        }

        return false;
    }

    private void BeginRound()
    {
        _turnQueue.Clear();

        foreach (var character in _config.GetTurnOrder())
            _turnQueue.Enqueue(character);

        if (CheckGameFinished())
            return;

        Round++;
        _logger.Write($"Round {Round} started.");
    }

    public void EndTurn(string action = "Pass")
    {
        if (CurrentCharacter is null)
            return;

        var character = _turnQueue.Dequeue();

        var turn = new Turn(_history.Count + 1, character);
        turn.Complete(action);

        _history.Add(turn);
        _logger.Write(turn.ToString());

        if (CheckGameFinished())
            return;

        while (_turnQueue.Count > 0 &&
               !_turnQueue.Peek().IsAlive)
        {
            _turnQueue.Dequeue();
        }

        if (_turnQueue.Count == 0)
            BeginRound();
    }

    public bool PerformAction(string action, Character? target = null)
    {
        var actor = CurrentCharacter;

        if (actor is null || !actor.IsAlive)
            return false;

        switch (action.Trim().ToLowerInvariant())
        {
            case "attack":
            case "ability":
                if (target is null || !target.IsAlive ||
                    target.Id == actor.Id ||
                    !_config.Characters.Contains(target))
                    return false;

                if (action.Trim().ToLowerInvariant() == "attack")
                    actor.Attack(target);
                else
                    actor.UseAbility(target);

                EndTurn($"{action}: {target.Name}");
                return true;

            case "defend":
                actor.Defend();
                EndTurn("Defend");
                return true;

            case "heal":
                actor.Heal(15);
                EndTurn("Heal");
                return true;

            case "pass":
                EndTurn("Pass");
                return true;

            default:
                return false;
        }
    }

    public GameStateModel ExportState()
    {
        return new GameStateModel
        {
            Characters = _config.Characters
                .Select(c => c.ToModel())
                .ToList(),

            Round = Round,

            TurnQueue = _turnQueue
                .Select(c => c.Id)
                .ToList(),

            History = _history.Select(t => new TurnModel
            {
                Number = t.Number,
                CharacterId = t.CharacterId,
                CharacterName = t.CharacterName,
                Action = t.Action,
                IsCompleted = t.IsCompleted
            }).ToList(),

            IsFinished = IsFinished,

            WinnerId = Winner?.Id
        };
    }

    public void RestoreState(GameStateModel state)
    {
        ArgumentNullException.ThrowIfNull(state);

        _config = new GameConfig();
        _history.Clear();
        _turnQueue.Clear();

        foreach (var model in state.Characters)
        {
            var character = CharacterMapper.FromModel(
                model, _logger);

            _config.AddCharacter(character);
        }

        var characters = _config.Characters
            .ToDictionary(c => c.Id);

        Round = state.Round;
        IsFinished = state.IsFinished;
        Winner = null;

        if (state.WinnerId is not null &&
            characters.TryGetValue(state.WinnerId, out var winner))
        {
            Winner = winner;
        }

        foreach (var model in state.History)
        {
            if (!characters.TryGetValue(
                model.CharacterId, out var character))
                continue;

            var turn = new Turn(model.Number, character);

            if (model.IsCompleted)
                turn.Complete(model.Action);

            _history.Add(turn);
        }

        if (!IsFinished)
        {
            foreach (var id in state.TurnQueue)
            {
                if (characters.TryGetValue(id, out var character)
                    && character.IsAlive)
                {
                    _turnQueue.Enqueue(character);
                }
            }
        }

        _logger.Write("Game session restored.");
    }

    public void Run()
    {
        var warrior = new Warrior("Artem", _logger);
        var mage = new Mage("Luna", _logger);
        warrior.Equip(new Item("Iron Sword", 0, 0, 4));
        mage.Equip(new Item("Magic Robe", 10, 3, 0));
        warrior.Attack(mage);
        mage.Defend();
        warrior.UseAbility(mage);
        mage.Heal(15);
        mage.UseAbility(warrior);
        warrior.Defend();
        mage.Attack(warrior);
        _logger.Write($"Final: {warrior.Name} {warrior.Health} HP; {mage.Name} {mage.Health} HP.");
    }
}








