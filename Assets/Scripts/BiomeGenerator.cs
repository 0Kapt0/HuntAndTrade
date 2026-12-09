using UnityEngine;

[DefaultExecutionOrder(30)]
public class BiomeGenerator : MonoBehaviour
{
    [SerializeField] private float generationRadius = 0f; 
    [SerializeField] private int seed = 1234;
    [SerializeField] private bool randomSeed = false;
    [SerializeField] private BiomeConfig biome; // le biome que tu vas créer dans le projet

    private float posYElement = 20f;
    public float offsetY = 0;

    private void Start()
    {
        Generation();
    }

    [ContextMenu("Generate All")]
    public void Generation()
    {
        if (randomSeed) seed = Random.Range(1, 9999);

        Random.InitState(seed);

        Clear();

        for (int i = 0; i < biome.elements.Length; i++) 
        {
            biome.elements[i].elementGenerated = new GameObject[biome.elements[i].numbSpawn]; // ici, on sélectionne le tableau correpondant au type d'élément (arbre, rocher etc) puis on crée un nouveau tableau avec le nombre de truc a faire spawn

            //Init
            for (int j = 0; j < biome.elements[i].numbSpawn; j++) // on chope le tableau d'avant et on le rempli avec les prefab
            {
                biome.elements[i].elementGenerated[j] = Instantiate(biome.elements[i].prefab); 
            }
        }

        // Set Position
        for (int j = 0; j < biome.elements.Length; j++)
        {
            for (int i = 0; i < biome.elements[j].elementGenerated.Length; i++)
            {
                GameObject element = biome.elements[j].elementGenerated[i];

                // 1. On définit une position X/Z aléatoire
                float randomX = Random.Range(
                    transform.position.x - generationRadius,
                    transform.position.x + generationRadius
                );

                float randomZ = Random.Range(
                    transform.position.z - generationRadius,
                    transform.position.z + generationRadius
                );

                // 2. On place temporairement l'élément en hauteur
                element.transform.position = new Vector3(randomX, 100f, randomZ);

                // 3. On lance le Raycast vers le bas
                if (Physics.Raycast(element.transform.position, Vector3.down, out RaycastHit hit, 200f))
                {
                    // 4. On récupère la hauteur du terrain en World Space
                    posYElement = hit.point.y - offsetY;

                    // 5. On place l'élément sur le terrain
                    element.transform.position = new Vector3(randomX, posYElement, randomZ);
                }

                //Debug.DrawRay(element.transform.position, Vector3.down * 100f, Color.red, 20f);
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
                        //Destroy(biome.configs[i].intances[j]);
                        DestroyImmediate(biome.elements[i].elementGenerated[j]);
                    }
                }
            }
        }
    }
}