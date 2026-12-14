public interface IInteractable
{
    bool CanInteract(PlayerInteractor player);
    string GetPrompt(PlayerInteractor player);
    void Interact(PlayerInteractor player);
}