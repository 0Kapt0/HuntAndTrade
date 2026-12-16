using UnityEngine;

/// <summary>
/// Put this on the player. During a conversation it disables the movement / mouse-look
/// scripts and smoothly turns the player and the camera toward the NPC's head.
/// When the conversation ends, the original orientation is restored before the
/// scripts are re-enabled (so a mouse-look script does not snap back).
/// </summary>
public class PlayerDialogueLock : MonoBehaviour
{
    private enum Phase
    {
        Idle,
        Looking,   // Facing the NPC
        Returning  // Going back to the orientation the player had before the conversation
    }

    [Tooltip("Movement and mouse-look scripts. They are disabled during a conversation.")]
    [SerializeField] private Behaviour[] behavioursToDisable;

    [Tooltip("Optional. Its velocity is cleared when the lock starts so the player stops right away.")]
    [SerializeField] private Rigidbody body;

    [Tooltip("The player camera. Defaults to the main camera.")]
    [SerializeField] private Transform cameraTransform;

    [Tooltip("How fast the player turns toward the NPC (higher = faster).")]
    [SerializeField, Min(0.1f)] private float lookSpeed = 6f;

    private Phase phase = Phase.Idle;
    private Transform lookTarget;
    private bool[] wasEnabled;
    private Quaternion savedBodyRotation;
    private Quaternion savedCameraLocalRotation;

    public bool IsLocked => phase != Phase.Idle;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    /// <summary>Freezes the player and makes them look at the target (the NPC's head).</summary>
    public void Lock(Transform target)
    {
        if (target == null || cameraTransform == null) return;

        // Interacting again while still returning: keep the original saved orientation
        if (phase == Phase.Returning)
        {
            lookTarget = target;
            phase = Phase.Looking;
            return;
        }

        if (phase != Phase.Idle) return;

        lookTarget = target;
        savedBodyRotation = transform.rotation;
        savedCameraLocalRotation = cameraTransform.localRotation;

        SetBehavioursEnabled(false);
        StopBody();
        phase = Phase.Looking;
    }

    /// <summary>Gives the control back once the player has returned to their previous orientation.</summary>
    public void Unlock()
    {
        if (phase != Phase.Looking) return;

        lookTarget = null;
        phase = Phase.Returning;
    }

    // LateUpdate so we run after any script that still touches the camera
    private void LateUpdate()
    {
        if (phase == Phase.Idle) return;

        // Frame-rate independent smoothing
        float t = 1f - Mathf.Exp(-lookSpeed * Time.deltaTime);

        if (phase == Phase.Looking)
            LookAtTarget(t);
        else
            ReturnToSavedRotation(t);
    }

    private void LookAtTarget(float t)
    {
        // Body: turn horizontally only
        Vector3 flat = lookTarget.position - transform.position;
        flat.y = 0f;
        if (flat.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), t);

        // Camera: aim at the head (horizontal + vertical)
        Vector3 toHead = lookTarget.position - cameraTransform.position;
        if (toHead.sqrMagnitude > 0.0001f)
            cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, Quaternion.LookRotation(toHead), t);
    }

    private void ReturnToSavedRotation(float t)
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, savedBodyRotation, t);
        cameraTransform.localRotation = Quaternion.Slerp(cameraTransform.localRotation, savedCameraLocalRotation, t);

        bool bodyDone = Quaternion.Angle(transform.rotation, savedBodyRotation) < 0.5f;
        bool cameraDone = Quaternion.Angle(cameraTransform.localRotation, savedCameraLocalRotation) < 0.5f;
        if (!bodyDone || !cameraDone) return;

        // Snap to the exact saved values, then give the control back
        transform.rotation = savedBodyRotation;
        cameraTransform.localRotation = savedCameraLocalRotation;
        SetBehavioursEnabled(true);
        phase = Phase.Idle;
    }

    /// <summary>Disables the scripts, or re-enables only the ones that were enabled before.</summary>
    private void SetBehavioursEnabled(bool enable)
    {
        if (!enable)
        {
            wasEnabled = new bool[behavioursToDisable.Length];
            for (int i = 0; i < behavioursToDisable.Length; i++)
            {
                Behaviour b = behavioursToDisable[i];
                if (b == null) continue;

                wasEnabled[i] = b.enabled;
                b.enabled = false;
            }
        }
        else if (wasEnabled != null)
        {
            for (int i = 0; i < behavioursToDisable.Length; i++)
            {
                if (behavioursToDisable[i] != null && wasEnabled[i])
                    behavioursToDisable[i].enabled = true;
            }
        }
    }

    private void StopBody()
    {
        if (body == null) return;

#if UNITY_6000_0_OR_NEWER
        body.linearVelocity = Vector3.zero;
#else
        body.velocity = Vector3.zero;
#endif
        body.angularVelocity = Vector3.zero;
    }
}