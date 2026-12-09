using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HorseController : MonoBehaviour
{
    [Header("Movement (GDD values)")]
    [SerializeField] private float maxForwardSpeed = 6f;
    [SerializeField] private float maxReverseSpeed = 2f;
    [SerializeField] private float accelerationDuration = 1.5f;
    [SerializeField] private float coastDuration = 1f;
    [SerializeField] private float brakeDeceleration = 8f;

    [Header("Steering (degrees per second)")]
    [SerializeField] private float slowTurnSpeed = 120f;
    [SerializeField] private float fastTurnSpeed = 45f;

    [Header("Look")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float maxPitchAngle = 80f;
    [SerializeField] private float maxYawAngle = 150f;

    [Header("Headbob parameters")]
    [SerializeField]
    private AnimationCurve headbobCurve = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
    [SerializeField] private float headbobAmplitude = 0.05f;
    [SerializeField] private float headbobDuration = 0.5f;

    private Controls controls;
    private Rigidbody body;

    private Vector2 moveInput;
    private float currentSpeed;
    private float lookYaw;
    private float lookPitch;
    private float headbobTimer;
    private float cameraBaseHeight;
    private float stunRemaining;

    public float CurrentSpeed => currentSpeed;
    public bool IsStopped => Mathf.Approximately(currentSpeed, 0f);
    public bool IsStunned => stunRemaining > 0f;

    private void Awake()
    {
        controls = new Controls();

        body = GetComponent<Rigidbody>();

        if (cameraTransform == null)
        {
            cameraTransform = GetComponentInChildren<Camera>(true).transform;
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
        UpdateSpeed();
        ApplySteering();
        ApplyVelocity();
    }

    public void Stun(float durationSeconds)
    {
        stunRemaining = durationSeconds;
        currentSpeed = 0f;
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

        lookYaw = Mathf.Clamp(lookYaw + lookInput.x * lookSensitivity, -maxYawAngle, maxYawAngle);
        lookPitch = Mathf.Clamp(lookPitch - lookInput.y * lookSensitivity, -maxPitchAngle, maxPitchAngle);

        cameraTransform.localRotation = Quaternion.Euler(lookPitch, lookYaw, 0f);
    }

    private void UpdateHeadbob()
    {
        float speedRatio = Mathf.Abs(currentSpeed) / maxForwardSpeed;
        bool isMoving = speedRatio > 0.05f;

        headbobTimer = isMoving ? (headbobTimer + Time.deltaTime * (0.5f + speedRatio)) % headbobDuration : 0f;

        float offset = isMoving ? headbobCurve.Evaluate(headbobTimer / headbobDuration) * headbobAmplitude * speedRatio : 0f;
        cameraTransform.localPosition = new Vector3(0f, cameraBaseHeight + offset, 0f);
    }

    private void UpdateSpeed()
    {
        float acceleration = maxForwardSpeed / accelerationDuration;
        float coastDeceleration = maxForwardSpeed / coastDuration;
        float reverseAcceleration = maxReverseSpeed / accelerationDuration;
        float step = Time.fixedDeltaTime;

        if (moveInput.y > 0.1f)
        {
            float rate = currentSpeed < 0f ? brakeDeceleration : acceleration;
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxForwardSpeed, rate * step);
        }
        else if (moveInput.y < -0.1f)
        {
            float rate = currentSpeed > 0f ? brakeDeceleration : reverseAcceleration;
            currentSpeed = Mathf.MoveTowards(currentSpeed, -maxReverseSpeed, rate * step);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, coastDeceleration * step);
        }
    }

    private void ApplySteering()
    {
        float speedRatio = Mathf.Abs(currentSpeed) / maxForwardSpeed;
        float turnSpeed = Mathf.Lerp(slowTurnSpeed, fastTurnSpeed, speedRatio);
        float turnAngle = moveInput.x * turnSpeed * Time.fixedDeltaTime;

        body.MoveRotation(body.rotation * Quaternion.Euler(0f, turnAngle, 0f));
    }

    private void ApplyVelocity()
    {
        Vector3 forwardVelocity = transform.forward * currentSpeed;
        body.linearVelocity = new Vector3(forwardVelocity.x, body.linearVelocity.y, forwardVelocity.z);
    }
}
