using UnityEngine;

public class MountController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject playerTransform;
    [SerializeField] private GameObject horseTransform;
    [SerializeField] private HorseController horse;
    [SerializeField] private GameObject horseCameraObject;

    [Header("Settings")]
    [SerializeField] private bool startMounted = true;
    [SerializeField] private float mountDistance = 3f;
    [SerializeField] private float dismountSideDistance = 1.5f;
    [SerializeField] private float dismountHeightOffset = 0.2f;

    private Controls controls;
    private Rigidbody playerBody;
    private bool isMounted;

    private void Awake()
    {
        controls = new Controls();
        playerBody = player.GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Start()
    {
        SetMounted(startMounted);
    }

    private void Update()
    {
        HandleMountInput();
        updatePlayerPos();
    }

    private void updatePlayerPos()
    {
        if (isMounted) 
        {
            playerTransform.transform.position = horseTransform.transform.position;
        }
    }

    private void HandleMountInput()
    {
        if (!controls.Player.MountDismount.WasPressedThisFrame())
        {
            return;
        }

        if (isMounted)
        {
            TryDismount();
        }
        else
        {
            TryMount();
        }
    }

    private void TryDismount()
    {
        if (!horse.IsStopped || horse.IsStunned)
        {
            return;
        }

        PlacePlayerBesideHorse();
        SetMounted(false);
    }

    private void TryMount()
    {
        if (player.IsStunned)
        {
            return;
        }

        float distanceToHorse = Vector3.Distance(player.transform.position, horse.transform.position);

        if (distanceToHorse > mountDistance)
        {
            return;
        }

        SetMounted(true);
    }

    private void PlacePlayerBesideHorse()
    {
        Vector3 position = horse.transform.position
            + horse.transform.right * dismountSideDistance
            + Vector3.up * dismountHeightOffset;

        Quaternion rotation = Quaternion.Euler(0f, horseCameraObject.transform.eulerAngles.y, 0f);

        player.transform.SetPositionAndRotation(position, rotation);
    }

    private void SetMounted(bool mounted)
    {
        isMounted = mounted;

        horse.enabled = mounted;
        horseCameraObject.SetActive(mounted);
        player.gameObject.SetActive(!mounted);

        if (!mounted)
        {
            playerBody.linearVelocity = Vector3.zero;
        }
    }
}