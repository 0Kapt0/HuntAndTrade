using UnityEngine;

// S'exécute juste après TerrainGeneratorScript, sans le modifier.
// 1. Aplatit le terrain près des bords, jusqu'à la hauteur "baseHeight" du générateur.
// 2. Pose un grand sol plat autour du terrain, à cette même hauteur, qui devient transparent en s'éloignant
//    pour se fondre dans le ciel. La map elle-même reste nette.
[DefaultExecutionOrder(100)]
public class TerrainEdgeFlattener : MonoBehaviour
{
    [SerializeField] private TerrainGeneratorScript terrainGenerator;

    [Header("Bords plats")]
    [SerializeField] private float edgeFlatWidth = 40f; // sur combien de mètres le relief redescend avant le bord

    [Header("Sol autour de la map")]
    [SerializeField] private Material groundMaterial;   // URP Lit en Surface Type : Transparent
    [SerializeField] private float groundSize = 1000f;  // distance couverte par le sol au-delà du terrain
    [Range(0f, 1f)]
    [SerializeField] private float fadeStart = 0.1f;    // part du sol qui reste opaque avant de s'effacer (0.1 = les premiers 10 %)

    private void Start()
    {
        // Si le champ est vide (prefab posé dans une scène), on cherche le générateur tout seul
        if (terrainGenerator == null)
            terrainGenerator = FindFirstObjectByType<TerrainGeneratorScript>();

        Terrain terrain = terrainGenerator.terrain;

        FlattenEdges(terrain.terrainData);
        CreateGround(terrain);
    }

    private void FlattenEdges(TerrainData data)
    {
        int resolution = data.heightmapResolution;
        float[,] heights = data.GetHeights(0, 0, resolution, resolution);
        Vector3 size = data.size;

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                // Position du point en mètres sur le terrain
                float meterX = (float)x / (resolution - 1) * size.x;
                float meterZ = (float)z / (resolution - 1) * size.z;

                // Distance au bord le plus proche
                float distanceToEdge = Mathf.Min(meterX, size.x - meterX, meterZ, size.z - meterZ);

                // 0 au bord, 1 à "edgeFlatWidth" mètres du bord, avec une transition douce
                float influence = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, edgeFlatWidth, distanceToEdge));

                heights[z, x] = Mathf.Lerp(terrainGenerator.baseHeight, heights[z, x], influence);
            }
        }

        data.SetHeights(0, 0, heights);
    }

    // Un cadre plat autour du terrain : 4 trapèzes entre le bord du terrain et un grand carré extérieur.
    // UV : v = 0 contre le terrain, v = 1 au bout du sol. La texture de fondu utilise ce v.
    private void CreateGround(Terrain terrain)
    {
        Vector3 start = terrain.transform.position;
        Vector3 size = terrain.terrainData.size;
        float y = start.y + terrainGenerator.baseHeight * size.y;

        float minX = start.x;
        float maxX = start.x + size.x;
        float minZ = start.z;
        float maxZ = start.z + size.z;
        float g = groundSize;

        Vector3[] vertices =
        {
            // Coins du terrain (0 à 3)
            new Vector3(minX, y, minZ),
            new Vector3(maxX, y, minZ),
            new Vector3(maxX, y, maxZ),
            new Vector3(minX, y, maxZ),
            // Coins extérieurs (4 à 7)
            new Vector3(minX - g, y, minZ - g),
            new Vector3(maxX + g, y, minZ - g),
            new Vector3(maxX + g, y, maxZ + g),
            new Vector3(minX - g, y, maxZ + g),
        };

        Vector2[] uvs =
        {
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(1f, 0f),
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(1f, 1f),
        };

        int[] triangles =
        {
            0, 1, 5,   0, 5, 4, // Sud
            1, 2, 6,   1, 6, 5, // Est
            2, 3, 7,   2, 7, 6, // Nord
            3, 0, 4,   3, 4, 7, // Ouest
        };

        Mesh mesh = new Mesh();
        mesh.name = "OuterGround";
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject ground = new GameObject("OuterGround");
        ground.transform.SetParent(transform, false);
        ground.transform.position = Vector3.zero;
        ground.transform.rotation = Quaternion.identity;
        ground.AddComponent<MeshFilter>().mesh = mesh;

        // .material crée une copie du matériau pour cet objet : l'asset dans le projet n'est pas modifié
        MeshRenderer meshRenderer = ground.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = groundMaterial;
        meshRenderer.material.SetTexture("_BaseMap", CreateFadeTexture());
    }

    // Petite texture : opaque en bas (v = 0), de plus en plus transparente vers le haut (v = 1)
    private Texture2D CreateFadeTexture()
    {
        int height = 64;
        Texture2D texture = new Texture2D(2, height);
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int i = 0; i < height; i++)
        {
            float v = (float)i / (height - 1);
            float alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(fadeStart, 1f, v));
            texture.SetPixel(0, i, new Color(1f, 1f, 1f, alpha));
            texture.SetPixel(1, i, new Color(1f, 1f, 1f, alpha));
        }

        texture.Apply();
        return texture;
    }
}
