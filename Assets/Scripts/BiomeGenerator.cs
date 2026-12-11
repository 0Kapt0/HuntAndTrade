using UnityEngine;

using System.Collections.Generic;

[DefaultExecutionOrder(300)]
public class BiomeGenerator : MonoBehaviour
{
    [SerializeField] private int seed = 1234;
    [SerializeField] private bool randomSeed = false;
    [SerializeField] private BiomeConfig biome; // le biome que tu vas créer dans le projet

    [SerializeField] private int maxAttempts = 10;
    private Vector2 generationRadius = Vector2.zero;
    private MeshRenderer meshRenderer;

    public Bounds BiomeBounds => meshRenderer.bounds;
    private float surface = 0;

    private List<Vector3> placedPositions = new List<Vector3>();
    private List<float> placedRadii = new List<float>();

    private void Awake()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>();
    }

    private void Start()
    {
        Vector3 size = meshRenderer.bounds.size;
        generationRadius.x = size.x / 2;
        generationRadius.y = size.z / 2;

        Mathf.RoundToInt(surface = generationRadius.x * generationRadius.y);

        Generation();
    }

        bool IsFree(Vector3 position, float radius)
    {
        for (int i = 0; i < placedPositions.Count; i++)
        {
            float distance = Vector3.Distance(position, placedPositions[i]);

            if (distance < radius + placedRadii[i])
            {
                return false;
            }
        }
        return true;
    }

    [ContextMenu("Generate All")]
    public void Generation()
    {
        if (randomSeed) seed = Random.Range(1, 9999);

        Random.InitState(seed);

        Clear();

        placedPositions.Clear();
        
        placedRadii.Clear();

        for (int i = 0; i < biome.elements.Length; i++) 
        {
            biome.elements[i].elementGenerated = new GameObject[(int)biome.elements[i].percentSpawn]; // ici, on sélectionne le tableau correpondant au type d'élément (arbre, rocher etc) puis on crée un nouveau tableau avec le nombre de truc a faire spawn

            //Init
            for (int j = 0; j < biome.elements[i].percentSpawn; j++) // on chope le tableau d'avant et on le rempli avec les prefab
            {
                biome.elements[i].elementGenerated[j] = Instantiate(biome.elements[i].prefab);
                Debug.Log(Mathf.RoundToInt(surface * (biome.elements[i].percentSpawn / 100)));
            }
        }

        // Set Position
        for (int j = 0; j < biome.elements.Length; j++)
        {
            for (int i = 0; i < biome.elements[j].elementGenerated.Length; i++)
            {
                GameObject element = biome.elements[j].elementGenerated[i];

                float radius = biome.elements[j].radius;
               

                bool placed = false;

                for (int attempt = 0; attempt < maxAttempts; attempt++)
                {
                    Vector3 biomeCenter = meshRenderer.bounds.center;

                    float randomX = Random.Range(biomeCenter.x - generationRadius.x, biomeCenter.x + generationRadius.x);
                    float randomZ = Random.Range(biomeCenter.z - generationRadius.y, biomeCenter.z + generationRadius.y);

                    Vector3 rayStart = new Vector3(randomX, 100f, randomZ);

                    if (!Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 200f))
                    {
                        continue;
                    }

                    if (hit.collider.GetComponent<Terrain>() == null)
                    {
                        continue;
                    }

                    Vector3 position = hit.point;

                    if (!IsFree(position, radius))
                    {
                        continue;
                    }

                    element.transform.position = position;
                    element.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

                    placedPositions.Add(position);
                    placedRadii.Add(radius);
                    placed = true;
                    break;
                }

                if (!placed)
                {
                    Destroy(element);
                }
            }
        }
    }

    [ContextMenu("Clear All")]
    private void Clear()
    {
        if(biome.elements != null)
        {
            //Clear -> ici on vient juste parcourir les éléments de notre biome. (arbres, rochers, buissons etc)
            for (int i = 0; i < biome.elements.Length; i++)
            {
                if (biome.elements[i].elementGenerated != null) // on vérifie qu'il soit pas null
                {
                    for (int j = 0; j < biome.elements[i].elementGenerated.Length; j++) // puis on parcours le nombre d'éléments généré par nos éléménts et on les détruits pour refresh lors d'une nouvelle génération (jsp si c'est très clair ca mais tkt)
                    {
                        Destroy(biome.elements[i].elementGenerated[j]);
                        //DestroyImmediate(biome.elements[i].elementGenerated[j]);
                    }
                }
            }
        }
    }
}