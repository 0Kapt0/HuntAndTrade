using System.Collections.Generic;
using UnityEngine;

public enum HuntedAnimal
{
    Rabbit,
    Turkey,
    Coyote,
    Raccoon,
    Badger,
    Buck,
    Fox,
    WildBoar,
    Elk
}

public enum BiomeType
{
    Meadow,
    ScrubTrail,
    PineEdge
}

[System.Serializable]
public struct BountyObjective
{
    [SerializeField] private HuntedAnimal animal;
    [SerializeField, Min(1)] private int count;

    public HuntedAnimal Animal => animal;
    public int Count => count;
}

[CreateAssetMenu(fileName = "QuestSO", menuName = "Scriptable Objects/Quests")]
public class QuestSO : ScriptableObject
{
    [SerializeField] private string questId;
    [SerializeField] private string title;
    [SerializeField, TextArea] private string description;

    [SerializeField] private List<BountyObjective> objectives = new List<BountyObjective>();

    [Tooltip("In seconds. 0 = no time limits.")]
    [SerializeField, Min(0f)] private float timeLimit;

    public string QuestId => questId;
    public string Title => title;
    public string Description => description;
    public IReadOnlyList<BountyObjective> Objectives => objectives;
    public float TimeLimit => timeLimit;
    public bool HasTimeLimit => timeLimit > 0f;
}