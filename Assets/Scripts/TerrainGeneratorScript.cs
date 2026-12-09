
using UnityEngine;

public class TerrainGeneratorScript : MonoBehaviour
{
    [Header("Terrain")]
    public int depth = 256;
    public int width = 256;
    public int height = 60;
    public float scale = 20f;

    [Header("Flat Zone")]
    public float posX = 8f;
    public float posY = 2f;
    public float flatRadius = 30f;
    public float transitionRadius = 20f;

    public float offsetX = 9.5f;
    public float offsetY = 12.1f;

    public bool randOffset = false;

    private void Start()
    {
        if(randOffset)
        {
            offsetX = Random.Range(0f, 9999f);
            offsetY = Random.Range(0f, 9999f);
        }
    }

    private void Update()
    {
        Terrain terrain = GetComponent<Terrain>();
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
        // Perlin Noise
        float xCoord = (float)x / width * scale + offsetX;
        float zCoord = (float)z / depth * scale + offsetY;

        float noise = Mathf.PerlinNoise(xCoord, zCoord);

        // Distance par rapport au centre
        float centerX = width / posX;
        float centerZ = depth / posY;

        float distance = Vector2.Distance(
            new Vector2(x, z),
            new Vector2(centerX, centerZ)
        );

        // Calcul de l'influence du relief
        float influence = Mathf.InverseLerp(
            flatRadius,
            flatRadius + transitionRadius,
            distance
        );

        influence = Mathf.SmoothStep(0f, 1f, influence);

        // Hauteur finale normalisée
        float baseHeight = 0.1f;

        return baseHeight + noise * influence * 0.5f;
    }
}
