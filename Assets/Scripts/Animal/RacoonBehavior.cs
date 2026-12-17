using UnityEngine;

public class Raccoon : AnimalBase
{
    [SerializeField] private float searchRadius = 25f;        
    [SerializeField] private float hideOffset = 1.5f;        
    [SerializeField] private float fallbackRunDistance = 8f;  

    private Vector3 hideTarget;
    private bool hasHideTarget;

    protected override Vector3 ChooseDirection()
    {
        Transform rock = FindNearestWithTag("Rock", searchRadius);
        if (rock == null)
        {
            hasHideTarget = false;
            return base.ChooseDirection();      
        }

       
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
        
        if (!hasHideTarget)
        {
            base.Flee();
            if (Vector3.Distance(transform.position, moveStartPosition) >= fallbackRunDistance)
            {
                currentState = AnimalState.Stopped;
            }
            return;
        }

        
        transform.position = Vector3.MoveTowards(
            transform.position, hideTarget, animalData.runSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, hideTarget) < 0.05f)
        {
            currentState = AnimalState.Stopped;
            Debug.Log("Raccoon is hiding.");
        }
    }

    
    protected override Vector3 GetRoamCenter()
    {
        Transform rock = FindNearestWithTag("Rock", searchRadius);
        return rock != null ? rock.position : base.GetRoamCenter();
    }
}