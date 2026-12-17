using UnityEngine;

public class Buck : AnimalBase
{
    public float hitRadius = 1.5f;      
    private bool hasHitPlayer;          

    // Charge TOWARD the player, in a straight line, chosen once.
    protected override Vector3 ChooseDirection()
    {
        Vector3 toward = player.position - transform.position;
        toward.y = 0f;
        return toward.normalized;
    }

    protected override void Flee()
    {
        base.Flee(); 

        if (!hasHitPlayer && DistanceToPlayer() <= hitRadius)
        {
            hasHitPlayer = true;
            Debug.Log("Buck hit the player! Stun for " + animalData.stunDuration + " s");
        }
    }
}