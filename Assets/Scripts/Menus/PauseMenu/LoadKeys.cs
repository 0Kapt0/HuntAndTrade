using UnityEngine;
using UnityEngine.InputSystem;

public class LoadKeys : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] InputActionAsset inputAsset;
    public void LoadKey()
    {
        if (playerController != null)
        {
            playerController.ReloadBindings();
        }
    }
}
