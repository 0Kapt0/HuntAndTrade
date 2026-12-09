using UnityEngine;

public class Coyote : AnimalBase
{
    // TEMPORARY: tick this box in the Inspector to test.
    // Later your teammate's rifle script will provide this information.
    public bool rifleDrawn;

    protected override bool CheckTrigger()
    {
        float distance = DistanceToPlayer();

        // Close trigger: reacts whatever the rifle is doing
        if (distance <= animalData.closeTriggerDistance)
        {
            reactionDelay = animalData.closeReactionTime;
            return true;
        }

        // Far trigger: only if the rifle is drawn
        if (distance <= animalData.triggerDistance && rifleDrawn)
        {
            reactionDelay = animalData.reactionTime;
            return true;
        }

        return false;
    }

    protected override void WhileAlert()
    {
        // If the player gets within 7 m during the countdown, use the earlier deadline
        if (DistanceToPlayer() <= animalData.closeTriggerDistance)
        {
            reactionDelay = Mathf.Min(reactionDelay, alertTimer + animalData.closeReactionTime);
        }
    }
}