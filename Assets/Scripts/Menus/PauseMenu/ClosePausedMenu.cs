using UnityEngine;

public class ClosePausedMenu : MonoBehaviour
{
    [SerializeField] GameObject pausedMenu;

    public void OnClick()
    {
        if (pausedMenu != null)
            Destroy(pausedMenu);
    }
}
