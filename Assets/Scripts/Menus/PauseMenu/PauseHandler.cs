using UnityEngine;

public class PauseHandler : MonoBehaviour
{
    [SerializeField] GameObject Settings;
    [SerializeField] GameObject Controls;

    private void Awake()
    {
        Settings.SetActive(false);
        Controls.SetActive(false);
    }
    private void OnEnable()
    {
        Settings.SetActive(false);
        Controls.SetActive(false);
    }
}
