using UnityEngine;

public class Raccoon : AnimalBase
{
    [SerializeField] private float searchRadius = 25f;        // how far it looks for a rock
    [SerializeField] private float hideOffset = 1.5f;         // how far behind the rock
    [SerializeField] private float fallbackRunDistance = 8f;  // if no rock: runs this far, then stops

    private Vector3 hideTarget;
    private bool hasHideTarget;

    // Called once, when the run begins
    protected override Vector3 ChooseDirection()
    {
        Transform rock = FindNearestWithTag("Rock", searchRadius);
        if (rock == null)
        {
            hasHideTarget = false;
            return base.ChooseDirection();      // no rock: run away like a rabbit
        }

        // the point on the far side of the rock, seen from the player
        Vector3 behind = rock.position - player.position;
        behind.y = 0f;
        hideTarget = rock.position + behind.normalized * hideOffset;
        hideTarget.y = transform.position.y;
        hasHideTarget = true;

        Vector3 direction = hideTarget - transform.position;
        direction.y = 0f;
        return direction.normalized;
    }

    protected override void Flee()
    {
        // no rock found: normal straight run, then stop
        if (!hasHideTarget)
        {
            base.Flee();
            if (Vector3.Distance(transform.position, moveStartPosition) >= fallbackRunDistance)
            {
                currentState = AnimalState.Stopped;
            }
            return;
        }

        // move toward the hiding point, never beyond it
        transform.position = Vector3.MoveTowards(
            transform.position, hideTarget, animalData.runSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, hideTarget) < 0.05f)
        {
            currentState = AnimalState.Stopped;
            Debug.Log("Raccoon is hiding.");
        }
    }

    // Roams around the closest rock if there is one, else around its spawn point
    protected override Vector3 GetRoamCenter()
    {
        Transform rock = FindNearestWithTag("Rock", searchRadius);
        return rock != null ? rock.position : base.GetRoamCenter();
    }
}