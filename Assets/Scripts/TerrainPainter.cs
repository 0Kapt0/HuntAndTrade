
using UnityEngine;

[DefaultExecutionOrder(400)]
public class TerrainPainter : MonoBehaviour
{
    [System.Serializable]
    public class BiomeZone
    {
        public BiomeGenerator biomeGenerator;
        public int grassLayerIndex;

        public int groundLayerIndex;
        public float transitionDistance = 10f;
    }

    private Terrain terrain;

    [SerializeField] private BiomeZone[] biomeZones;
    [SerializeField] private int freeGrassLayerIndex = 0;
    [SerializeField] private int freeGroundLayerIndex = 0;
    [SerializeField] private int grassDensity = 8;

    private void Awake()
    {
        terrain = GetComponent<Terrain>();
    }

    float GetPointWeight(Vector3 point, BiomeZone zone)
    {
        // R�cup�ration des dimensions du biome
        Bounds bounds = zone.biomeGenerator.BiomeBounds;

        // Distance par rapport au centre du biome
        float distanceX = Mathf.Abs(point.x - bounds.center.x);
        float distanceZ = Mathf.Abs(point.z - bounds.center.z);

        // Distance � l'ext�rieur des limites du biome
        float outsideX = Mathf.Max(0f, distanceX - bounds.extents.x);
        float outsideZ = Mathf.Max(0f, distanceZ - bounds.extents.z);

        float outsideDistance = new Vector2(outsideX, outsideZ).magnitude;

        // � l'int�rieur du biome
        if (outsideDistance <= 0f)
            return 1f;

        // Pas de transition
        if (zone.transitionDistance <= 0f)
            return 0f;

        // Transition progressive
        float t = Mathf.InverseLerp(0f, zone.transitionDistance, outsideDistance);

        return Mathf.SmoothStep(1f, 0f, t);
    }

    Vector3 CellToWorldPoint(int x, int z, int resolution)
    {
        Vector3 size = terrain.terrainData.size;

        float worldX = terrain.transform.position.x +
            ((x + 0.5f) / resolution) * size.x;

        float worldZ = terrain.transform.position.z +
            ((z + 0.5f) / resolution) * size.z;

        return new Vector3(worldX, 0f, worldZ);
    }

    bool HasObject(Vector3 point)
    {
        float startY = terrain.transform.position.y +
                       terrain.terrainData.size.y + 10f;

        Vector3 start = new Vector3(point.x, startY, point.z);

        if (Physics.Raycast(start, Vector3.down, out RaycastHit hit, terrain.terrainData.size.y + 20f))
        {
            if (hit.collider.gameObject != terrain.gameObject)
                return true;
        }

        return false;
    }

    [ContextMenu("Paint Grass")]
    void PaintGrass()
    {
        if (terrain == null)
        {
            terrain = GetComponent<Terrain>();
        }
        Physics.SyncTransforms();

        TerrainData data = terrain.terrainData;
        int res = data.detailResolution;

        float[,] totalWeight = new float[res, res];

        foreach (BiomeZone zone in biomeZones)
        {
            int[,] grassMap = new int[res, res];

            for (int z = 0; z < res; z++)
            {
                for (int x = 0; x < res; x++)
                {
                    Vector3 point = CellToWorldPoint(x, z, res);

                    float weight = GetPointWeight(point, zone);

                    grassMap[z, x] = Mathf.RoundToInt(weight * grassDensity);

                    if (HasObject(point))
                        grassMap[z, x] = 0;

                    totalWeight[z, x] += weight;
                }
            }

            data.SetDetailLayer(0, 0, zone.grassLayerIndex, grassMap);
        }

        // Herbe libre
        int[,] freeGrassMap = new int[res, res];

        for (int z = 0; z < res; z++)
        {
            for (int x = 0; x < res; x++)
            {
                Vector3 point = CellToWorldPoint(x, z, res);

                if (HasObject(point))
                    continue;

                float weight = Mathf.Clamp01(1f - totalWeight[z, x]);

                freeGrassMap[z, x] = Mathf.RoundToInt(weight * grassDensity);
            }
        }

        data.SetDetailLayer(0, 0, freeGrassLayerIndex, freeGrassMap);
    }

    [ContextMenu("Paint Ground")]
    void PaintGround()
    {
        if (terrain == null)
        {
            terrain = GetComponent<Terrain>();
        }
        TerrainData data = terrain.terrainData;
        int res = data.alphamapResolution;
        int layers = data.alphamapLayers;

        float[,,] map = new float[res, res, layers];

        for (int z = 0; z < res; z++)
        {
            for (int x = 0; x < res; x++)
            {
                Vector3 point = CellToWorldPoint(x, z, res);
                float total = 0f;

                foreach (BiomeZone zone in biomeZones)
                {
                    float weight = GetPointWeight(point, zone);
                    map[z, x, zone.groundLayerIndex] += weight;
                    total += weight;
                }

                map[z, x, freeGroundLayerIndex] += Mathf.Clamp01(1f - total);

                float sum = 0f;
                for (int l = 0; l < layers; l++)
                {
                    sum += map[z, x, l];
                }

                if (sum > 0f)
                {
                    for (int l = 0; l < layers; l++)
                    {
                        map[z, x, l] /= sum;
                    }
                }
            }
        }

        data.SetAlphamaps(0, 0, map);
    }

    [ContextMenu("Clear All")]
    void ClearAll()
    {
        TerrainData data = terrain.terrainData;

        int res = data.detailResolution;
        int layers = data.detailPrototypes.Length;

        for (int l = 0; l < layers; l++)
        {
            int[,] emptyMap = new int[res, res];
            data.SetDetailLayer(0, 0, l, emptyMap);
        }

        res = data.alphamapResolution;
        layers = data.alphamapLayers;

        float[,,] emptyAlphamap = new float[res, res, layers];
        data.SetAlphamaps(0, 0, emptyAlphamap);
    }

    private void Start()
    {
        PaintGround();
        PaintGrass();
    }

    private void OnApplicationQuit()
    {
        ClearAll();
    }
}
