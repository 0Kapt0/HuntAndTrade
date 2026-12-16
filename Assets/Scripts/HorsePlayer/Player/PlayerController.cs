using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;

    [Header("Look")]
    [SerializeField] public static float lookSensitivity = 0.2f;
    [SerializeField] private float maxPitchAngle = 80f;
    [SerializeField] private float maxMountedYawAngle = 150f;

    [Header("Headbob parameters")]
    [SerializeField]
    private AnimationCurve headbobCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
    [SerializeField] private float headbobAmplitude = 0.05f;
    [SerializeField] private float headbobDuration = 0.5f;
    [SerializeField] private float headbobMinimumSpeed = 0.1f;

    [Header("Headbob Idle parameters")]
    [SerializeField]
    private AnimationCurve headbobCurveIdle = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
    [SerializeField] private float headbobAmplitudeIdle = 0.05f;
    [SerializeField] private float headbobDurationIdle = 0.5f;
    [SerializeField] private float headbobMinimumSpeedIdle = 0.1f;

    [Header("Headbob Horse")]
    [SerializeField]
    private AnimationCurve mountedHeadbobCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
    [SerializeField] private float mountedHeadbobAmplitude = 0.05f;
    [SerializeField] private float mountedHeadbobDuration = 0.5f;
    [SerializeField] private float mountedHeadbobMinSpeedRatio = 0.05f;

    [Header("Recoil")]
    [SerializeField] private float recoilAmount = 3f;
    [SerializeField] private float recoilSpeed = 10f;
    [SerializeField] private float returnSpeed = 5f;

    [SerializeField] private Animator animator;

    private float currentRecoil;
    private float targetRecoil;

    private Controls controls;
    private Rigidbody body;
    private Transform cameraTransform;

    private Vector2 moveInput;
    private float pitch;
    private float headbobTimer;
    private float cameraBaseHeight;
    private float stunRemaining;

    private bool isMounted;
    private float mountedYaw;
    private float mountedSpeedRatio;

    public bool IsStunned => stunRemaining > 0f;
    public bool IsMounted => isMounted;
    public float HorizontalSpeed => new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z).magnitude;

    public Vector2 LookInput { get; private set; }

    private void Awake()
    {
        controls = new Controls();
        KeyBindingStorage.Load(controls.asset);
        InteractableData.Initialize(controls.asset);
        body = GetComponent<Rigidbody>();
        cameraTransform = GetComponentInChildren<Camera>(true).transform;

        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        cameraBaseHeight = cameraTransform.localPosition.y;
    }

    private void OnEnable()
    {
        KeyBindingStorage.Load(controls.asset);
        KeyBindingStorage.BindingsChanged += ReloadBindings;

        controls.Player.Enable();
        LockCursor();
    }

    private void OnDisable()
    {
        KeyBindingStorage.BindingsChanged -= ReloadBindings;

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
        if (!isMounted)
        {
            ApplyMovement();
        }
    }

    public void Stun(float durationSeconds)
    {
        stunRemaining = durationSeconds;
        moveInput = Vector2.zero;
    }

    public void AddRecoil()
    {
        targetRecoil += recoilAmount;
    }

    public void SetMounted(bool mounted)
    {
        if (isMounted == mounted)
        {
            return;
        }

        if (!mounted)
        {
            float worldYaw = cameraTransform.eulerAngles.y;
            transform.rotation = Quaternion.Euler(0f, worldYaw, 0f);
        }

        isMounted = mounted;
        mountedYaw = 0f;
        mountedSpeedRatio = 0f;
        headbobTimer = 0f;
        moveInput = Vector2.zero;
    }

    public void SetMountedSpeedRatio(float ratio)
    {
        mountedSpeedRatio = ratio;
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
        moveInput = (IsStunned || isMounted) ? Vector2.zero : controls.Player.Move.ReadValue<Vector2>();
    }

    private void Crouching()
    {

    }

    private void UpdateLook()
    {
        Vector2 lookInput = controls.Player.Look.ReadValue<Vector2>();
        LookInput = lookInput * lookSensitivity;

        targetRecoil = Mathf.MoveTowards(targetRecoil, 0f, returnSpeed * Time.deltaTime);
        currentRecoil = Mathf.Lerp(currentRecoil, targetRecoil, 1f - Mathf.Exp(-recoilSpeed * Time.deltaTime));

        pitch -= lookInput.y * lookSensitivity;
        pitch = Mathf.Clamp(pitch, -maxPitchAngle, maxPitchAngle);

        if (isMounted)
        {
            mountedYaw += lookInput.x * lookSensitivity;
            mountedYaw = Mathf.Clamp(mountedYaw, -maxMountedYawAngle, maxMountedYawAngle);
        }
        else
        {
            body.MoveRotation(body.rotation * Quaternion.Euler(0f, lookInput.x * lookSensitivity, 0f));
        }

        float yaw = isMounted ? mountedYaw : 0f;

        cameraTransform.localRotation = Quaternion.Euler(pitch - currentRecoil, yaw, 0f);
    }

    private void UpdateHeadbob()
    {
        float offset;

        if (isMounted)
        {
            offset = ComputeMountedHeadbob();
        }
        else
        {
            Vector3 horizontalVelocity = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
            bool isWalking = horizontalVelocity.magnitude > headbobMinimumSpeed;
            offset = isWalking ? ComputeWalkHeadbob() : ComputeIdleHeadBob();
        }

        cameraTransform.localPosition = new Vector3(0f, cameraBaseHeight + offset, 0f);
    }

    private float ComputeWalkHeadbob()
    {
        Vector3 horizontalVelocity = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
        bool isWalking = horizontalVelocity.magnitude > headbobMinimumSpeed;

        headbobTimer = isWalking ? (headbobTimer + Time.deltaTime) % headbobDuration : 0f;

        return isWalking ? headbobCurveIdle.Evaluate(headbobTimer / headbobDuration) * headbobAmplitude : 0f;
    }

    private float ComputeIdleHeadBob()
    {
        Vector3 horizontalVelocity = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
        bool isWalking = horizontalVelocity.magnitude < headbobMinimumSpeedIdle;

        headbobTimer = !isWalking ? 0f : (headbobTimer + Time.deltaTime) % headbobDurationIdle;

        return !isWalking ?  0f : headbobCurveIdle.Evaluate(headbobTimer / headbobDurationIdle) * headbobAmplitudeIdle;
    }

    private float ComputeMountedHeadbob()
    {
        float speedRatio = mountedSpeedRatio;
        bool isMoving = speedRatio > mountedHeadbobMinSpeedRatio;

        headbobTimer = isMoving ? (headbobTimer + Time.deltaTime * (0.5f + speedRatio)) % mountedHeadbobDuration : 0f;

        return isMoving ? mountedHeadbobCurve.Evaluate(headbobTimer / mountedHeadbobDuration) * mountedHeadbobAmplitude * speedRatio : 0f;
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

        float speed = new Vector3(targetVelocity.x, 0f, targetVelocity.z).magnitude;
        animator.SetFloat("Speed", speed);
    }

    public void ReloadBindings()
    {
        KeyBindingStorage.Load(controls.asset);
    }
}