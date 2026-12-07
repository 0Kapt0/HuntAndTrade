using System;
using System.Collections.Generic;

public enum QuestState
{
    InProgress,
    Completed,
    Failed,
}
public sealed class RuntimeObjective
{
    public HuntedAnimal Animal { get; }
    public int Required { get; }
    public int Current { get; private set; }
    public bool IsDone => Current >= Required;

    public RuntimeObjective(BountyObjective source)
    {
        Animal = source.Animal;
        Required = source.Count;
    }

    internal bool TryProgress(HuntedAnimal animal)
    {
        if (IsDone || animal != Animal) return false;
        Current++;
        return true;
    }
}

public sealed class RuntimeQuestData
{
    private readonly QuestSO definition;
    private readonly List<RuntimeObjective> objectives;
    private float timeRemaining;
    private QuestState state = QuestState.InProgress;

    public QuestSO Definition => definition;
    public IReadOnlyList<RuntimeObjective> Objectives => objectives;
    public QuestState State => state;
    public bool IsFinished => state != QuestState.InProgress;
    public bool HasTimeLimit => definition.HasTimeLimit;
    public float TimeRemaining => timeRemaining;

    public event Action<RuntimeQuestData, RuntimeObjective> ObjectiveProgressed;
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

    public void Tick(float deltaTime)
    {
        if (IsFinished || !HasTimeLimit) return;

        timeRemaining -= deltaTime;
        if (timeRemaining > 0f) return;

        timeRemaining = 0f;
        state = QuestState.Failed;
        Failed?.Invoke(this);
    }

    public bool RegisterHunt(HuntedAnimal animal)
    {
        if (IsFinished) return false;

        foreach (var objective in objectives)
        {
            if (!objective.TryProgress(animal)) continue;

            ObjectiveProgressed?.Invoke(this, objective);
            CheckCompletion();
            return true;
        }
        return false;
    }

    private void CheckCompletion()
    {
        foreach (var o in objectives)
            if (!o.IsDone) return;

        state = QuestState.Completed;
        Completed?.Invoke(this);
    }
}