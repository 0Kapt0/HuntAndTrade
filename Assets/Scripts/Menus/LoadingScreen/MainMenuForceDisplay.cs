using UnityEngine;

public class MainMenuForceDisplay : MonoBehaviour
{
    [SerializeField] GameObject MainMenu;

    private void Awake()
    {
        if(MainMenu != null)
            MainMenu.SetActive(true);
    }
}
