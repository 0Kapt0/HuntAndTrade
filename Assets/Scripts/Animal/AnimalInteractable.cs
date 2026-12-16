using UnityEngine;

[RequireComponent(typeof(AnimalBase))]
public class AnimalInteractable : MonoBehaviour, IInteractable
{
    private AnimalBase animal;
    [SerializeField] private InteractableData.AnimalName animalName = InteractableData.AnimalName.None;
    void Awake() => animal = GetComponent<AnimalBase>();

    public bool CanInteract(PlayerInteractor player) => animal.CanBeCollected && !player.Carry.HasCarried;
    public string GetPrompt(PlayerInteractor player) => InteractableData.ApplyText(animalName);
    public void Interact(PlayerInteractor player) => player.Carry.Carry(animal);
}