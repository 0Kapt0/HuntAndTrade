using System.Collections;
using UnityEngine;
using Unity.AI.Navigation;
[DefaultExecutionOrder(1000)]
public class MapNavMeshBuilder : MonoBehaviour
{
    [SerializeField] private NavMeshSurface surface;

    private IEnumerator Start()
    {
        
        yield return null;

        Physics.SyncTransforms(); 

        float startTime = Time.realtimeSinceStartup;
        surface.BuildNavMesh();
        Debug.Log("NavMesh construit en " + (Time.realtimeSinceStartup - startTime).ToString("0.00") + " s");
    }

    
    public void Build()
    {
        surface.BuildNavMesh();
    }
}