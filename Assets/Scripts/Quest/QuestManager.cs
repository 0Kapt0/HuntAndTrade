using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [SerializeField] private List<QuestSO> allQuests = new List<QuestSO>();

    private readonly HashSet<string> completedQuestIds = new HashSet<string>();
    private RuntimeQuestData currentQuest;

    public IReadOnlyList<QuestSO> AllQuests => allQuests;
    public RuntimeQuestData CurrentQuest => currentQuest;
    public bool HasActiveQuest => currentQuest != null;

    public event Action<RuntimeQuestData> QuestStarted;
    public event Action<RuntimeQuestData> QuestCompleted;
    public event Action<RuntimeQuestData> QuestFailed;
    public event Action<RuntimeQuestData> QuestAbandoned;

    private void Update()
    {
        currentQuest?.Tick(Time.deltaTime);
    }

    public bool IsCompleted(QuestSO quest)
    {
        return quest != null && completedQuestIds.Contains(quest.QuestId);
    }

    public bool TryStartQuest(QuestSO quest)
    {
        if (quest == null || HasActiveQuest) return false;
        if (!allQuests.Contains(quest))
        {
            Debug.LogWarning($"Quest '{quest.name}' not in QuestManager.");
            return false;
        }

        currentQuest = new RuntimeQuestData(quest);
        currentQuest.Completed += HandleCompleted;
        currentQuest.Failed += HandleFailed;

        QuestStarted?.Invoke(currentQuest);
        return true;
    }

    public void AbandonCurrentQuest()
    {
        if (!HasActiveQuest) return;

        var quest = currentQuest;
        ClearCurrent();
        QuestAbandoned?.Invoke(quest);
    }

    public void ReportHunt(HuntedAnimal animal)
    {
        currentQuest?.RegisterHunt(animal);
    }

    private void HandleCompleted(RuntimeQuestData quest)
    {
        completedQuestIds.Add(quest.Definition.QuestId);
        ClearCurrent();
        QuestCompleted?.Invoke(quest);
    }

    private void HandleFailed(RuntimeQuestData quest)
    {
        ClearCurrent();
        QuestFailed?.Invoke(quest);
    }

    private void ClearCurrent()
    {
        if (currentQuest == null) return;

        currentQuest.Completed -= HandleCompleted;
        currentQuest.Failed -= HandleFailed;
        currentQuest = null;
    }
}