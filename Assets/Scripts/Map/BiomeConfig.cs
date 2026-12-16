using UnityEngine;

// petite description pour comprendre vite fais : 

/*
 Element = cat�gorie de d�cor (arbres, rochers etc)
 numbSpawn = le nombre de prefab qu'on va craft
 prefab = le modele� copier
 elementGenerated = les copies g�n�r�es dans la sc�ne (5 arbres par exemple) || on pourrait appeler ca instance mais j'aime pas ce mot mdrr
 */

[System.Serializable]
public struct Element
{
    public GameObject prefab;
    public float percentSpawn;

    public float radius;

   

    [HideInInspector] public GameObject[] elementGenerated;
}

[CreateAssetMenu(fileName = "NewBiomeConfig", menuName = "Procedural Generation/Biome Config")]
public class BiomeConfig : ScriptableObject 
{
    public BiomeType biomeType;
    public GameObject spawnAnchor; // le point de spawn du biome (pour l'instant on a un seul point de spawn par biome)
    public Element[] elements; // la config de l'�l�ment qu'on veut faire pop


    private void OnValidate()
    {
        if (elements == null)
        {
            return;
        }

        for (int i = 0; i < elements.Length; i++)
        {
            if (elements[i].prefab != null && elements[i].radius <= 0f)
            {
                elements[i].radius = GetColliderRadius(elements[i].prefab);
            }
        }
    }

    float GetColliderRadius(GameObject prefab)
    {
        Collider collider = prefab.GetComponentInChildren<Collider>();

        if (collider == null)
        {
            return 0f;
        }

        Vector3 scale = collider.transform.lossyScale;

        if (collider is BoxCollider box)
        {
            return Mathf.Max(box.size.x * scale.x, box.size.z * scale.z) / 2f;
        }
        if (collider is SphereCollider sphere)
        {
            return sphere.radius * Mathf.Max(scale.x, scale.z);
        }
        if (collider is CapsuleCollider capsule)
        {
            return capsule.radius * Mathf.Max(scale.x, scale.z);
        }
        if (collider is MeshCollider meshCollider && meshCollider.sharedMesh != null)
        {
            Vector3 extents = meshCollider.sharedMesh.bounds.extents;
            return Mathf.Max(extents.x * scale.x, extents.z * scale.z);
        }
        return 0f;
    }
}