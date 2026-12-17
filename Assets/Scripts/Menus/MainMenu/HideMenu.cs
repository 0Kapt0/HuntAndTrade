using UnityEngine;

public class HideMenu : MonoBehaviour
{

    [SerializeField] private GameObject mainMenu;

    [SerializeField] private bool mustDisplay;

    public void OnClick()
    {
        Display(mustDisplay);
    }
    private void Display(bool mustDisplay)
    {
        if(mustDisplay)
        {
            mainMenu.SetActive(true);
            Debug.Log("MainMenu affiché");
        }
        else
        {
            mainMenu.SetActive(false);
            Debug.Log("MainMenu masqué");
        }
    }
}
