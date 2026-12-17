using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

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

        private static TMP_Text FindText(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);
        return obj != null ? obj.GetComponent<TMP_Text>() : null;
    }

    private static void RefreshKey(TMP_Text text)
    {
        if (text == null) return;

        KeyTextHandler handler = text.GetComponent<KeyTextHandler>();
        if (handler != null)
        {
            handler.Refresh();
        }
    }
}
