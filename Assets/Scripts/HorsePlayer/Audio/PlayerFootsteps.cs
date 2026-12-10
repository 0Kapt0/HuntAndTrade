using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private SoundData footstepSound;

    [Header("Settings")]
    [SerializeField] private float stepDistance = 1.5f;
    [SerializeField] private float minimumSpeed = 0.1f;

    private float distanceSinceLastStep;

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
            SoundManager.Play(footstepSound, transform.position);
        }
    }
}