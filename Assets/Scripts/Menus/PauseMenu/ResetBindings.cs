using UnityEngine;
using UnityEngine.InputSystem;

public class ResetBindings : MonoBehaviour
{
    [SerializeField] InputActionAsset inputAsset;

    public void OnClick()
    {
        KeyBindingStorage.ResetToDefault(inputAsset);
    }
}


