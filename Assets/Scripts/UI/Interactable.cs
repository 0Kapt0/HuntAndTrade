using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private string actionText;
    
    public void ShowAction()
    {
        if (HUD.Instance != null)
            HUD.Instance.SetAction(actionText);
    }

    public void HideAction()
    {
        if (HUD.Instance != null)
            HUD.Instance.SetAction("");
    }
}