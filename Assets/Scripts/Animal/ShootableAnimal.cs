using UnityEngine;

[RequireComponent(typeof(AnimalBase))]
public class ShootableAnimal : ShootableThing
{
    private AnimalBase animal;

    void Awake()
    {
        animal = GetComponent<AnimalBase>();
    }

    protected override void Die()
    {
        animal.Hit();
    }
}