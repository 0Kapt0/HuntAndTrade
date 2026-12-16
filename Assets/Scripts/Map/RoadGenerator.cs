using UnityEngine;

// Génère des routes qui partent de l'Outpost et serpentent vers l'extérieur de la map.
// Le résultat est une grille (1 case = 1 m) : 1 = route, 0 = pas de route, entre les deux = bord de la route.
[DefaultExecutionOrder(250)]
public class RoadGenerator : MonoBehaviour
{
    [SerializeField] private TerrainGeneratorScript terrainGenerator;
    [SerializeField] private Transform outpost;

    [Header("Seed")]
    [SerializeField] private int seed = 1234;
    [SerializeField] private bool randomSeed = false;

    [Header("Routes")]
    [SerializeField] private int roadCount = 4;
    [SerializeField] private float roadWidth = 6f;
    [SerializeField] private float edgeFade = 2f; // largeur du dégradé sur les bords de la route
    [SerializeField] private float roadLength = 300f;
    [SerializeField] private float stepLength = 5f;
    [SerializeField] private float maxTurnAngle = 15f; // virage max à chaque pas
    [SerializeField] private float maxDeviation = 45f; // écart max avec la direction de départ, empêche la route de faire demi-tour

    private float[,] roadMap;
    private Vector3 terrainPosition;
    private Vector3 terrainSize;

    private void Start()
    {
        terrainPosition = terrainGenerator.terrain.transform.position;
        terrainSize = terrainGenerator.terrain.terrainData.size;

        Generation();
    }

    [ContextMenu("Generate Roads")]
    public void Generation()
    {
        if (randomSeed) seed = Random.Range(1, 9999);

        // On garde l'état du hasard pour ne pas changer les tirages des autres scripts
        Random.State previousState = Random.state;
        Random.InitState(seed);

        roadMap = new float[Mathf.CeilToInt(terrainSize.x), Mathf.CeilToInt(terrainSize.z)];

        // Les routes sont réparties tout autour de l'Outpost, avec un peu d'aléatoire
        float firstAngle = Random.Range(0f, 360f);

        for (int i = 0; i < roadCount; i++)
        {
            float angle = firstAngle + i * 360f / roadCount + Random.Range(-20f, 20f);
            GenerateRoad(outpost.position, angle);
        }

        Random.state = previousState;
    }

    // Avance pas à pas depuis start en tournant un peu à chaque pas
    private void GenerateRoad(Vector3 start, float startAngle)
    {
        Vector3 position = start;
        float angle = startAngle;
        int steps = Mathf.RoundToInt(roadLength / stepLength);

        for (int i = 0; i < steps; i++)
        {
            angle += Random.Range(-maxTurnAngle, maxTurnAngle);
            angle = Mathf.Clamp(angle, startAngle - maxDeviation, startAngle + maxDeviation);

            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Vector3 next = position + direction * stepLength;

            PaintSegment(position, next);
            position = next;

            if (!IsInsideTerrain(position))
                break;
        }
    }

    // Pose des cercles tous les 50 cm entre a et b pour tracer un trait continu
    private void PaintSegment(Vector3 a, Vector3 b)
    {
        int samples = Mathf.CeilToInt(Vector3.Distance(a, b) / 0.5f);

        for (int i = 0; i <= samples; i++)
        {
            PaintCircle(Vector3.Lerp(a, b, (float)i / samples));
        }
    }

    private void PaintCircle(Vector3 center)
    {
        float halfWidth = roadWidth / 2f;
        float radius = halfWidth + edgeFade;

        int minX = Mathf.Max(0, Mathf.FloorToInt(center.x - terrainPosition.x - radius));
        int maxX = Mathf.Min(roadMap.GetLength(0) - 1, Mathf.CeilToInt(center.x - terrainPosition.x + radius));
        int minZ = Mathf.Max(0, Mathf.FloorToInt(center.z - terrainPosition.z - radius));
        int maxZ = Mathf.Min(roadMap.GetLength(1) - 1, Mathf.CeilToInt(center.z - terrainPosition.z + radius));

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                Vector2 cell = new Vector2(terrainPosition.x + x + 0.5f, terrainPosition.z + z + 0.5f);
                float distance = Vector2.Distance(cell, new Vector2(center.x, center.z));

                if (distance > radius)
                    continue;

                // 1 au milieu de la route, puis descend jusqu'à 0 sur le bord
                float weight = 1f - Mathf.InverseLerp(halfWidth, radius, distance);

                if (weight > roadMap[x, z])
                    roadMap[x, z] = weight;
            }
        }
    }

    private bool IsInsideTerrain(Vector3 point)
    {
        return point.x >= terrainPosition.x && point.x <= terrainPosition.x + terrainSize.x
            && point.z >= terrainPosition.z && point.z <= terrainPosition.z + terrainSize.z;
    }

    // Renvoie entre 0 (pas de route) et 1 (milieu de la route)
    public float GetRoadWeight(Vector3 point)
    {
        if (roadMap == null)
            return 0f;

        int x = Mathf.FloorToInt(point.x - terrainPosition.x);
        int z = Mathf.FloorToInt(point.z - terrainPosition.z);

        if (x < 0 || z < 0 || x >= roadMap.GetLength(0) || z >= roadMap.GetLength(1))
            return 0f;

        return roadMap[x, z];
    }

    public bool IsOnRoad(Vector3 point)
    {
        return GetRoadWeight(point) > 0f;
    }
}
