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
public struct Dialogue
{
    [TextArea] public string dialogue;
    public bool playerDialogue;
}

[System.Serializable]
public struct BountyObjective
{
    [SerializeField] private HuntedAnimal animal;
    [SerializeField, Min(1)] private int count;

    [Tooltip("Biome where the animals of this objective will spawn.")]
    [SerializeField] private BiomeType biome;
    public BiomeType Biome => biome;

    public HuntedAnimal Animal => animal;
    public int Count => count;
}

/// <summary>
/// Quest Data
/// </summary>
[CreateAssetMenu(fileName = "QuestSO", menuName = "Scriptable Objects/Quests")]
public class QuestSO : ScriptableObject
{
    [SerializeField] private string questId;
    [SerializeField] private string title;
    [SerializeField, TextArea] private string description;

    [Tooltip("Scene played with the butcher before this quest starts (including the hand-in of the previous quest).")]
    [SerializeField] private List<Dialogue> offerDialogues = new List<Dialogue>();

    [SerializeField] private List<BountyObjective> objectives = new List<BountyObjective>();

    [Tooltip("En secondes. 0 = pas de limite de temps.")]
    [SerializeField, Min(0f)] private float timeLimit;

    public string QuestId => questId;
    public string Title => title;
    public string Description => description;
    public IReadOnlyList<Dialogue> OfferDialogues => offerDialogues;
    public IReadOnlyList<BountyObjective> Objectives => objectives;
    public float TimeLimit => timeLimit;
    public bool HasTimeLimit => timeLimit > 0f;
}