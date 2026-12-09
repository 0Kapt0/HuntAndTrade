using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;

    [Header("Look")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float maxPitchAngle = 80f;

    [Header("Headbob parameters")]
    [SerializeField]
    private AnimationCurve headbobCurve = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
    [SerializeField] private float headbobAmplitude = 0.05f;
    [SerializeField] private float headbobDuration = 0.5f;
    [SerializeField] private float headbobMinimumSpeed = 0.1f;

    private Controls controls;
    private Rigidbody body;

    private Vector2 moveInput;
    private float pitch;
    private float headbobTimer;
    private float cameraBaseHeight;
    private float stunRemaining;

    public bool IsStunned => stunRemaining > 0f;

    private void Awake()
    {
        controls = new Controls();

        body = GetComponent<Rigidbody>();

        if (cameraTransform == null)
        {
            cameraTransform = GetComponentInChildren<Camera>().transform;
        }

        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        cameraBaseHeight = cameraTransform.localPosition.y;
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        LockCursor();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        UpdateStunTimer();
        ReadInput();
        UpdateLook();
        UpdateHeadbob();
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    public void Stun(float durationSeconds)
    {
        stunRemaining = durationSeconds;
        moveInput = Vector2.zero;
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UpdateStunTimer()
    {
        stunRemaining = Mathf.Max(0f, stunRemaining - Time.deltaTime);
    }

    private void ReadInput()
    {
        moveInput = IsStunned ? Vector2.zero : controls.Player.Move.ReadValue<Vector2>();
    }

    private void UpdateLook()
    {
        Vector2 lookInput = controls.Player.Look.ReadValue<Vector2>();

        transform.Rotate(Vector3.up * lookInput.x * lookSensitivity);

        pitch -= lookInput.y * lookSensitivity;
        pitch = Mathf.Clamp(pitch, -maxPitchAngle, maxPitchAngle);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void UpdateHeadbob()
    {
        Vector3 horizontalVelocity = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
        bool isWalking = horizontalVelocity.magnitude > headbobMinimumSpeed;

        headbobTimer = isWalking ? (headbobTimer + Time.deltaTime) % headbobDuration : 0f;

        float offset = isWalking ? headbobCurve.Evaluate(headbobTimer / headbobDuration) * headbobAmplitude : 0f;
        cameraTransform.localPosition = new Vector3(0f, cameraBaseHeight + offset, 0f);
    }

    private void ApplyMovement()
    {
        Vector3 direction = transform.forward * moveInput.y + transform.right * moveInput.x;

        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        Vector3 targetVelocity = direction * walkSpeed;
        body.linearVelocity = new Vector3(targetVelocity.x, body.linearVelocity.y, targetVelocity.z);
    }
}
