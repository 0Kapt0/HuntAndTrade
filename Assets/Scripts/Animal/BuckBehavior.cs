using UnityEngine;

public class Buck : AnimalBase
{
    public float hitRadius = 1.5f;      // how close counts as "the buck hit you"
    private bool hasHitPlayer;          // the charge hits only once

    // The buck charges the player, so it never runs away from him
    protected override bool CanPanic
    {
        get { return false; }
    }

    // Charge TOWARD the player, in a straight line, chosen once.
    protected override Vector3 ChooseDirection()
    {
        Vector3 toward = player.position - transform.position;
        toward.y = 0f;
        return toward.normalized;
    }

    protected override void Flee()
    {
        base.Flee();    // the normal straight run

        if (!hasHitPlayer && DistanceToPlayer() <= hitRadius)
        {
            hasHitPlayer = true;
            StunPlayer(animalData.stunDuration);    // CHANGED: the real stun
            Debug.Log("Buck hit the player! Stun for " + animalData.stunDuration + " s");
        }
    }
}