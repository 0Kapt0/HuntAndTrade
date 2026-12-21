using System;
using UnityEngine;

public class WindowDisplay : MonoBehaviour
{
    [SerializeField] GameObject windowToDisplay;
    [SerializeField] bool doResume = false;

    public void Show()
    {
        //Debug.Log("WindowDisplay: Show");
        windowToDisplay.SetActive(true);
    }
    public void Hide()
    {
        //Debug.Log("WindowDisplay: Hide");
        windowToDisplay.SetActive(false);
        if (doResume)
        {
            PauseManager.Instance.Resume();
        }
    }
}
