using UnityEngine;

[DefaultExecutionOrder(400)]
public class PlayerFootsteps : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;

    [Header("Settings")]
    [SerializeField] private float stepDistance = 1.5f;
    [SerializeField] private float minimumSpeed = 0.1f;

    private float distanceSinceLastStep;
    private AudioSource source;

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = SoundsManagerScript.instance.SFXGroup;

        FootStepsManager.instance.InitFootsteps("Footsteps/");
        FootStepsManager.instance.InitAudioSource(source);
    }
    private void Update()
    {
        UpdateFootsteps();
    }

    private void UpdateFootsteps()
    {
        float speed = playerController.HorizontalSpeed;

        if (playerController.IsMounted || speed < minimumSpeed)
        {
            distanceSinceLastStep = 0f;
            return;
        }

        distanceSinceLastStep += speed * Time.deltaTime;

        if (distanceSinceLastStep >= stepDistance)
        {
            distanceSinceLastStep -= stepDistance;
            FootStepsManager.instance.SurfaceDetection(transform.position, source);
        }
    }
}