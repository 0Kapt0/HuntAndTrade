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
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (currentState == AnimalState.Idle)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (distanceToPlayer <= animalData.triggerDistance)
            {
                currentState = AnimalState.Alert;
                Debug.Log(animalData.animalName + " is now alert!");
            }
        }
    }
}
