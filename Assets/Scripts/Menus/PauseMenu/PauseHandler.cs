using UnityEngine;

public class PauseHandler : MonoBehaviour
{
    [SerializeField] GameObject Settings;
    [SerializeField] GameObject Controls;
    [SerializeField] GameObject TitleScreen;
    [SerializeField] bool isTitleScreen;

    private void Awake()
    {
        if (!isTitleScreen)
        {
            Settings.SetActive(true);
            Controls.SetActive(false);
        }
        else
        {
            Settings.SetActive(false);
            Controls.SetActive(false);
        }
    }
    private void OnEnable()
    {
        if (!isTitleScreen)
        {
            Settings.SetActive(false);
            Controls.SetActive(false);
        }
        else
        {
            Settings.SetActive(true);
            Controls.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if(isTitleScreen)
        {
            if(TitleScreen != null)
            {
                TitleScreen.SetActive(true);
                //Debug.Log("TitleScreen affiché");
            }
        }
    }
}
