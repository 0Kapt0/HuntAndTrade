using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    [Header("Sway")]
    [SerializeField] private float swayMultiplier = 1.5f;
    [SerializeField] private float maxSwayAngle = 8f;
    [SerializeField] private float rollMultiplier = 0.5f;
    [SerializeField] private float smoothing = 8f;

    private Quaternion initialRotation;

    private void Awake()
    {
        initialRotation = transform.localRotation;
    }

    private void LateUpdate()
    {
        Vector2 look = player.LookInput;

        float yaw = Mathf.Clamp(-look.x * swayMultiplier, -maxSwayAngle, maxSwayAngle);
        float pitch = Mathf.Clamp(look.y * swayMultiplier, -maxSwayAngle, maxSwayAngle);
        float roll = Mathf.Clamp(look.x * swayMultiplier * rollMultiplier, -maxSwayAngle, maxSwayAngle);

        Quaternion target = initialRotation * Quaternion.Euler(pitch, yaw, roll);

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            target,
            1f - Mathf.Exp(-smoothing * Time.deltaTime));
    }
}