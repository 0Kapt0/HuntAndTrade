using UnityEngine;

// petite description pour comprendre vite fais : 

/*
 Element = catégorie de décor (arbres, rochers etc)
 numbSpawn = le nombre de prefab qu'on va craft
 prefab = le modeleà copier
 elementGenerated = les copies générées dans la scène (5 arbres par exemple) || on pourrait appeler ca instance mais j'aime pas ce mot mdrr
 */

[System.Serializable]
public struct Element
{
    public GameObject prefab;
    public int numbSpawn;

    [HideInInspector] public GameObject[] elementGenerated;
}

[CreateAssetMenu(fileName = "NewBiomeConfig", menuName = "Procedural Generation/Biome Config")]
public class BiomeConfig : ScriptableObject 
{
    public Element[] elements; // la config de l'élément qu'on veut faire pop
    public GameObject map; // la disposition basique de la map avec l'herbe dessus 
}