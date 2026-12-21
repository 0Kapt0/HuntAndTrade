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
    [Header("References")]
    [SerializeField] private QuestManager questManager;

    [Header("Animal Data")]
    [SerializeField] private List<AnimalData> animalsDataList;

    [Header("Biome Spawn Points")]
    [SerializeField] private List<Biomes> biomeList;

    private readonly Dictionary<HuntedAnimal, AnimalData> animalsByType = new();

    private readonly Dictionary<BiomeType, List<Transform>> spawnPointsByBiome = new();

    // Associe chaque animal à son Spawn Point.
    private readonly Dictionary<GameObject, Transform> animalSpawnPoints = new();

    // Contient tous les Spawn Points actuellement occupés.
    private readonly HashSet<Transform> occupiedSpawnPoints = new();

    private void Awake()
    {
        foreach (var data in animalsDataList)
        {
            if (data != null)
                animalsByType[data.animalType] = data;
        }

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

    private void HandleQuestStarted(RuntimeQuestData quest)
    {
        // Libère les points dont les animaux ont été détruits.
        CleanDestroyedAnimals();

        foreach (var objective in quest.Objectives)
        {
            if (!animalsByType.TryGetValue(objective.Animal, out var data))
            {
                Debug.LogWarning($"No AnimalData found for {objective.Animal}");
                continue;
            }

            // Vérifie que l'animal peut apparaître dans ce biome.
            if (data.spawnBiomes == null || !data.spawnBiomes.Contains(objective.Biome))
            {
                Debug.LogWarning(
                    $"{data.animalName} cannot spawn in biome {objective.Biome}"
                );
                continue;
            }

            if (!spawnPointsByBiome.TryGetValue(objective.Biome, out var points))
            {
                Debug.LogWarning($"No spawn points found for biome {objective.Biome}");
                continue;
            }

            for (int i = 0; i < objective.Required + 3; i++) // ici on vient rajouter des mobs en plus 
            {
                if (!SpawnAnimal(data, points))
                {
                    Debug.LogWarning(
                        $"Not enough available spawn points for {data.animalName} in {objective.Biome}"
                    );
                    break;
                }
            }
        }
    }

    private bool SpawnAnimal(AnimalData data, List<Transform> points)
    {
        // Récupère uniquement les points encore disponibles.
        List<Transform> availablePoints = new();

        foreach (Transform point in points)
        {
            if (point != null && !occupiedSpawnPoints.Contains(point))
                availablePoints.Add(point);
        }

        if (availablePoints.Count == 0)
            return false;

        if (data.animalPrefab == null)
        {
            Debug.LogWarning($"No prefab assigned to {data.animalName}");
            return false;
        }

        // Sélectionne un point disponible au hasard.
        Transform pointSelected = availablePoints[Random.Range(0, availablePoints.Count)];

        GameObject animalOBJ = Instantiate(
            data.animalPrefab,
            pointSelected.position,
            pointSelected.rotation
        );

        if (animalOBJ == null)
            return false;

        // Enregistre l'occupation du point.
        occupiedSpawnPoints.Add(pointSelected);
        animalSpawnPoints.Add(animalOBJ, pointSelected);

        return true;
    }

    private void CleanDestroyedAnimals()
    {
        List<GameObject> destroyedAnimals = new();

        foreach (var pair in animalSpawnPoints)
        {
            if (pair.Key == null)
                destroyedAnimals.Add(pair.Key);
        }

        foreach (GameObject animal in destroyedAnimals)
        {
            if (animalSpawnPoints.TryGetValue(animal, out Transform point))
                occupiedSpawnPoints.Remove(point);

            animalSpawnPoints.Remove(animal);
        }
    }

    public void DestroyAnimals()
    {
        foreach (var animal in animalSpawnPoints.Keys)
        {
            if (animal != null)
                Destroy(animal);
        }

        animalSpawnPoints.Clear();
        occupiedSpawnPoints.Clear();
    }
}
