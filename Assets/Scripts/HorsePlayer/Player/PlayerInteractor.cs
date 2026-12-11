using UnityEngine;
using TMPro;

[RequireComponent(typeof(PlayerCarry))]
public class PlayerInteractor : MonoBehaviour
{
    public Camera cam;
    public float interactRange = 3f;
    public LayerMask interactMask = ~0;
    public TMP_Text promptText;

    public PlayerCarry Carry { get; private set; }

    private Controls controls;
    private IInteractable current;

    void Awake()
    {
        Carry = GetComponent<PlayerCarry>();
        controls = new Controls();
    }

    void OnEnable() => controls.Player.Enable();
    void OnDisable() => controls.Player.Disable();
    void OnDestroy() => controls.Dispose();

    void Update()
    {
        current = FindInteractable();

        if (controls.Player.Interact.WasPressedThisFrame() && current != null)
        {
            current.Interact(this);
        }

        if (controls.Player.Drop.WasPressedThisFrame() && Carry.HasCarried)
        {
            Carry.Drop();
        }
    }

    IInteractable FindInteractable()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, interactRange, interactMask))
            return null;

        IInteractable target = hit.collider.GetComponentInParent<IInteractable>();
        if (target == null || !target.CanInteract(this)) return null;
        return target;
    }

    void UpdatePrompt()
    {
        if (promptText == null) return;
        promptText.text = current != null ? current.GetPrompt(this) : "";
    }
}