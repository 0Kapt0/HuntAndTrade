
using Unity.VisualScripting;
using UnityEngine;

[DefaultExecutionOrder(400)]
public class TerrainPainter : MonoBehaviour
{
    [System.Serializable]
    public class BiomeZone
    {
        public BiomeConfig biome;
        public int grassLayerIndex;
    }

    [Header("Biome")]
    [SerializeField] private BiomeGenerator biomeGenerator;
    [SerializeField] private BiomeZone[] biomeZones;

    [Header("Grass")]
    [SerializeField] private int grassDensity = 8;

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

                // Récupérer le biome correspondant
                BiomeConfig currentBiome = biomeGenerator.GetBiomeAtWorldPosition(point);

                // Trouver la couche d'herbe correspondante
                // A mon avis ca devrait être ici que tu dois peindre le sol Jaurès ;)
                for (int i = 0; i < biomeZones.Length; i++)
                {
                    if (biomeZones[i].biome == currentBiome)
                    {
                        grassMaps[i][z, x] = grassDensity;
                        break;
                    }
                }
            }
        }

        // Appliquer les couches d'herbe
        for (int i = 0; i < biomeZones.Length; i++)
        {
            terrainData.SetDetailLayer(0, 0, biomeZones[i].grassLayerIndex, grassMaps[i]); // on prend le layerIndex par exemple (3) puis on prend la texture 3 dans les herbes dispo dans le terrain 
        }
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
        PaintGrass();
    }

    private void OnApplicationQuit()
    {
        ClearGrass();
    }
}
