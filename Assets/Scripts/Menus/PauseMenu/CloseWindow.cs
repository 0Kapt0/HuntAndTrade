using UnityEngine;

public class CloseWindow : MonoBehaviour
{
    [SerializeField] GameObject windowToClose;

    public void OnClick()
    {
        if (windowToClose != null)
            Destroy(windowToClose);
    }
}
