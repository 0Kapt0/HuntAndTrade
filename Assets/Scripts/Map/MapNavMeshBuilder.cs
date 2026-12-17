using System.Collections;
using UnityEngine;
using Unity.AI.Navigation;

// Construit le NavMesh au lancement, une fois la map générée (terrain, routes, bordure, props).
// Les réglages (agent, Use Geometry...) se font dans l'Inspector du NavMeshSurface.
[DefaultExecutionOrder(360)]
public class MapNavMeshBuilder : MonoBehaviour
{
    [SerializeField] private NavMeshSurface surface;

    private IEnumerator Start()
    {
        // On attend une frame : les props non posés sont détruits à la fin de la frame (Destroy),
        // sinon leurs colliders seraient encore là et feraient des trous dans le NavMesh
        yield return null;

        Physics.SyncTransforms(); // les props viennent d'être déplacés : on met leurs colliders à jour

        float startTime = Time.realtimeSinceStartup;
        surface.BuildNavMesh();
        Debug.Log("NavMesh construit en " + (Time.realtimeSinceStartup - startTime).ToString("0.00") + " s");
    }

    // The map generator calls this at the very end of the generation
    public void Build()
    {
        surface.BuildNavMesh();
    }
}