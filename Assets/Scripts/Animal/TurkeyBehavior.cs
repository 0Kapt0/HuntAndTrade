using UnityEngine;

public class Turkey : AnimalBase
{
    public float hopHeight = 0.5f;
    public int hopCount = 2;

    protected override void Flee()
    {
        base.Flee(); // the normal straight run

        // how far through the run are we? 0 at the start, 1 at the end
        Vector3 flat = transform.position - moveStartPosition;
        flat.y = 0f;
        float progress = Mathf.Clamp01(flat.magnitude / animalData.runDistance);

        // Sin goes up and down; Abs keeps it above the ground, so it makes bumps
        float height = Mathf.Abs(Mathf.Sin(progress * hopCount * Mathf.PI)) * hopHeight;

        Vector3 pos = transform.position;
        pos.y = moveStartPosition.y + height;
        transform.position = pos;
    }
}