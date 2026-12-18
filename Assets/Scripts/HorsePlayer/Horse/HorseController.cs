using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HorseController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float maxForwardSpeed = 6f;
    [SerializeField] private float maxReverseSpeed = 2f;
    [SerializeField] private float walksSpeed = 2f;
    [SerializeField] private float accelerationDuration = 1.5f;
    [SerializeField] private float coastDuration = 1f;
    [SerializeField] private float brakeDeceleration = 8f;

    [Header("Steering")]
    [SerializeField] private float slowTurnSpeed = 120f;
    [SerializeField] private float fastTurnSpeed = 45f;

    [SerializeField] private Animator horseAnimator;
    private Controls controls;
    private Rigidbody body;

    private Vector2 moveInput;
    private float currentSpeed;
    private float stunRemaining;

    public float CurrentSpeed => currentSpeed;
    public float SpeedRatio => Mathf.Abs(currentSpeed) / maxForwardSpeed;
    public bool IsStopped => Mathf.Approximately(currentSpeed, 0f);
    public bool IsStunned => stunRemaining > 0f;

    private void Awake()
    {
        controls = new Controls();
        body = GetComponent<Rigidbody>();

        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
        moveInput = Vector2.zero;
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        UpdateStunTimer();
        horseAnimator.SetFloat("Speed", currentSpeed);
        ReadInput();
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

    private void UpdateStunTimer()
    {
        stunRemaining = Mathf.Max(0f, stunRemaining - Time.deltaTime);
    }

    private void ReadInput()
    {
        moveInput = IsStunned ? Vector2.zero : controls.Player.Move.ReadValue<Vector2>();
    }

    private void UpdateSpeed()
    {
        float acceleration = maxForwardSpeed / accelerationDuration;
        float coastDeceleration = maxForwardSpeed / coastDuration;
        float reverseAcceleration = maxReverseSpeed / accelerationDuration;
        float step = Time.fixedDeltaTime;

        if (controls.Player.Sprint.IsPressed())
        {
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
        else
        {
            if (moveInput.y > 0.1f)
            {
                float rate = currentSpeed < 0f ? brakeDeceleration : acceleration;
                currentSpeed = Mathf.MoveTowards(currentSpeed, walksSpeed, rate * step);
            }
            else if (moveInput.y < -0.1f)
            {
                float rate = currentSpeed > 0f ? brakeDeceleration : reverseAcceleration;
                currentSpeed = Mathf.MoveTowards(currentSpeed, -walksSpeed, rate * step);
            }
            else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, coastDeceleration * step);
            }
        }

    }

    private void ApplySteering()
    {
        float turnSpeed = Mathf.Lerp(slowTurnSpeed, fastTurnSpeed, SpeedRatio);
        float turnAngle = moveInput.x * turnSpeed * Time.fixedDeltaTime;

        body.MoveRotation(body.rotation * Quaternion.Euler(0f, turnAngle, 0f));
    }

    private void ApplyVelocity()
    {
        Vector3 forwardVelocity = transform.forward * currentSpeed;
        body.linearVelocity = new Vector3(forwardVelocity.x, body.linearVelocity.y, forwardVelocity.z);
    }

    public void StopImmediately()
    {
        currentSpeed = 0f;
        moveInput = Vector2.zero;
        horseAnimator.SetFloat("Speed", 0f);

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }
}