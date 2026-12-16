using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(300)]
public class BiomeGenerator : MonoBehaviour
{
    [SerializeField] private TerrainGeneratorScript terrainGeneratorScript;
    [SerializeField] private RoadGenerator roadGenerator;
    [SerializeField] private MapBorder mapBorder;

    [Header("Biome")]
    [SerializeField] private int seed = 1234;
    [SerializeField] private bool randomSeed = false;
    [SerializeField] private BiomeConfig[] biomesList = null;

    public BiomeConfig[] BiomesList => biomesList;
    private BiomeConfig[,] biomeMap; // tableau qui regroupe les coordonnées du noise


    [Header("Noise")]
    public int depth = 1024;
    public int width = 1024;
    public float scaleNoise = 4f;
    public float offsetX = 9.5f;
    public float offsetY = 12.1f;
    public bool randOffset = false;

    [Header("Espacement")]
    [SerializeField] private int maxAttempts = 20; // nombre d'essais pour trouver une place libre

    private Vector3 sizeTerrain;
    private float surface = 0;

    // Objets déjà posés (tous biomes confondus) : la case i de chaque liste décrit le même objet
    private List<Vector3> placedPositions = new List<Vector3>();
    private List<float> placedRadii = new List<float>();

    private void Awake()
    {
        if (randOffset)
        {
            offsetX = Random.Range(0f, 9999f);
            offsetY = Random.Range(0f, 9999f);
        }
    }

    private void Start()
    {
        sizeTerrain = terrainGeneratorScript.terrain.terrainData.size;
        surface = sizeTerrain.x * sizeTerrain.z;

        Generation();
    }

    [ContextMenu("Generate All")]
    public void Generation()
    {
        if (randomSeed) seed = Random.Range(1, 9999);

        Random.InitState(seed);

        Clear();

        placedPositions.Clear();
        placedRadii.Clear();

        biomeMap = new BiomeConfig[width, depth];

        NoiseGeneration();
        BiomeGeneration();
    }


    private void NoiseGeneration()
    {
        float[,] noiseMap = new float[width, depth]; // tableau qui stock les cellules

        // Générer les valeurs de bruit
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                float xCoord = (float)x / width * scaleNoise + offsetX;
                float zCoord = (float)z / depth * scaleNoise + offsetY;

                noiseMap[x, z] = Mathf.PerlinNoise(xCoord, zCoord);
            }
        }

        /* ATTENTION - Partie complexe mdr 
         
        Ici on effectue un tri du perlin noise pour faire en sorte d'avoir nos 3 biomes dans chaque génération du monde.

        le tableau sortedNoise regroupe les valeurs du noise pour ensuite les triés.
         
         */

        // Récupération des valeurs du noise 
        float[] sortedNoise = new float[width * depth];
        int index = 0;

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                sortedNoise[index] = noiseMap[x, z]; // attribue un index a chaque valeur
                index++;
            }
        }

        // Trie les valeurs dans l'ordre croissant entre 0 et 1 (car le noise est entre 0 et 1)
        System.Array.Sort(sortedNoise);

        // Déterminer les seuils pour obtenir 3 zones en découpant notre tableau de tri
        // exemple : pour 12 cellules dans le tableau de tri, on obtient le premier tresh en divisant par 3 ce qui donne la 4ème valeur du tableau 
        // cette valeur sert de limite a notre premier biome et ensuite c'est le deuxieme biome puis le troisieme
        float threshold1 = sortedNoise[sortedNoise.Length / 3];
        float threshold2 = sortedNoise[(sortedNoise.Length * 2) / 3];

        // Attribuer les biomes grâce aux super tresholds
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                float noise = noiseMap[x, z];

                if (noise <= threshold1)
                    biomeMap[x, z] = biomesList[0];
                else if (noise <= threshold2)
                    biomeMap[x, z] = biomesList[1];
                else
                    biomeMap[x, z] = biomesList[2];
            }
        }
    }

    private void BiomeGeneration()
    {
        foreach (var currentBiome in biomesList)
        {
            float biomeSurface = CalculateBiomeSurface(currentBiome);

            for (int i = 0; i < currentBiome.elements.Length; i++)
            {
                int spawnCount = Mathf.RoundToInt(biomeSurface * (currentBiome.elements[i].percentSpawn / 100f)); // ici on calcul le nombre d'éléments à faire pop par rapport à la taille du biome en pourcentage

                currentBiome.elements[i].elementGenerated = new GameObject[spawnCount]; // ici, on sélectionne le tableau correpondant au type d'élément (arbre, rocher etc) puis on crée un nouveau tableau avec le nombre de truc a faire spawn

                //Init
                for (int j = 0; j < spawnCount; j++) // on chope le tableau d'avant et on le rempli avec les prefab
                {
                    currentBiome.elements[i].elementGenerated[j] = Instantiate(currentBiome.elements[i].prefab);
                }
            }

            // Set Position
            for (int j = 0; j < currentBiome.elements.Length; j++) // on parcours le tableau d'élément du biome
            {
                for (int i = 0; i < currentBiome.elements[j].elementGenerated.Length; i++)
                {
                    GameObject element = currentBiome.elements[j].elementGenerated[i];

                    if (element == null) continue;

                    float radius = currentBiome.elements[j].radius;
                    bool placed = false;

                    // On tente plusieurs positions : dès qu'une condition échoue, "continue" passe à l'essai suivant
                    for (int attempt = 0; attempt < maxAttempts; attempt++)
                    {
                        Vector3 terrainPosition = terrainGeneratorScript.terrain.transform.position;

                        float randomX = Random.Range(terrainPosition.x, terrainPosition.x + sizeTerrain.x);
                        float randomZ = Random.Range(terrainPosition.z, terrainPosition.z + sizeTerrain.z);

                        // 1. Le point doit être dans le bon biome (pas de rocher du désert dans la prairie)
                        if (GetBiomeAtWorldPosition(new Vector3(randomX, 0f, randomZ)) != currentBiome)
                            continue;

                        // 2. Le rayon doit toucher quelque chose
                        Vector3 rayStart = new Vector3(randomX, 100f, randomZ);

                        if (!Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 200f))
                            continue;

                        // 3. Ce qu'il touche doit être le terrain (pas un chemin, l'outpost ou un autre objet)
                        if (hit.collider != terrainGeneratorScript.terrainCollider)
                            continue;

                        // 4. Pas d'objet sur une route
                        if (roadGenerator != null && roadGenerator.IsOnRoad(hit.point))
                            continue;

                        // 5. Rien au-delà de la bordure de la map
                        if (mapBorder != null && !mapBorder.IsInside(hit.point))
                            continue;

                        // 6. Aucun objet déjà posé ne doit être trop près
                        if (!IsFree(hit.point, radius))
                            continue;

                        // Toutes les conditions sont bonnes : on pose l'objet et on le retient
                        element.transform.position = hit.point;
                        element.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

                        placedPositions.Add(hit.point);
                        placedRadii.Add(radius);
                        placed = true;
                        break;
                    }

                    // Aucune place trouvée après tous les essais : la zone est trop pleine pour cet objet
                    if (!placed){
                        Destroy(element);
                        currentBiome.elements[j].elementGenerated[i] = null; // on supprime l'élément du tableau pour éviter les références nulles
                    }
                }
            }
        }
    }

    // Vrai si aucun objet déjà posé ne touche le cercle (position, radius)
    public bool IsFree(Vector3 position, float radius)
    {
        for (int i = 0; i < placedPositions.Count; i++)
        {
            float distance = Vector3.Distance(position, placedPositions[i]);

            // Deux objets se touchent si la distance entre eux est plus petite que la somme de leurs rayons
            if (distance < radius + placedRadii[i])
                return false;
        }
        return true;
    }

    private void Clear()
    {
        foreach (var currentBiome in biomesList)
        {
            if (currentBiome.elements != null)
            {
                //Ici on vient juste parcourir les éléments du biome. (arbres, rochers, buissons etc)
                for (int i = 0; i < currentBiome.elements.Length; i++)
                {
                    if (currentBiome.elements[i].elementGenerated != null) // on vérifie qu'il ne soit pas null
                    {
                        for (int j = 0; j < currentBiome.elements[i].elementGenerated.Length; j++) // puis on parcours le nombre d'éléments généré par le tableau d'éléments et on les détruits pour refresh lors d'une nouvelle génération (jsp si c'est très clair ca mais tkt)
                        {
                            Destroy(currentBiome.elements[i].elementGenerated[j]);
                        }
                    }
                }
            }
        }
    }

    private float CalculateBiomeSurface(BiomeConfig biome) 
    {
        // Compteur permettant de connaître le nombre de cellules appartenant au biome recherché.
        int biomeCellCount = 0;

        // Parcourt toutes les cellules de la grille des biomes.
        for (int x = 0; x < width; x++) 
        {
            for (int z = 0; z < depth; z++)
            {
                if (biomeMap[x, z] == biome) // est ce que les coordonnées correspondent a celles de la cellule du biome recherché ?
                {
                    biomeCellCount++;
                }
            }
        }

        float totalCells = width * depth;

        // Calcule la proportion de cellules occupées par le biome.
        // Exemple : 300 cellules sur 1000 = 0.3, soit 30 %.
        float biomeRatio = biomeCellCount / totalCells; 

        float totalSurface = sizeTerrain.x * sizeTerrain.z;

        return totalSurface * biomeRatio; // 30% de notre surface monde est ce biome 
    }

    public BiomeConfig GetBiomeAtWorldPosition(Vector3 worldPosition) // Retourne le biome correspondant à une position dans le monde.
    {
        if (biomeMap == null)
            return null;

        Vector3 terrainPosition = terrainGeneratorScript.terrain.transform.position;

        // on définit les limites du terrain
        float minX = terrainPosition.x;
        float maxX = minX + sizeTerrain.x;

        float minZ = terrainPosition.z;
        float maxZ = minZ + sizeTerrain.z;

        // on vérifie si la position se trouve à l'intérieur de notre terrain. Si non, aucun biome ne peut spawn à cet endroit
        if (worldPosition.x < minX || worldPosition.x > maxX || worldPosition.z < minZ || worldPosition.z > maxZ) return null;

        // on convertit les position monde en coordonnées grille
        // détail de calcul au cas où : 
        int x = Mathf.Clamp(Mathf.FloorToInt(Mathf.InverseLerp(minX, maxX, worldPosition.x) * width), 0, width - 1);
        int z = Mathf.Clamp(Mathf.FloorToInt(Mathf.InverseLerp(minZ, maxZ, worldPosition.z) * depth), 0, depth - 1);

        // Récupère et retourne le biome enregistré à cette cellule de la grille.
        return biomeMap[x, z];
    }
}