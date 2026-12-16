using UnityEngine;

[System.Serializable]
public class OctaveSettings
{
    public float frequency = 1f;
    public float amplitude = 0.5f;
}

public class TerrainGeneratorScript : MonoBehaviour
{
    [Header("Terrain")]
    public Terrain terrain { get; private set; }
    [HideInInspector] public TerrainCollider terrainCollider;
    public int depth = 512;
    public int width = 512;
    public int height = 40;

    [Header("Noise")]
    public OctaveSettings[] octaves;
    public float scaleNoise = 20f;

    [Header("Flat Zone")]
    public float posX = 8f;
    public float posY = 2f;
    public float flatRadius = 30f;
    public float transitionRadius = 20f;
    [Range(0f, 1f)]
    public float baseHeight = 0.1f;

    public float offsetX = 9.5f;
    public float offsetY = 12.1f;

    public bool randOffset = false;

    private void Awake()
    {
        if(randOffset)
        {
            offsetX = Random.Range(0f, 9999f);
            offsetY = Random.Range(0f, 9999f);
        }
    }

    private void Start()
    {
        terrainCollider = GetComponent<TerrainCollider>();
        terrain = GetComponent<Terrain>();
        terrain.terrainData = GenerateTerrain(terrain.terrainData);
    }

    TerrainData GenerateTerrain(TerrainData terrainData)
    {
        terrainData.heightmapResolution = width + 1;
        terrainData.size = new Vector3(width, height, depth);

        terrainData.SetHeights(0, 0, GenerateHeights());

        return terrainData;
    }

    float[,] GenerateHeights()
    {
        float[,] heights = new float[depth + 1, width + 1];

        for (int z = 0; z <= depth; z++)
        {
            for (int x = 0; x <= width; x++)
            {
                heights[z, x] = CalculateHeight(x, z);
            }
        }

        return heights;
    }

    float CalculateHeight(int x, int z)
    {
        float total = 0f;
        float maxAmplitude = 0f;

        // Calcul des différentes octaves
        for (int i = 0; i < octaves.Length; i++)
        {
            float xCoord = (float)x / width * scaleNoise * octaves[i].frequency;
            float zCoord = (float)z / depth * scaleNoise * octaves[i].frequency;

            float noise = Mathf.PerlinNoise(xCoord, zCoord);

            total += noise * octaves[i].amplitude;
            maxAmplitude += octaves[i].amplitude;
        }

        // Normalisation
        float noiseHeight = maxAmplitude > 0f ? total / maxAmplitude : 0f;

        // Calcul de la distance par rapport au centre
        float distance = Vector2.Distance(
            new Vector2(x, z),
            new Vector2(width / posX, depth / posY)
        );

        // Calcul de l'influence du relief
        float influence = Mathf.InverseLerp(
            flatRadius,
            flatRadius + transitionRadius,
            distance
        );

        influence = Mathf.SmoothStep(0f, 1f, influence);

        // Application de la zone plate
        return Mathf.Lerp(baseHeight, noiseHeight, influence);
    }
}
