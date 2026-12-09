using UnityEngine;

public class SettingsDisplay : MonoBehaviour
{
    [SerializeField] GameObject settingsMenu;

    public void Show()
    {
        Debug.Log("SettingsDisplay: Show");
        settingsMenu.SetActive(true);
    }
    public void Hide()
    {
        Debug.Log("SettingsDisplay: Hide");
        settingsMenu.SetActive(false);
    }
}
