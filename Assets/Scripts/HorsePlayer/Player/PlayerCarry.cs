using UnityEngine;

public class PlayerCarry : MonoBehaviour
{
    public Transform carryPoint;

    public AnimalBase Carried;
    public bool HasCarried => Carried != null;

    public void Carry(AnimalBase animal)
    {
        Carried = animal;

        animal.SetVisible(true);
        animal.SetPhysicsEnabled(false);
        animal.AttachTo(carryPoint);
    }

    public AnimalBase Release()
    {
        AnimalBase animal = Carried;
        Carried = null;
        return animal;
    }

    public void Sell()
    {
        Object.Destroy(Carried.gameObject);
        Carried = null;
    }

    public void Drop()
    {
        AnimalBase animal = Release();
        animal.Detach();

        Vector3 pos = carryPoint.position;
        if (Physics.Raycast(pos, Vector3.down, out RaycastHit ground, 3f))
        {
            pos = ground.point;
        }
        animal.transform.position = pos;
        animal.transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

        animal.SetPhysicsEnabled(true);
    }
}