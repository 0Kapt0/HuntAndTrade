using UnityEngine;

public class Raccoon : AnimalBase
{
    public Transform hidingSpot;    // marker placed just past the boulder's corner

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