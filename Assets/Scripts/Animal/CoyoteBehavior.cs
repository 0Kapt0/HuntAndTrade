using UnityEngine;

public class Coyote : AnimalBase
{
    protected override bool CheckTrigger()
    {
        float distance = DistanceToPlayer();

        // Proximity trigger: reacts whatever the rifle is doing
        if (distance <= AdjustForStance(animalData.closeTriggerDistance))
        {
            reactionDelay = animalData.closeReactionTime;
            return true;
        }

        // Rifle trigger: only if the rifle is drawn or rising
        if (RifleUp && distance <= GetTriggerDistance())
        {
            reactionDelay = animalData.reactionTime;
            return true;
        }

        return false;
    }

    protected override void WhileAlert()
    {
        // proximity crossed during the countdown: the earlier deadline wins
        if (DistanceToPlayer() <= AdjustForStance(animalData.closeTriggerDistance))
        {
            reactionDelay = Mathf.Min(reactionDelay, alertTimer + animalData.closeReactionTime);
        }
    }
}
