using UnityEngine;

public enum AnimalState
{
    Idle,
    Alert,
    Moving,
    Stopped,
    Down
}

public class AnimalBase : MonoBehaviour
{
    public AnimalState currentState = AnimalState.Idle;
    public AnimalData animalData;
    public Transform player;

    protected float alertTimer;             // seconds spent in the Alert state
    protected float reactionDelay;          // how long this animal waits before it runs
    protected Vector3 moveStartPosition;      // where the run began
    protected Vector3 fleeDirection;        // direction chosen once, when the run begins

    void Start()
    {

    }

    void Update()
    {
        // IDLE: waiting for a trigger
        if (currentState == AnimalState.Idle)
        {
            if (CheckTrigger())
            {
                currentState = AnimalState.Alert;
                alertTimer = 0f;
                Debug.Log(animalData.animalName + " is now alert!");
            }
        }

        // ALERT: reaction time countdown
        if (currentState == AnimalState.Alert)
        {
            WhileAlert();

            alertTimer += Time.deltaTime;
            if (alertTimer >= reactionDelay)
            {
                fleeDirection = ChooseDirection();

                moveStartPosition = transform.position;
                currentState = AnimalState.Moving;
                Debug.Log(animalData.animalName + " starts moving!");
            }
        }

        // MOVING: run, then stop once the run distance is covered
        if (currentState == AnimalState.Moving)
        {
            Flee();

            float distanceRun = Vector3.Distance(transform.position, moveStartPosition);
            if (distanceRun >= animalData.runDistance)
            {
                currentState = AnimalState.Stopped;
                Debug.Log(animalData.animalName + " has stopped.");
            }
        }
    }

    protected float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, player.position);
    }

    // Default trigger: the player is closer than triggerDistance.
    // Children can replace it with "override".
    protected virtual bool CheckTrigger()
    {
        if (DistanceToPlayer() <= animalData.triggerDistance)
        {
            reactionDelay = animalData.reactionTime;
            return true;
        }
        return false;
    }

    // Called every frame while Alert. Empty by default; children can use it.
    protected virtual void WhileAlert()
    {

    }

    // Default movement: run straight.
    protected virtual void Flee()
    {
        transform.position += fleeDirection * animalData.runSpeed * Time.deltaTime;
    }

    // Default: run away from the player, flat on the ground.
    protected virtual Vector3 ChooseDirection()
    {
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        return away.normalized;
    }

    public void Hit()
    {
        if (currentState == AnimalState.Down) return;

        currentState = AnimalState.Down;
        Debug.Log(animalData.animalName + " is down!");
    }

    public void Collect()
    {
        if (currentState != AnimalState.Down) return;

        Debug.Log(animalData.animalName + " collected!");
        Destroy(gameObject);
    }
}