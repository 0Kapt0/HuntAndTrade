using UnityEngine;

public class Raccoon : AnimalBase
{
    public Transform hidingSpot;    // where it runs to
    public Transform roamCenter;    // center of its roaming circle

    protected override void Start()
    {
        base.Start();   // keeps the player search, the Animator, etc.

        // a spawned copy loses its scene references, so it finds the markers by name
        if (hidingSpot == null) hidingSpot = FindMarker("RaccoonHidingSpot");
        if (roamCenter == null) roamCenter = FindMarker("RaccoonRoamCenter");
    }

    protected override Vector3 GetRoamCenter()
    {
        return roamCenter != null ? roamCenter.position : base.GetRoamCenter();
    }
    
    protected override void Flee()
    {
        // keep the raccoon's own height, so it doesn't sink or float
        Vector3 target = hidingSpot.position;
        target.y = transform.position.y;

        // move toward the target, never beyond it
        transform.position = Vector3.MoveTowards(
            transform.position, target, animalData.runSpeed * Time.deltaTime);

        // arrived: stop here
        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            currentState = AnimalState.Stopped;
            Debug.Log("Raccoon is hiding.");
        }
    }
}