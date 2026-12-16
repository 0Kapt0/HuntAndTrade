using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LoadKeys : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] InputActionAsset inputAsset;
    [SerializeField] TMP_Text textReload;
    [SerializeField] TMP_Text textDrawHolster;
    public void LoadKey()
    {
        if (playerController != null)
        {
            playerController.ReloadBindings();
        }

        if (textReload == null)
        {
            textReload = FindText("key2");
        }
        if (textDrawHolster == null)
        {
            textDrawHolster = FindText("key1");
        }

        RefreshKey(textReload);
        RefreshKey(textDrawHolster);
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
