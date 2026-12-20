using UnityEngine;
using System.Collections.Generic;

// Une fois la map générée, déplace les points de spawn des animaux dans leur biome,
// à côté de l'ancre du biome (spawnAnchor) quand il y en a une.
[DefaultExecutionOrder(350)]
public class AnimalSpawnGeneratorV2 : MonoBehaviour
{
    [System.Serializable]
    public class SpawnZone
    {
        public BiomeType biomeType;
        public Transform pointsParent; // chaque enfant est un point de spawn || Version Quentin : On peut faire spawn les animaux partout dans le bon biome (pas besoin de spawn point prégénérer)
    }

    [SerializeField] private TerrainGeneratorScript terrainGenerator;
    [SerializeField] private BiomeGenerator biomeGenerator;
    [SerializeField] private RoadGenerator roadGenerator;
    [SerializeField] private MapBorder mapBorder;
    [SerializeField] private Transform outpost;
    [SerializeField] private SpawnZone[] zones;

    [Header("Règles")]
    [SerializeField] private float minOutpostDistance = 40f; // pas d'animal collé à la maison
    [SerializeField] private float minSpacing = 15f;         // distance mini entre deux points
    [SerializeField] private float freeRadius = 2f;          // place libre autour de l'animal
    [SerializeField] private int maxAttempts = 50;

    private List<Vector3> placedPoints = new List<Vector3>();

    private void Start()
    {
        Physics.SyncTransforms(); // les props viennent d'être déplacés : on met leurs colliders à jour avant les raycasts
        placedPoints.Clear();

        foreach (SpawnZone zone in zones)
            PlaceZone(zone);
    }

    private void PlaceZone(SpawnZone zone)
    {
        BiomeConfig biome = FindBiome(zone.biomeType);

        if (biome == null)
        {
            Debug.LogWarning("AnimalSpawnGenerator : aucun BiomeConfig avec le biomeType " + zone.biomeType);
            return;
        }

        List<GameObject> anchors = GetAnchors(biome, out float anchorRadius);

        foreach (Transform point in zone.pointsParent)
        {
            if (!TryPlacePoint(point, biome, anchors, anchorRadius))
                Debug.LogWarning("AnimalSpawnGenerator : pas de place trouvée pour " + point.name + " (" + zone.biomeType + ")");
        }
    }

    // Plusieurs essais : dès qu'une position est valide, on y met le point
    private bool TryPlacePoint(Transform point, BiomeConfig biome, List<GameObject> anchors, float anchorRadius)
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 candidate;

            if (anchors.Count > 0)
            {
                // A côté d'une ancre prise au hasard, juste en dehors de son rayon
                GameObject anchor = anchors[Random.Range(0, anchors.Count)];
                Vector3 direction = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;

                // Taille réelle de l'ancre (son collider), pas son rayon d'espacement
                Collider anchorCollider = anchor.GetComponentInChildren<Collider>();
                float anchorSize = anchorCollider != null ? Mathf.Max(anchorCollider.bounds.extents.x, anchorCollider.bounds.extents.z) : 0f;
                float distance = anchorSize + freeRadius + 0.5f;

                candidate = anchor.transform.position + direction * distance;
            }
            else
            {
                candidate = RandomPointOnTerrain();
            }

            if (IsValid(candidate, biome, out Vector3 ground))
            {
                point.position = ground;
                point.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                placedPoints.Add(ground);
                return true;
            }
        }

        return false;
    }

    private bool IsValid(Vector3 candidate, BiomeConfig biome, out Vector3 ground)
    {
        ground = Vector3.zero;

        // 1. Dans le bon biome
        if (biomeGenerator.GetBiomeAtWorldPosition(candidate) != biome)
            return false;

        // 2. Le rayon doit toucher le terrain (pas un prop, pas l'Outpost)
        Terrain terrain = terrainGenerator.terrain;
        float top = terrain.transform.position.y + terrain.terrainData.size.y + 10f;
        Vector3 rayStart = new Vector3(candidate.x, top, candidate.z);

        if (!Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, terrain.terrainData.size.y + 20f))
            return false;

        if (hit.collider != terrainGenerator.terrainCollider)
            return false;

        // 3. Pas sur une route
        if (roadGenerator != null && roadGenerator.IsOnRoad(hit.point))
            return false;

        // 3 bis. Pas au-delà de la bordure de la map
        if (mapBorder != null && !mapBorder.IsInside(hit.point))
            return false;

        // 4. Aucun collider (arbre, rocher...) dans une sphère de freeRadius, à part le terrain
        Collider[] overlaps = Physics.OverlapSphere(hit.point + Vector3.up * freeRadius, freeRadius);

        foreach (Collider overlap in overlaps)
        {
            if (overlap != terrainGenerator.terrainCollider)
                return false;
        }

        // 5. Loin de l'Outpost
        if (Vector3.Distance(hit.point, outpost.position) < minOutpostDistance)
            return false;

        // 6. Loin des autres points de spawn
        foreach (Vector3 other in placedPoints)
        {
            if (Vector3.Distance(hit.point, other) < minSpacing)
                return false;
        }

        ground = hit.point;
        return true;
    }

    private BiomeConfig FindBiome(BiomeType type)
    {
        foreach (BiomeConfig biome in biomeGenerator.BiomesList)
        {
            if (biome.biomeType == type)
                return biome;
        }
        return null;
    }

    // Renvoie les copies posées du prefab ancre du biome, et le rayon de cet élément
    private List<GameObject> GetAnchors(BiomeConfig biome, out float anchorRadius)
    {
        List<GameObject> anchors = new List<GameObject>();
        anchorRadius = 0f;

        if (biome.spawnAnchor == null)
            return anchors;

        foreach (Element element in biome.elements)
        {
            if (element.prefab != biome.spawnAnchor || element.elementGenerated == null)
                continue;

            anchorRadius = element.radius;

            foreach (GameObject copy in element.elementGenerated)
            {
                if (copy != null)
                    anchors.Add(copy);
            }
        }

        if (anchors.Count == 0)
            Debug.LogWarning("AnimalSpawnGenerator : l'ancre de " + biome.name + " n'est pas dans ses elements, ou aucune copie n'a été posée");

        return anchors;
    }

    private Vector3 RandomPointOnTerrain()
    {
        Vector3 position = terrainGenerator.terrain.transform.position;
        Vector3 size = terrainGenerator.terrain.terrainData.size;

        return new Vector3(Random.Range(position.x, position.x + size.x), 0f, Random.Range(position.z, position.z + size.z));
    }

    // Affiche les points dans la Scene view
    private void OnDrawGizmos()
    {
        if (zones == null)
            return;

        Gizmos.color = Color.magenta;

        foreach (SpawnZone zone in zones)
        {
            if (zone.pointsParent == null)
                continue;

            foreach (Transform point in zone.pointsParent)
                Gizmos.DrawWireSphere(point.position, freeRadius);
        }
    }
}