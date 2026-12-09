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

    private float alertTimer;               // seconds spent in the Alert state
    private Vector3 moveStartPosition;      
    protected Vector3 fleeDirection;        // direction chosen once, when the run begins

    void Start()
    {

    }

    void Update()
    {
        // IDLE: waiting for the player to come close
        if (currentState == AnimalState.Idle)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (distanceToPlayer <= animalData.triggerDistance)
            {
                currentState = AnimalState.Alert;
                alertTimer = 0f;
                Debug.Log(animalData.animalName + " is now alert!");
            }
        }

        // ALERT: reaction time countdown
        if (currentState == AnimalState.Alert)
        {
            alertTimer += Time.deltaTime;
            if (alertTimer >= animalData.reactionTime)
            {
                Vector3 away = transform.position - player.position;
                away.y = 0f;
                fleeDirection = away.normalized;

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

    // Default movement: run straight. Children can replace it with "override".
    protected virtual void Flee()
    {
        transform.position += fleeDirection * animalData.runSpeed * Time.deltaTime;
    }

    // The rifle script calls this when a shot hits the animal.
    public void Hit()
    {
        if (currentState == AnimalState.Down) return; // already down, ignore

        currentState = AnimalState.Down;
        Debug.Log(animalData.animalName + " is down!");
    }

    // The player script calls this when pressing E within 2 m of a downed animal.
    public void Collect()
    {
        if (currentState != AnimalState.Down) return; // only a downed animal can be collected

        Debug.Log(animalData.animalName + " collected!");
        Destroy(gameObject);
    }
}