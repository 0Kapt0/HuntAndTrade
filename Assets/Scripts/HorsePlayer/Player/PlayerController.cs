using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float sprintSpeed = 5.5f;
    [SerializeField] private float crouchSpeed = 1.5f;
    [SerializeField] private float sprintMinimumForwardInput = 0.1f;

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1.2f;
    [SerializeField] private float crouchTransitionSpeed = 4f;
    [SerializeField] private Transform modelTransform;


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
    private CapsuleCollider capsule;
    private Transform cameraTransform;

    private Vector2 moveInput;
    private float pitch;
    private float headbobTimer;
    private float cameraBaseHeight;
    private float stunRemaining;

    private float standingHeight;
    private Vector3 standingCenter;
    private Vector3 modelBasePosition;

    private bool isMounted;
    private float mountedYaw;
    private float mountedSpeedRatio;

    public bool IsStunned => stunRemaining > 0f;
    public bool IsMounted => isMounted;
    public bool IsCrouching { get; private set; }
    public bool IsSprinting { get; private set; }
    public float HorizontalSpeed => new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z).magnitude;

    public Vector2 LookInput { get; private set; }

    private float CrouchDrop => standingHeight - capsule.height;

    private void Awake()
    {
        controls = new Controls();
        KeyBindingStorage.Load(controls.asset);
        InteractableData.Initialize(controls.asset);
        body = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        cameraTransform = GetComponentInChildren<Camera>(true).transform;

        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        cameraBaseHeight = cameraTransform.localPosition.y;
        standingHeight = capsule.height;
        standingCenter = capsule.center;
        modelBasePosition = modelTransform.localPosition;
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
        UpdateCrouch();
        UpdateSprint();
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
        IsCrouching = false;
        IsSprinting = false;
        ApplyStanceHeight(standingHeight);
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

    private void UpdateCrouch()
    {
        if (isMounted)
        {
            return;
        }

        bool wantsToCrouch = controls.Player.Crouch.IsPressed();
        IsCrouching = wantsToCrouch || (IsCrouching && IsCeilingBlocked());

        float targetHeight = IsCrouching ? crouchHeight : standingHeight;
        float height = Mathf.MoveTowards(capsule.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
        ApplyStanceHeight(height);
    }

    private void ApplyStanceHeight(float height)
    {
        capsule.height = height;
        capsule.center = standingCenter + Vector3.down * (CrouchDrop * 0.5f);
        modelTransform.localPosition = modelBasePosition + Vector3.down * CrouchDrop;
    }

    private bool IsCeilingBlocked()
    {
        float radius = capsule.radius * 0.95f;
        Vector3 feetPosition = transform.TransformPoint(standingCenter + Vector3.down * (standingHeight * 0.5f));
        Vector3 bottomSphere = feetPosition + Vector3.up * (crouchHeight - radius);
        Vector3 topSphere = feetPosition + Vector3.up * (standingHeight - radius);

        Collider[] overlaps = Physics.OverlapCapsule(bottomSphere, topSphere, radius, Physics.AllLayers, QueryTriggerInteraction.Ignore);

        return overlaps.Any(overlap => !overlap.transform.IsChildOf(transform));
    }

    private void UpdateSprint()
    {
        IsSprinting = controls.Player.Sprint.IsPressed()
            && !IsCrouching
            && moveInput.y > sprintMinimumForwardInput;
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
            bool isWalking = HorizontalSpeed > headbobMinimumSpeed;
            offset = isWalking ? ComputeWalkHeadbob() : ComputeIdleHeadBob();
        }

        cameraTransform.localPosition = new Vector3(0f, cameraBaseHeight - CrouchDrop + offset, 0f);
    }

    private float ComputeWalkHeadbob()
    {
        float cadence = HorizontalSpeed / walkSpeed;
        headbobTimer = (headbobTimer + Time.deltaTime * cadence) % headbobDuration;

        return headbobCurve.Evaluate(headbobTimer / headbobDuration) * headbobAmplitude;
    }

    private float ComputeIdleHeadBob()
    {
        bool isIdle = HorizontalSpeed < headbobMinimumSpeedIdle;

        headbobTimer = isIdle ? (headbobTimer + Time.deltaTime) % headbobDurationIdle : 0f;

        return isIdle ? headbobCurveIdle.Evaluate(headbobTimer / headbobDurationIdle) * headbobAmplitudeIdle : 0f;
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

        Vector3 targetVelocity = direction * CurrentMoveSpeed();
        body.linearVelocity = new Vector3(targetVelocity.x, body.linearVelocity.y, targetVelocity.z);

        UpdateAnimator(targetVelocity.magnitude);
    }

    private float CurrentMoveSpeed()
    {
        if (IsCrouching)
        {
            return crouchSpeed;
        }

        return IsSprinting ? sprintSpeed : walkSpeed;
    }

    private void UpdateAnimator(float speed)
    {
        animator.SetFloat("Speed", Mathf.Min(speed, walkSpeed));
        animator.SetFloat("MoveAnimationSpeed", IsSprinting ? sprintSpeed / walkSpeed : 1f);
    }

    public void ReloadBindings()
    {
        KeyBindingStorage.Load(controls.asset);
    }

    public void StopImmediately()
    {
        moveInput = Vector2.zero;
        IsSprinting = false;
        animator.SetFloat("Speed", 0f);

        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }
}