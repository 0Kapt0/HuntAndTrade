using UnityEngine;

public class Badger : AnimalBase
{
    public Transform rocks;
    public Transform roamCenter;
    public float bluffDistance = 1f;
    private bool bluffDone;

    protected override void Start()
    {
        base.Start();

        if (rocks == null) rocks = FindMarker("BadgerRocks");
        if (roamCenter == null) roamCenter = FindMarker("BadgerRoamCenter");
    }

    protected override Vector3 GetRoamCenter()
    {
        return roamCenter != null ? roamCenter.position : base.GetRoamCenter();
    }

    
    
    protected override void Flee()
    {
        // PHASE 1: the bluff, a short step toward the player
        if (!bluffDone)
        {
            Vector3 toward = player.position - transform.position;
            toward.y = 0f;
            transform.position += toward.normalized * animalData.runSpeed * Time.deltaTime;

            if (Vector3.Distance(transform.position, moveStartPosition) >= bluffDistance)
            {
                bluffDone = true;
            }
            return; // phase 2 waits for the next frame
        }

        // PHASE 2: turn toward the rocks and go there
        Vector3 target = rocks.position;
        target.y = transform.position.y;
        transform.position = Vector3.MoveTowards(
            transform.position, target, animalData.runSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            currentState = AnimalState.Stopped;
            Debug.Log("Badger reached the rocks.");
        }
    }
}