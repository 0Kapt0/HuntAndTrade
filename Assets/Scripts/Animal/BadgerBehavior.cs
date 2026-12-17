using UnityEngine;

public class Badger : AnimalBase
{
    [SerializeField] private float searchRadius = 25f;      // how far it looks for a rock
    [SerializeField] private float rockStopDistance = 1.5f; // stops this far from the rock, not inside it
    public float bluffDistance = 1f;

    private Transform rocks;    // the closest rock, found when needed
    private bool bluffDone;

    // Roams around the closest rock if there is one, else around its spawn point
    protected override Vector3 GetRoamCenter()
    {
        Transform rock = FindNearestWithTag("Rock", searchRadius);
        return rock != null ? rock.position : base.GetRoamCenter();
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
                SoundsManagerScript.instance.PlaySFX();
                bluffDone = true;
            }
            return; // phase 2 waits for the next frame
        }

        // PHASE 2: turn toward the closest rock and go there
        if (rocks == null) rocks = FindNearestWithTag("Rock", searchRadius);
        if (rocks == null)
        {
            currentState = AnimalState.Stopped;     // no rock around: it just stops after its bluff
            return;
        }

        Vector3 target = rocks.position;
        target.y = transform.position.y;

        if (Vector3.Distance(transform.position, target) <= rockStopDistance)
        {
            currentState = AnimalState.Stopped;
            Debug.Log("Badger reached the rocks.");
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position, target, animalData.runSpeed * Time.deltaTime);
    }
}