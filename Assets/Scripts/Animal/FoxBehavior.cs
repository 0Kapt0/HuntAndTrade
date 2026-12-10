using UnityEngine;

public class Fox : AnimalBase
{
    public bool dartRight = true;       // which side the fox darts to (preset path)
    public float turnAngle = 90f;       // the sharp turn, in degrees
    private bool hasTurned;             // the path has only one turn

    // Dart SIDEWAYS: perpendicular to the line between the player and the fox.
    protected override Vector3 ChooseDirection()
    {
        Vector3 away = transform.position - player.position;
        away.y = 0f;

        Vector3 side = Vector3.Cross(Vector3.up, away).normalized;
        return dartRight ? side : -side;
    }

    protected override void Flee()
    {
        base.Flee(); // the normal straight run

        float distanceRun = Vector3.Distance(transform.position, moveStartPosition);
        if (!hasTurned && distanceRun >= animalData.turnDistance)
        {
            hasTurned = true;
            fleeDirection = Quaternion.AngleAxis(turnAngle, Vector3.up) * fleeDirection;
            Debug.Log("Fox makes its sharp turn!");
        }
    }
}