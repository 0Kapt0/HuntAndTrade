using TMPro;
using UnityEngine;

public class KeyTextHandler : MonoBehaviour
{
    public enum KeyType { Reload, DrawHolster }

    [SerializeField] private TMP_Text label;
    [SerializeField] private KeyType keyType = KeyType.Reload;

    private void Awake()
    {
        if (label == null)
        {
            label = GetComponent<TMP_Text>();
        }
    }
    private void Start()
    {
        Refresh();
    }

    private void OnEnable()
    {
        KeyBindingStorage.BindingsChanged += Refresh;
        Refresh();
    }
    private void OnDisable()
    {
        KeyBindingStorage.BindingsChanged -= Refresh;
    }

    public void Refresh()
    {
        if (label == null) return;

        InteractableData.SyncOverrides();
        string actionName = keyType == KeyType.Reload ? "Reload" : "DrawHolster";
        label.text = InteractableData.GetBindingDisplay(actionName);
    }
}