using UnityEngine;

public class WindowDisplay : MonoBehaviour
{
    [SerializeField] GameObject windowToDisplay;

    public void Show()
    {
        Debug.Log("WindowDisplay: Show");
        windowToDisplay.SetActive(true);
    }
    public void Hide()
    {
        Debug.Log("WindowDisplay: Hide");
        windowToDisplay.SetActive(false);
        PauseManager.Instance.Resume();
    }
}
