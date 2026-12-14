using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Biomes
{
    public BiomeType type;
    public List<Transform> spawnPoints;
}

public class AnimalManager : MonoBehaviour
{
    [SerializeField] private QuestManager questManager;
    [SerializeField] private List<AnimalData> animalsDataList;
    [SerializeField] private List<Biomes> biomeList;
    [SerializeField] private Transform player;
    
    private readonly Dictionary<HuntedAnimal, AnimalData> animalsByType = new Dictionary<HuntedAnimal, AnimalData>();
    private readonly List<Transform> candidatePoints = new List<Transform>();

    private void Awake()
    {
        foreach (var data in animalsDataList)
            animalsByType[data.animalType] = data;
    }

    private void OnEnable()
    {
        questManager.QuestStarted += HandleQuestStarted;
    }

    private void OnDisable()
    {
        questManager.QuestStarted -= HandleQuestStarted;
    }

    private void HandleQuestStarted(RuntimeQuestData quest)
    {
        foreach (var objective in quest.Objectives)
        {
            for (int i = 0; i < objective.Required; i++)
                SpawnAnimal(objective.Animal);
        }
    }

    private void SpawnAnimal(HuntedAnimal animal)
    {
        if (!animalsByType.TryGetValue(animal, out var data))
        {
            Debug.LogWarning($"No AnimalData found for {animal}");
            return;
        }

        if (!TryGetRandomSpawnPoint(data, out var point))
        {
            Debug.LogWarning($"No spawn point available for {animal}");
            return;
        }

        Instantiate(data.animalPrefab, point.position, point.rotation);
    }

    private bool TryGetRandomSpawnPoint(AnimalData data, out Transform point)
    {
        candidatePoints.Clear();

        foreach (var biome in biomeList)
        {
            if (data.spawnBiomes.Contains(biome.type))
                candidatePoints.AddRange(biome.spawnPoints);
        }

        point = candidatePoints.Count > 0
            ? candidatePoints[Random.Range(0, candidatePoints.Count)]
            : null;

        return point != null;
    }
}