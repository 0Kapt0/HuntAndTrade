using UnityEngine;
using UnityEngine.EventSystems;

public class SettingsButtonFix : MonoBehaviour
{
    public void OnClick()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }
}
