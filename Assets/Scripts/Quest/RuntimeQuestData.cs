using System;
using System.Collections.Generic;

public enum QuestState
{
    InProgress,    // Still hunting
    ReadyToTurnIn, // All animals hunted, waiting for the hand-in
    Completed,     // Handed in to the NPC
    Failed,        // Time limit reached
}

/// <summary>
/// Progress of one objective. Only RuntimeQuestData can modify it (internal).
/// </summary>
public sealed class RuntimeObjective
{
    public HuntedAnimal Animal { get; }
    public BiomeType Biome { get; }
    public int Required { get; }
    public int Current { get; private set; }
    public bool IsDone => Current >= Required;

    public RuntimeObjective(BountyObjective source)
    {
        Animal = source.Animal;
        Biome = source.Biome;
        Required = source.Count;
    }

    internal bool TryProgress(HuntedAnimal animal)
    {
        if (IsDone || animal != Animal) return false;
        Current++;
        return true;
    }
}

/// <summary>
/// Runtime state of a quest, created from a QuestSO (which is never modified).
/// </summary>
public sealed class RuntimeQuestData
{
    private readonly QuestSO definition;
    private readonly List<RuntimeObjective> objectives;
    private float timeRemaining;
    private QuestState state = QuestState.InProgress;

    public QuestSO Definition => definition;
    public IReadOnlyList<RuntimeObjective> Objectives => objectives;
    public QuestState State => state;
    public bool IsFinished => state == QuestState.Completed || state == QuestState.Failed;
    public bool IsReadyToTurnIn => state == QuestState.ReadyToTurnIn;
    public bool HasTimeLimit => definition.HasTimeLimit;
    public float TimeRemaining => timeRemaining;

    public event Action<RuntimeQuestData, RuntimeObjective> ObjectiveProgressed;
    public event Action<RuntimeQuestData> ReadyToTurnIn;
    public event Action<RuntimeQuestData> Completed;
    public event Action<RuntimeQuestData> Failed;

    public RuntimeQuestData(QuestSO definition)
    {
        this.definition = definition != null
            ? definition
            : throw new ArgumentNullException(nameof(definition));

        timeRemaining = definition.TimeLimit;

        objectives = new List<RuntimeObjective>(definition.Objectives.Count);
        foreach (var objective in definition.Objectives)
            objectives.Add(new RuntimeObjective(objective));
    }

    /// <summary>Overall hunting progress between 0 and 1.</summary>
    public float Progress
    {
        get
        {
            int required = 0, current = 0;
            foreach (var o in objectives)
            {
                required += o.Required;
                current += Math.Min(o.Current, o.Required);
            }
            return required == 0 ? 1f : (float)current / required;
        }
    }

    /// <summary>Call every frame. Fails the quest when the time limit is reached.</summary>
    public void Tick(float deltaTime)
    {
        if (IsFinished || !HasTimeLimit) return;

        timeRemaining -= deltaTime;
        if (timeRemaining > 0f) return;

        timeRemaining = 0f;
        state = QuestState.Failed;
        Failed?.Invoke(this);
    }

    /// <summary>Returns true if the animal made the quest progress.</summary>
    public bool RegisterHunt(HuntedAnimal animal)
    {
        if (state != QuestState.InProgress) return false;

        foreach (var objective in objectives)
        {
            if (!objective.TryProgress(animal)) continue;

            ObjectiveProgressed?.Invoke(this, objective);
            CheckCompletion();
            return true;
        }
        return false;
    }

    /// <summary>Moves the quest to ReadyToTurnIn once every objective is done.</summary>
    private void CheckCompletion()
    {
        foreach (var o in objectives)
            if (!o.IsDone) return;

        state = QuestState.ReadyToTurnIn;
        ReadyToTurnIn?.Invoke(this);
    }

    /// <summary>Hands the quest in to the NPC. Returns false if objectives are not all done.</summary>
    public bool TurnIn()
    {
        if (state != QuestState.ReadyToTurnIn) return false;

        state = QuestState.Completed;
        Completed?.Invoke(this);
        return true;
    }
}