using UnityEngine;

public class SettingsDisplay : MonoBehaviour
{
    [SerializeField] GameObject settingsMenu;

    public void Show()
    {
        settingsMenu.SetActive(true);
    }
    public void Hide()
    {
        settingsMenu.SetActive(false);
    }
}
