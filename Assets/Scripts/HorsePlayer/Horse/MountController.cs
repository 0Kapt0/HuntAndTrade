using UnityEngine;

public class MountController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private HorseController horse;
    [SerializeField] private Transform saddlePoint;

    [Header("Settings")]
    [SerializeField] private bool startMounted = true;
    [SerializeField] private float mountDistance = 3f;
    [SerializeField] private float dismountSideDistance = 1.5f;
    [SerializeField] private float dismountHeightOffset = 0.2f;

    private Controls controls;
    private Rigidbody playerBody;
    public bool isMounted;
    private bool startFixPos = true;

    private void Awake()
    {
        controls = new Controls();
        KeyBindingStorage.Load(controls.asset);
        playerBody = player.GetComponent<Rigidbody>();

        Collider[] playerColliders = player.GetComponentsInChildren<Collider>(true);
        Collider[] horseColliders = horse.GetComponentsInChildren<Collider>(true);
        foreach (Collider p in playerColliders)
        {
            foreach (Collider h in horseColliders)
            {
                Physics.IgnoreCollision(p, h, true);
            }
        }
    }

    private void OnEnable()
    {
        KeyBindingStorage.Load(controls.asset);
        KeyBindingStorage.BindingsChanged += ReloadBindings;
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        KeyBindingStorage.BindingsChanged -= ReloadBindings;
        controls.Player.Disable();
    }

    private void Start()
    {
        startFixPos = true;
        SetMounted(startMounted);
    }

    private void Update()
    {
        HandleMountInput();

        if (isMounted)
        {
            player.SetMountedSpeedRatio(horse.SpeedRatio);
        }
    }

    private void LateUpdate()
    {
        if (isMounted)
        {
            player.transform.SetPositionAndRotation(saddlePoint.position, saddlePoint.rotation);
        }
    }

    private void HandleMountInput()
    {
        if (!controls.Player.MountDismount.WasPressedThisFrame())
        {
            return;
        }

        if (isMounted) TryDismount();
        else TryMount();
    }

    private void TryDismount()
    {
        if (!horse.IsStopped || horse.IsStunned)
        {
            return;
        }

        SetMounted(false);
    }

    private void TryMount()
    {
        startFixPos = false;
        if (player.IsStunned)
        {
            return;
        }

        float distance = Vector3.Distance(player.transform.position, horse.transform.position);
        if (distance > mountDistance)
        {
            return;
        }

        SetMounted(true);
    }

    private void SetMounted(bool mounted)
    {
        isMounted = mounted;
        horse.enabled = mounted;

        if (mounted)
        {
            playerBody.linearVelocity = Vector3.zero;
            playerBody.angularVelocity = Vector3.zero;
            playerBody.interpolation = RigidbodyInterpolation.None;
            playerBody.isKinematic = true;

            player.SetMounted(true);

            player.transform.SetPositionAndRotation(saddlePoint.position, saddlePoint.rotation);
        }
        else if (!startFixPos)
        {
            player.SetMounted(false);

            Vector3 position = horse.transform.position
                + horse.transform.right * dismountSideDistance
                + Vector3.up * dismountHeightOffset;
            player.transform.position = position;

            playerBody.isKinematic = false;
            playerBody.interpolation = RigidbodyInterpolation.Interpolate;
            playerBody.linearVelocity = Vector3.zero;
            Physics.SyncTransforms();
        }
    }

    public void StopMovement()
    {
        player.StopImmediately();
        horse.StopImmediately();
    }

    public void TeleportToSpawn(Transform playerSpawnPoint, Transform horseSpawnPoint)
    {
        TeleportBody(horse.GetComponent<Rigidbody>(), horseSpawnPoint);
        TeleportBody(playerBody, isMounted ? saddlePoint : playerSpawnPoint);
    }

    private void TeleportBody(Rigidbody targetBody, Transform destination)
    {
        RigidbodyInterpolation previousInterpolation = targetBody.interpolation;
        targetBody.interpolation = RigidbodyInterpolation.None;

        targetBody.position = destination.position;
        targetBody.rotation = destination.rotation;
        targetBody.transform.SetPositionAndRotation(destination.position, destination.rotation);
        Physics.SyncTransforms();

        targetBody.interpolation = previousInterpolation;
    }

    private void ReloadBindings()
    {
        KeyBindingStorage.Load(controls.asset);
    }
}