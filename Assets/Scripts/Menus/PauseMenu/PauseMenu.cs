using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    public void OnResumeClicked()
    {
        PauseManager.Instance.Resume();
    }

    public void OnRestartClicked()
    {
        PauseManager.Instance.Restart();
    }

    public void OnMainMenuClicked()
    {
        PauseManager.Instance.LoadMainMenu();
    }
}