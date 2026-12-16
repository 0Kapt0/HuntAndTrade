using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private InteractableData.AnimalName animalName = InteractableData.AnimalName.None;

    private void Awake()
    {
        if (animalName == InteractableData.AnimalName.None)
        {
            Debug.LogError($"Erreur: aucun nom d'animal saisi pour le pop up de commande de l'HUD. Erreur déclenchée par {gameObject.name}", this);
        }
    }

    public void ShowAction()
    {
        if (HUD.Instance != null)
        {
            HUD.Instance.SetAction(InteractableData.ApplyText(animalName));
        }
    }

    public void HideAction()
    {
        if (HUD.Instance != null)
        {
            HUD.Instance.SetAction("");
        }
    }
}