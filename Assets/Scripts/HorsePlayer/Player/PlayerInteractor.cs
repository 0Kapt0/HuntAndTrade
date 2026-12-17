using UnityEngine;

[RequireComponent(typeof(PlayerCarry))]
public class PlayerInteractor : MonoBehaviour
{
    public Camera cam;
    public float interactRange = 3f;
    public LayerMask interactMask = ~0;
    [SerializeField] private MountController mountController;

    public PlayerCarry Carry { get; private set; }

    private Controls controls;
    private IInteractable current;

    void Awake()
    {
        Carry = GetComponent<PlayerCarry>();
        controls = new Controls();
        KeyBindingStorage.Load(controls.asset);
        InteractableData.Initialize(controls.asset);
        if (cam == null) cam = Camera.main;
    }

    void OnEnable() 
    {
        controls.Player.Enable();
        KeyBindingStorage.Load(controls.asset);
        KeyBindingStorage.BindingsChanged += ReloadBindings;
    } 

    void OnDisable()
    {
        KeyBindingStorage.BindingsChanged -= ReloadBindings;
        controls.Player.Disable();
        current = null;
        if (HUD.Instance != null) HUD.Instance.SetAction("");
    }

    void OnDestroy() => controls.Dispose();

    void Update()
    {
        if (mountController != null && mountController.isMounted)
        {
            current = null;
            UpdatePrompt();
            return;
        }

        current = FindInteractable();
        HandleInteractInput();
        HandleDropInput();
        UpdatePrompt();
    }

    void HandleInteractInput()
    {
        if (current != null && controls.Player.Interact.WasPressedThisFrame())
            current.Interact(this);
    }

    void HandleDropInput()
    {
        if (Carry.HasCarried && controls.Player.Drop.WasPressedThisFrame())
            Carry.Drop();
    }

    IInteractable FindInteractable()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, interactRange, interactMask,
                             QueryTriggerInteraction.Collide))
            return null;

        var targets = hit.collider.GetComponentsInParent<IInteractable>();
        foreach (var target in targets)
        {
            if (target.CanInteract(this))
                return target;
        }
        return null;
    }

    void UpdatePrompt()
    {
        if (HUD.Instance == null) return;
        HUD.Instance.SetAction(current != null ? current.GetPrompt(this) : "");
    }

    public void ReloadBindings()
    {
        KeyBindingStorage.Load(controls.asset);
    }
}