using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] private InteractableData.AnimalName animalName = InteractableData.AnimalName.None;
    [SerializeField] private UnityEvent onInteract;

    private void Awake()
    {
        if (animalName == InteractableData.AnimalName.None)
        {
            Debug.LogError($"Erreur: aucun nom d'animal saisi pour le pop up de commande de l'HUD. Erreur déclenchée par {gameObject.name}", this);
        }
    }

    public virtual bool CanInteract(PlayerInteractor player) => !player.Carry.HasCarried;

    public virtual string GetPrompt(PlayerInteractor player) => InteractableData.ApplyText(animalName);

    public virtual void Interact(PlayerInteractor player)
    {
        onInteract?.Invoke();
    }
}