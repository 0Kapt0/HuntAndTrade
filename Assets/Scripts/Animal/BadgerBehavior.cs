using UnityEngine;

public class Badger : AnimalBase
{
    [SerializeField] private float searchRadius = 25f;     
    [SerializeField] private float rockStopDistance = 1.5f; 
    public float bluffDistance = 1f;

    private Transform rocks;    
    private bool bluffDone;

    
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
            return; 
        }

        // PHASE 2: turn toward the closest rock and go there
        if (rocks == null) rocks = FindNearestWithTag("Rock", searchRadius);
        if (rocks == null)
        {
            currentState = AnimalState.Stopped;    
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