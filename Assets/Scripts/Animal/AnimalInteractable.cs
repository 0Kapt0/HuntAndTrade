using UnityEngine;

[RequireComponent(typeof(AnimalBase))]
public class AnimalInteractable : MonoBehaviour, IInteractable
{
    private AnimalBase animal;

    void Awake() => animal = GetComponent<AnimalBase>();

    public bool CanInteract(PlayerInteractor player)
        => animal.CanBeCollected && !player.Carry.HasCarried;

    public string GetPrompt(PlayerInteractor player) => "Pick Up : E " + animal.animalData.animalName;

    public void Interact(PlayerInteractor player)
        => player.Carry.Carry(animal);
}