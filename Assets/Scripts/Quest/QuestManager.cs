using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [SerializeField] AnimalManager animalManager;

    // Catalogue of every quest in the game
    [SerializeField] private List<QuestSO> allQuests = new List<QuestSO>();

    private readonly HashSet<string> completedQuestIds = new HashSet<string>();
    private RuntimeQuestData currentQuest;

    public IReadOnlyList<QuestSO> AllQuests => allQuests;
    public RuntimeQuestData CurrentQuest => currentQuest;
    public bool HasActiveQuest => currentQuest != null;

    public event Action<RuntimeQuestData> QuestStarted;
    public event Action<RuntimeQuestData> QuestReadyToTurnIn;
    public event Action<RuntimeQuestData> QuestCompleted;
    public event Action<RuntimeQuestData> QuestFailed;
    public event Action<RuntimeQuestData> QuestAbandoned;

    // Only one quest runs at a time
    private void Update()
    {
        currentQuest?.Tick(Time.deltaTime);
    }

    /// <summary>True if the quest has already been completed (matched by QuestId).</summary>
    public bool IsCompleted(QuestSO quest)
    {
        return quest != null && completedQuestIds.Contains(quest.QuestId);
    }

    /// <summary>Returns the first quest of the catalogue that is not completed yet, or null.</summary>
    public QuestSO GetNextQuest()
    {
        foreach (QuestSO quest in allQuests)
        {
            if (!IsCompleted(quest))
                return quest;
        }
        return null;
    }

    /// <summary>Starts a quest from the catalogue. Refused if a quest is already running.</summary>
    public bool TryStartQuest(QuestSO quest)
    {
        if (quest == null || HasActiveQuest) return false;
        if (!allQuests.Contains(quest))
        {
            Debug.LogWarning($"Quest '{quest.name}' is not in the QuestManager catalogue.");
            return false;
        }

        currentQuest = new RuntimeQuestData(quest);
        currentQuest.ReadyToTurnIn += HandleReadyToTurnIn;
        currentQuest.Completed += HandleCompleted;
        currentQuest.Failed += HandleFailed;

        QuestStarted?.Invoke(currentQuest);
        return true;
    }

    /// <summary>Drops the current quest, which frees the slot for another one.</summary>
    public void AbandonCurrentQuest()
    {
        if (!HasActiveQuest) return;

        var quest = currentQuest;
        completedQuestIds.Add(quest.Definition.QuestId);
        animalManager.DestroyAnimals();
        ClearCurrent();
        QuestAbandoned?.Invoke(quest);
    }

    /// <summary>Call this whenever the player hunts an animal.</summary>
    public void ReportHunt(HuntedAnimal animal)
    {
        currentQuest?.RegisterHunt(animal);
    }

    /// <summary>Hands the current quest in to the NPC. Returns true if it was validated.</summary>
    public bool TurnInCurrentQuest()
    {
        return currentQuest != null && currentQuest.TurnIn();
    }

    private void HandleReadyToTurnIn(RuntimeQuestData quest)
    {
        QuestReadyToTurnIn?.Invoke(quest);
    }

    private void HandleCompleted(RuntimeQuestData quest)
    {
        animalManager.DestroyAnimals();
        completedQuestIds.Add(quest.Definition.QuestId);
        ClearCurrent();
        QuestCompleted?.Invoke(quest);
    }

    private void HandleFailed(RuntimeQuestData quest)
    {
        completedQuestIds.Add(quest.Definition.QuestId);
        animalManager.DestroyAnimals();
        ClearCurrent();
        QuestFailed?.Invoke(quest);
    }

    /// <summary>Unsubscribes from the current quest and frees the slot.</summary>
    private void ClearCurrent()
    {
        if (currentQuest == null) return;

        currentQuest.ReadyToTurnIn -= HandleReadyToTurnIn;
        currentQuest.Completed -= HandleCompleted;
        currentQuest.Failed -= HandleFailed;
        currentQuest = null;
    }
}