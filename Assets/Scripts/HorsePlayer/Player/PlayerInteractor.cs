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
        UpdateCurrentInteractable();
        HandleInteractInput();
        HandleDropInput();
        UpdatePrompt();
    }

    void UpdateCurrentInteractable()
    {
        current = FindInteractable();
    }

    void HandleInteractInput()
    {
        bool interactPressed = controls.Player.Interact.WasPressedThisFrame();
        if (interactPressed && current != null)
        {
            current.Interact(this);
        }
    }

    void HandleDropInput()
    {
        bool dropPressed = controls.Player.Drop.WasPressedThisFrame();
        if (dropPressed && Carry.HasCarried)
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
        if (HUD.Instance == null) return;

        string promptMessage = current != null ? current.GetPrompt(this) : "";
        HUD.Instance.SetAction(promptMessage);
    }
}