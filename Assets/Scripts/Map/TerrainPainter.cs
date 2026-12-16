using UnityEngine;

[DefaultExecutionOrder(400)]
public class TerrainPainter : MonoBehaviour
{
    [System.Serializable]
    public class BiomeZone
    {
        public BiomeConfig biome;
        public int grassLayerIndex;
        public int groundLayerIndex; // index de la texture du sol (Terrain Layer) de ce biome
    }

    [Header("Biome")]
    [SerializeField] private BiomeGenerator biomeGenerator;
    [SerializeField] private BiomeZone[] biomeZones;

    [Header("Grass")]
    [SerializeField] private int grassDensity = 8;

    [Header("Roads")]
    [SerializeField] private RoadGenerator roadGenerator;
    [SerializeField] private int roadLayerIndex; // index de la texture de route (Terrain Layer)

    [Header("Border")]
    [SerializeField] private MapBorder mapBorder;

    [Header("Transition")]
    [SerializeField] private float transitionDistance = 5f; // plus c'est grand, plus le dégradé entre deux biomes est large

    public TerrainGeneratorScript terrainGenerator;
    private int terrainResolution = 0;
    private TerrainData terrainData;

    // Transforme les coordonnées d'une cellule de la grille du Terrain en coordonnées monde (position au centre de la cellule).
    private Vector3 CellToWorldPoint(int x, int z, int resolution)
    {
        Vector3 size = terrainData.size;

        float worldX = terrainGenerator.terrain.transform.position.x + ((x + 0.5f) / resolution) * size.x;

        float worldZ = terrainGenerator.terrain.transform.position.z + ((z + 0.5f) / resolution) * size.z;

        return new Vector3(worldX, 0f, worldZ); // Coordonnées monde
    }

    // (Vérification temporaire) Sert a verif si un objet est deja présent avec un raycast simple ? à remplacer par ton code Jaurès :)
    private bool HasObject(Vector3 point)
    {
        float startY = terrainGenerator.terrain.transform.position.y + terrainData.size.y + 10f;

        Vector3 start = new Vector3(point.x, startY, point.z);

        if (Physics.Raycast(start, Vector3.down, out RaycastHit hit, terrainData.size.y + 20f))
        {
            // Si le premier objet touché n'est pas le Terrain
            // on considère que la cellule est occupée.
            if (hit.collider != terrainGenerator.terrainCollider)
                return true;

            Debug.DrawRay(start, Vector3.down * (terrainData.size.y + 20f), Color.red);
        }

        return false;
    }

    // Renvoie la part de chaque biome autour d'un point (entre 0 et 1), dans l'ordre de biomeZones.
    // On regarde le biome au point et à 8 points autour (carré de 3x3) :
    // 9 réponses "Pine" sur 9 = 100% Pine, 5 "Pine" et 4 "Scrub" = 55% Pine et 45% Scrub.
    private float[] GetBiomeWeights(Vector3 point)
    {
        float[] weights = new float[biomeZones.Length];

        for (int dz = -1; dz <= 1; dz++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                Vector3 samplePoint = point + new Vector3(dx, 0f, dz) * transitionDistance;
                BiomeConfig biome = biomeGenerator.GetBiomeAtWorldPosition(samplePoint);

                for (int i = 0; i < biomeZones.Length; i++)
                {
                    if (biomeZones[i].biome == biome)
                    {
                        weights[i] += 1f / 9f;
                        break;
                    }
                }
            }
        }

        return weights;
    }


    private void PaintGrass()
    {
        if (biomeGenerator == null || biomeZones == null)
            return;

        Physics.SyncTransforms(); // permet de synchro les colliders avec leurs nouvelles pos, super important !

        // Un tableau de peinture pour chaque biome
        int[][,] grassMaps = new int[biomeZones.Length][,];

        for (int i = 0; i < biomeZones.Length; i++)
        {
            grassMaps[i] = new int[terrainResolution, terrainResolution];
        }

        // Parcourir chaque cellule du Terrain
        for (int z = 0; z < terrainResolution; z++)
        {
            for (int x = 0; x < terrainResolution; x++)
            {
                Vector3 point = CellToWorldPoint(x, z, terrainResolution);

                // Vérifier si un objet occupe cette cellule
                if (HasObject(point))
                    continue;

                // Pas d'herbe au-delà de la bordure de la map
                if (mapBorder != null && !mapBorder.IsInside(point))
                    continue;

                // Part de chaque biome autour de la cellule : chaque herbe pousse selon sa part (dégradé aux frontières)
                float[] weights = GetBiomeWeights(point);

                // Pas d'herbe sur la route, un peu d'herbe sur ses bords
                float road = roadGenerator != null ? roadGenerator.GetRoadWeight(point) : 0f;

                for (int i = 0; i < biomeZones.Length; i++)
                {
                    grassMaps[i][z, x] = Mathf.RoundToInt(weights[i] * grassDensity * (1f - road));
                }
            }
        }

        // Appliquer les couches d'herbe
        for (int i = 0; i < biomeZones.Length; i++)
        {
            terrainData.SetDetailLayer(0, 0, biomeZones[i].grassLayerIndex, grassMaps[i]); // on prend le layerIndex par exemple (3) puis on prend la texture 3 dans les herbes dispo dans le terrain 
        }
    }

    // Peint la texture du sol de chaque biome, avec le même dégradé que l'herbe
    private void PaintGround()
    {
        if (biomeGenerator == null || biomeZones == null)
            return;

        int resolution = terrainData.alphamapResolution;
        int layers = terrainData.alphamapLayers;

        // Pour chaque cellule : un pourcentage par texture de sol [ligne, colonne, texture]
        float[,,] groundMap = new float[resolution, resolution, layers];

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                Vector3 point = CellToWorldPoint(x, z, resolution);
                float[] weights = GetBiomeWeights(point);
                float total = 0f;

                for (int i = 0; i < biomeZones.Length; i++)
                {
                    int layer = biomeZones[i].groundLayerIndex;

                    if (layer < layers)
                    {
                        groundMap[z, x, layer] += weights[i];
                        total += weights[i];
                    }
                }

                // Unity veut que les pourcentages d'une cellule fassent 100% au total
                if (total > 0f)
                {
                    for (int l = 0; l < layers; l++)
                        groundMap[z, x, l] /= total;
                }
                else
                {
                    groundMap[z, x, 0] = 1f; // hors biome (bord du terrain) : première texture
                }
            }
        }

        terrainData.SetAlphamaps(0, 0, groundMap);
    }

    // Peint la texture de route par-dessus le sol des biomes
    private void PaintRoads()
    {
        if (roadGenerator == null)
            return;

        int resolution = terrainData.alphamapResolution;
        int layers = terrainData.alphamapLayers;

        if (roadLayerIndex >= layers)
        {
            Debug.LogWarning("TerrainPainter : roadLayerIndex " + roadLayerIndex + " n'existe pas dans les Terrain Layers.");
            return;
        }

        float[,,] groundMap = terrainData.GetAlphamaps(0, 0, resolution, resolution);

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float road = roadGenerator.GetRoadWeight(CellToWorldPoint(x, z, resolution));

                if (road <= 0f)
                    continue;

                // On retire la part de la route aux autres textures pour que le total reste à 100%
                for (int l = 0; l < layers; l++)
                    groundMap[z, x, l] *= 1f - road;

                groundMap[z, x, roadLayerIndex] += road;
            }
        }

        terrainData.SetAlphamaps(0, 0, groundMap);
    }

    private void ClearGrass()
    {
        for (int i = 0; i < terrainData.detailPrototypes.Length; i++)
        {
            int[,] emptyMap = new int[terrainResolution, terrainResolution];

            terrainData.SetDetailLayer(0, 0, i, emptyMap);
        }
    }



    private void Start()
    {
        terrainData = terrainGenerator.terrain.terrainData;
        terrainResolution = terrainGenerator.terrain.terrainData.detailResolution;
        PaintGround();
        PaintRoads();
        PaintGrass();
    }

    private void OnApplicationQuit()
    {
        ClearGrass();
        
    }
}
