using UnityEngine;

// Pose un prefab tout autour du terrain pour marquer le bord de la map,
// et 4 murs invisibles pour que le joueur ne puisse pas sortir.
[DefaultExecutionOrder(260)]
public class MapBorder : MonoBehaviour
{
    [SerializeField] private TerrainGeneratorScript terrainGenerator;

    [Header("Décor")]
    [SerializeField] private GameObject borderPrefab;
    [SerializeField] private float spacing = 4f;  // distance entre deux prefabs
    [SerializeField] private float inset = 3f;    // distance entre le bord du terrain et la rangée
    [SerializeField] private float jitter = 1f;   // petit décalage aléatoire pour casser l'alignement
    [SerializeField] private float minScale = 0.9f;
    [SerializeField] private float maxScale = 1.2f;
    [SerializeField] private float insideMargin = 2f; // bande vide (sans props ni herbe) côté intérieur de la rangée

    [Header("Murs invisibles")]
    [SerializeField] private float wallHeight = 100f;
    [SerializeField] private float wallThickness = 2f;

    private void Start()
    {
        Terrain terrain = terrainGenerator.terrain;
        Vector3 start = terrain.transform.position; // coin du terrain
        Vector3 size = terrain.terrainData.size;

        // Les 4 coins de la rangée, un peu à l'intérieur du terrain
        Vector3 a = start + new Vector3(inset, 0f, inset);
        Vector3 b = start + new Vector3(size.x - inset, 0f, inset);
        Vector3 c = start + new Vector3(size.x - inset, 0f, size.z - inset);
        Vector3 d = start + new Vector3(inset, 0f, size.z - inset);

        PlaceLine(terrain, a, b);
        PlaceLine(terrain, b, c);
        PlaceLine(terrain, c, d);
        PlaceLine(terrain, d, a);

        CreateWalls(start, size);
    }

    // Pose un prefab tous les "spacing" mètres entre from et to
    private void PlaceLine(Terrain terrain, Vector3 from, Vector3 to)
    {
        int count = Mathf.CeilToInt(Vector3.Distance(from, to) / spacing);

        // i < count : on ne pose pas le dernier point, c'est le coin, déjà posé par la ligne suivante
        for (int i = 0; i < count; i++)
        {
            Vector3 position = Vector3.Lerp(from, to, (float)i / count);
            position += new Vector3(Random.Range(-jitter, jitter), 0f, Random.Range(-jitter, jitter));
            position.y = terrain.transform.position.y + terrain.SampleHeight(position); // hauteur du sol à cet endroit

            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            GameObject copy = Instantiate(borderPrefab, position, rotation, transform);
            copy.transform.localScale *= Random.Range(minScale, maxScale);
        }
    }

    // Un mur sur la meme ligne que les prefabs, pour que le joueur ne puisse pas sortir de la map
    private void CreateWalls(Vector3 start, Vector3 size)
    {
        float y = start.y + wallHeight / 2f;
        float middleX = start.x + size.x / 2f;
        float middleZ = start.z + size.z / 2f;

        // Les murs suivent les mêmes lignes que les arbres (à "inset" du bord)
        float minX = start.x + inset;
        float maxX = start.x + size.x - inset;
        float minZ = start.z + inset;
        float maxZ = start.z + size.z - inset;

        // + wallThickness pour que les murs se recouvrent dans les coins, sans trou
        float lengthX = maxX - minX + wallThickness;
        float lengthZ = maxZ - minZ + wallThickness;

        CreateWall("Wall_South", new Vector3(middleX, y, minZ), new Vector3(lengthX, wallHeight, wallThickness));
        CreateWall("Wall_North", new Vector3(middleX, y, maxZ), new Vector3(lengthX, wallHeight, wallThickness));
        CreateWall("Wall_West", new Vector3(minX, y, middleZ), new Vector3(wallThickness, wallHeight, lengthZ));
        CreateWall("Wall_East", new Vector3(maxX, y, middleZ), new Vector3(wallThickness, wallHeight, lengthZ));
    }

    // Vrai si le point est à l'intérieur de la rangée d'arbres, avec une marge pour ne pas toucher les troncs.
    // Calculé à chaque appel depuis le terrain : les scripts qui tournent avant MapBorder peuvent aussi l'utiliser.
    public bool IsInside(Vector3 point)
    {
        Terrain terrain = terrainGenerator.terrain;
        Vector3 start = terrain.transform.position;
        Vector3 size = terrain.terrainData.size;
        float margin = inset + jitter + insideMargin;

        return point.x > start.x + margin && point.x < start.x + size.x - margin
            && point.z > start.z + margin && point.z < start.z + size.z - margin;
    }

    private void CreateWall(string wallName, Vector3 center, Vector3 wallSize)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.SetParent(transform);
        wall.transform.position = center;

        BoxCollider box = wall.AddComponent<BoxCollider>();
        box.size = wallSize;
    }
}