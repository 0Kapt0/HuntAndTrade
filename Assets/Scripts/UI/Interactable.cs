using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string actionText;
    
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
