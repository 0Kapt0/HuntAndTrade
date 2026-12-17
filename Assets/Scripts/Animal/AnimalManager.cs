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

    private List<GameObject> spawnedAnimals = new List<GameObject>();

    private readonly Dictionary<HuntedAnimal, AnimalData> animalsByType = new Dictionary<HuntedAnimal, AnimalData>();
    private readonly Dictionary<BiomeType, List<Transform>> spawnPointsByBiome = new Dictionary<BiomeType, List<Transform>>();

    // Index the animal data by type and merge the spawn points of each biome
    private void Awake()
    {
        foreach (var data in animalsDataList)
            animalsByType[data.animalType] = data;

        foreach (var biome in biomeList)
        {
            if (!spawnPointsByBiome.TryGetValue(biome.type, out var points))
            {
                points = new List<Transform>();
                spawnPointsByBiome[biome.type] = points;
            }
            points.AddRange(biome.spawnPoints);
        }
    }

    private void OnEnable()
    {
        questManager.QuestStarted += HandleQuestStarted;
    }

    private void OnDisable()
    {
        questManager.QuestStarted -= HandleQuestStarted;
    }

    /// <summary>Spawns the animals of every objective in the biome imposed by that objective.</summary>
    private void HandleQuestStarted(RuntimeQuestData quest)
    {
        foreach (var objective in quest.Objectives)
        {
            // Each objective has its own biome, so look the spawn points up per objective
            if (!spawnPointsByBiome.TryGetValue(objective.Biome, out var points) || points.Count == 0)
            {
                Debug.LogWarning($"No spawn point found for biome {objective.Biome}");
                continue;
            }

            for (int i = 0; i < objective.Required + 2; i++)
                SpawnAnimal(objective.Animal, points);
        }
    }

    /// <summary>Spawns one animal on a random spawn point of the given list.</summary>
    private void SpawnAnimal(HuntedAnimal animal, List<Transform> points)
    {
        if (!animalsByType.TryGetValue(animal, out var data))
        {
            Debug.LogWarning($"No AnimalData found for {animal}");
            return;
        }

        Transform point = points[Random.Range(0, points.Count)];
        GameObject animalOBJ = Instantiate(data.animalPrefab, point.position, point.rotation);
        spawnedAnimals.Add(animalOBJ);
    }

    public void DestroyAnimals()
    {
        foreach (var animal in spawnedAnimals)
            Destroy(animal);
        spawnedAnimals.Clear();
    }
}