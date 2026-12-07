using UnityEngine;

public class BiomeGenerator : MonoBehaviour
{
    [SerializeField] private float generationRadius = 0f; 
    [SerializeField] private int seed = 1234;
    [SerializeField] private bool randomSeed = false;
    [SerializeField] private BiomeConfig biome; // le biome que tu vas créer dans le projet

    private void Start()
    {
        Generation();
    }

    [ContextMenu("Generate All")]
    private void Generation()
    {
        if (randomSeed) seed = Random.Range(1, 9999);

        Random.InitState(seed);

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
        for (int j = 0; j < biome.elements.Length; j++) // bon la j'ai inversé i et j mais c'est pareil
        {
            for (int i = 0; i < biome.elements[j].elementGenerated.Length; i++) // on parcours les éléments générés et on leur donne une transform.position a chacun :)
            {
                biome.elements[j].elementGenerated[i].transform.position = new Vector3(Random.Range(transform.position.x + (-generationRadius), transform.position.x + generationRadius), 1, Random.Range(transform.position.z + (-generationRadius), transform.position.z + generationRadius));
            }
        }
    }
}