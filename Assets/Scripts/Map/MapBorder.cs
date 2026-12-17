using UnityEngine;
using System.Collections.Generic;

// Peint des arbres de terrain tout autour de la map pour marquer le bord,
// et pose 4 murs invisibles pour que le joueur ne puisse pas sortir.
[DefaultExecutionOrder(260)]
public class MapBorder : MonoBehaviour
{
    [SerializeField] private TerrainGeneratorScript terrainGenerator;

    // Les arbres sont peints comme avec l'outil Paint Trees du terrain (légers, en instancing).
    // L'ancienne version posait des prefabs : lignes marquées "Décor", à décommenter pour y revenir.
    [Header("Arbres peints")]
    [SerializeField] private bool paintTrees = true;
    [SerializeField] private int treePrototypeIndex = 0;  // index de l'arbre dans Paint Trees > Edit Trees du terrain
    [SerializeField] private float bandWidth = 6f;        // largeur de la bande d'arbres depuis le bord du terrain
    [SerializeField] private float treeDensity = 3f;      // nombre d'arbres pour 100 m² de bande
    [SerializeField] private float treeMinScale = 0.9f;
    [SerializeField] private float treeMaxScale = 1.3f;

    [Header("Bordure")]
    // [SerializeField] private GameObject borderPrefab;              // Décor
    // [SerializeField] private float spacing = 4f;  // distance entre deux prefabs    // Décor
    [SerializeField] private float inset = 3f;    // distance entre le bord du terrain et la ligne des murs
    [SerializeField] private float jitter = 1f;   // petit décalage aléatoire des prefabs (sert encore à la marge de IsInside)
    // [SerializeField] private float minScale = 0.9f;                // Décor
    // [SerializeField] private float maxScale = 1.2f;                // Décor
    [SerializeField] private float insideMargin = 2f; // bande vide (sans props ni herbe) côté intérieur de la bordure

    [Header("Murs invisibles")]
    [SerializeField] private float wallHeight = 100f;
    [SerializeField] private float wallThickness = 2f;

    private void Start()
    {
        Terrain terrain = terrainGenerator.terrain;
        Vector3 start = terrain.transform.position; // coin du terrain
        Vector3 size = terrain.terrainData.size;

        // Décor : les 4 coins de la rangée, un peu à l'intérieur du terrain
        // Vector3 a = start + new Vector3(inset, 0f, inset);
        // Vector3 b = start + new Vector3(size.x - inset, 0f, inset);
        // Vector3 c = start + new Vector3(size.x - inset, 0f, size.z - inset);
        // Vector3 d = start + new Vector3(inset, 0f, size.z - inset);

        // PlaceLine(terrain, a, b);
        // PlaceLine(terrain, b, c);
        // PlaceLine(terrain, c, d);
        // PlaceLine(terrain, d, a);

        if (paintTrees)
            PaintBorderTrees(terrain.terrainData);

        CreateWalls(start, size);
    }

    // Peint des arbres de terrain au hasard dans une bande de "bandWidth" mètres le long des 4 bords.
    // Remplace tous les arbres déjà peints sur le terrain.
    private void PaintBorderTrees(TerrainData data)
    {
        if (treePrototypeIndex >= data.treePrototypes.Length)
        {
            Debug.LogWarning("MapBorder : aucun arbre à l'index " + treePrototypeIndex + ". Ajoute-le dans Paint Trees > Edit Trees > Add Tree du terrain.");
            return;
        }

        Vector3 size = data.size;

        // Surface de la bande = surface du terrain - surface du rectangle intérieur sans arbres
        float bandArea = size.x * size.z - (size.x - 2f * bandWidth) * (size.z - 2f * bandWidth);
        int count = Mathf.RoundToInt(bandArea / 100f * treeDensity);

        List<TreeInstance> trees = new List<TreeInstance>();

        while (trees.Count < count)
        {
            // Un point au hasard sur le terrain, gardé seulement s'il est dans la bande
            float x = Random.Range(0f, size.x);
            float z = Random.Range(0f, size.z);
            bool inBand = x < bandWidth || x > size.x - bandWidth || z < bandWidth || z > size.z - bandWidth;

            if (!inBand)
                continue;

            float scale = Random.Range(treeMinScale, treeMaxScale);

            TreeInstance tree = new TreeInstance();
            tree.prototypeIndex = treePrototypeIndex;
            tree.position = new Vector3(x / size.x, 0f, z / size.z); // position entre 0 et 1 sur le terrain
            tree.widthScale = scale;
            tree.heightScale = scale;
            tree.rotation = Random.Range(0f, Mathf.PI * 2f);          // en radians
            tree.color = Color.white;
            tree.lightmapColor = Color.white;

            trees.Add(tree);
        }

        data.SetTreeInstances(trees.ToArray(), true); // true : chaque arbre est posé sur le sol
    }

    // Décor : pose un prefab tous les "spacing" mètres entre from et to
    // private void PlaceLine(Terrain terrain, Vector3 from, Vector3 to)
    // {
    //     int count = Mathf.CeilToInt(Vector3.Distance(from, to) / spacing);
    //
    //     // i < count : on ne pose pas le dernier point, c'est le coin, déjà posé par la ligne suivante
    //     for (int i = 0; i < count; i++)
    //     {
    //         Vector3 position = Vector3.Lerp(from, to, (float)i / count);
    //         position += new Vector3(Random.Range(-jitter, jitter), 0f, Random.Range(-jitter, jitter));
    //         position.y = terrain.transform.position.y + terrain.SampleHeight(position); // hauteur du sol à cet endroit
    //
    //         Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
    //         GameObject copy = Instantiate(borderPrefab, position, rotation, transform);
    //         copy.transform.localScale *= Random.Range(minScale, maxScale);
    //     }
    // }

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

    private void OnApplicationQuit()
    {
        // Supprime les arbres peints pour ne pas les garder dans l'éditeur
        if (paintTrees)
            terrainGenerator.terrain.terrainData.treeInstances = new TreeInstance[0];
    }
}