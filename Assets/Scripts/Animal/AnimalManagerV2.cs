
using System.Collections.Generic;
using UnityEngine;

public class AnimalManagerV2 : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private QuestManager questManager;
    [SerializeField] private TerrainGeneratorScript terrainGenerator;
    [SerializeField] private BiomeGenerator biomeGenerator;
    [SerializeField] private RoadGenerator roadGenerator;
    [SerializeField] private MapBorder mapBorder;
    [SerializeField] private Transform outpost;

    [Header("Spawn Settings")]
    [SerializeField] private int maxAttemptsPerAnimal = 500;
    [SerializeField] private float minOutpostDistance = 40f;
    [SerializeField] private float minSpacing = 15f;
    [SerializeField] private float freeRadius = 2f;

    // Associe chaque type d'animal à son AnimalData.
    private readonly Dictionary<HuntedAnimal, AnimalData> animalsByType = new();

    // Associe chaque animal généré à sa position.
    // Permet de libérer sa position lorsqu'il est détruit.
    private readonly Dictionary<GameObject, Vector3> spawnedAnimals = new();

    // Positions actuellement occupées par les animaux.
    private readonly List<Vector3> occupiedPositions = new();


    private void Awake()
    {
        // Vérifie les références indispensables.
        if (terrainGenerator == null || biomeGenerator == null ||
            roadGenerator == null || mapBorder == null || outpost == null)
        {
            Debug.LogError("AnimalManager : une ou plusieurs références sont manquantes.");
            enabled = false;
            return;
        }

        // Récupère les AnimalData depuis les assets.
        // Exemple : HuntedAnimal.Coyote -> AnimalData du Coyote.
        foreach (AnimalData data in animalsDataList)
        {
            if (data == null)
                continue;

            if (animalsByType.ContainsKey(data.animalType))
            {
                Debug.LogWarning($"AnimalType dupliqué : {data.animalType}");
                continue;
            }

            animalsByType.Add(data.animalType, data);
        }
    }

    [SerializeField] private List<AnimalData> animalsDataList;


    private void OnEnable()
    {
        if (questManager != null)
            questManager.QuestStarted += HandleQuestStarted;
    }

    private void OnDisable()
    {
        if (questManager != null)
            questManager.QuestStarted -= HandleQuestStarted;
    }


    // Appelé au lancement d'une quête.
    private void HandleQuestStarted(RuntimeQuestData quest)
    {
        CleanDestroyedAnimals();

        foreach (var objective in quest.Objectives)
        {
            // Récupère les données de l'animal demandé.
            if (!animalsByType.TryGetValue(objective.Animal, out AnimalData data))
            {
                Debug.LogWarning($"AnimalData introuvable : {objective.Animal}");
                continue;
            }

            // Vérifie que le biome de la quête est autorisé par l'AnimalData.
            // Exemple : un Coyote ne peut pas apparaître dans Meadow
            // si Meadow n'est pas présent dans data.spawnBiomes.
            if (data.spawnBiomes == null ||
                !data.spawnBiomes.Contains(objective.Biome))
            {
                Debug.LogWarning(
                    $"{data.animalName} ne peut pas apparaître dans {objective.Biome}."
                );
                continue;
            }

            // Génère Required + 2 animaux, comme dans ton ancien système.
            for (int i = 0; i < objective.Required + 2; i++)
            {
                if (!SpawnAnimal(data, objective.Biome))
                {
                    Debug.LogWarning(
                        $"Impossible de trouver une position valide pour {data.animalName} dans {objective.Biome}."
                    );

                    break;
                }
            }
        }
    }


    // Cherche une position valide et fait apparaître un animal.
    private bool SpawnAnimal(AnimalData data, BiomeType requiredBiome)
    {
        if (data.animalPrefab == null)
        {
            Debug.LogWarning($"Prefab manquant pour {data.animalName}");
            return false;
        }

        // Essaie plusieurs positions aléatoires sur le terrain.
        for (int attempt = 0; attempt < maxAttemptsPerAnimal; attempt++)
        {
            Vector3 candidate = RandomPointOnTerrain();

            // Vérifie que la position appartient au biome demandé.
            // Une position dans un autre biome est immédiatement rejetée.
            BiomeConfig biomeAtPosition = biomeGenerator.GetBiomeAtWorldPosition(candidate);

            if (biomeAtPosition == null || biomeAtPosition.biomeType != requiredBiome)
                continue; 

            // Vérifie que la position est sur le terrain et récupère sa hauteur.
            if (!Physics.Raycast(
                candidate + Vector3.up * 200f,
                Vector3.down,
                out RaycastHit hit,
                400f))
                continue;

            // Le raycast doit toucher le terrain généré.
            if (hit.collider != terrainGenerator.terrainCollider)
                continue;

            Vector3 spawnPosition = hit.point;

            // Vérifie à nouveau le biome à la position exacte du sol.
            BiomeConfig biomeAtGround = biomeGenerator.GetBiomeAtWorldPosition(spawnPosition);

            if (biomeAtGround == null || biomeAtGround.biomeType != requiredBiome)
                continue;

            // Vérifie que la position n'est pas sur une route.
            if (roadGenerator.IsOnRoad(spawnPosition))
                continue;

            // Vérifie que la position est à l'intérieur des limites de la carte.
            if (!mapBorder.IsInside(spawnPosition))
                continue;

            // Vérifie qu'aucun obstacle ou objet ne gêne le spawn.
            // Le collider du terrain est ignoré.
            Collider[] colliders = Physics.OverlapSphere(
                spawnPosition + Vector3.up * freeRadius,
                freeRadius,
                Physics.AllLayers,
                QueryTriggerInteraction.Ignore
            );

            bool hasObstacle = false;

            foreach (Collider col in colliders)
            {
                if (col != terrainGenerator.terrainCollider)
                {
                    hasObstacle = true;
                    break;
                }
            }

            if (hasObstacle)
                continue;

            // Évite de faire apparaître un animal trop près de l'Outpost.
            if (Vector3.Distance(spawnPosition, outpost.position) < minOutpostDistance)
                continue;

            // Vérifie l'espacement avec les animaux déjà générés.
            bool tooClose = false;

            foreach (Vector3 occupiedPosition in occupiedPositions)
            {
                if (Vector3.Distance(spawnPosition, occupiedPosition) < minSpacing)
                {
                    tooClose = true;
                    break;
                }
            }

            if (tooClose)
                continue;

            // Toutes les vérifications sont validées : on génère l'animal.
            GameObject animal = Instantiate(
                data.animalPrefab,
                spawnPosition,
                Quaternion.Euler(0f, Random.Range(0f, 360f), 0f)
            );

            // Réserve immédiatement cette position.
            occupiedPositions.Add(spawnPosition);
            spawnedAnimals.Add(animal, spawnPosition);

            return true;
        }

        // Aucune position valide trouvée après toutes les tentatives.
        return false;
    }


    // Tire une position X/Z aléatoire sur toute la surface du terrain.
    private Vector3 RandomPointOnTerrain()
    {
        Terrain terrain = terrainGenerator.terrain;
        Vector3 terrainPosition = terrain.transform.position;
        Vector3 terrainSize = terrain.terrainData.size;

        float randomX = Random.Range(
            terrainPosition.x,
            terrainPosition.x + terrainSize.x
        );

        float randomZ = Random.Range(
            terrainPosition.z,
            terrainPosition.z + terrainSize.z
        );

        // La hauteur sera déterminée par le Raycast.
        return new Vector3(randomX, terrainPosition.y + terrainSize.y + 10f, randomZ);
    }


    // Retire les animaux détruits et libère leurs anciennes positions.
    private void CleanDestroyedAnimals()
    {
        List<GameObject> destroyedAnimals = new();

        foreach (var pair in spawnedAnimals)
        {
            if (pair.Key == null)
                destroyedAnimals.Add(pair.Key);
        }

        foreach (GameObject animal in destroyedAnimals)
        {
            occupiedPositions.Remove(spawnedAnimals[animal]);
            spawnedAnimals.Remove(animal);
        }
    }


    // Détruit tous les animaux et libère toutes les positions.
    public void DestroyAnimals()
    {
        foreach (var animal in spawnedAnimals.Keys)
        {
            if (animal != null)
                Destroy(animal);
        }

        spawnedAnimals.Clear();
        occupiedPositions.Clear();
    }
}
