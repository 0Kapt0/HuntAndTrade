using UnityEngine;

public class DiminutionSoundScript : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private float volumeInside = -12f;
    [SerializeField] private float cutoffInside = 500f;

    [Header("Transition")]
    [SerializeField] private float transitionSpeed = 2f;

    private bool isInside;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isInside = false;
    }

    private void Update()
    {
        float targetVolume = isInside ? volumeInside : 0f;
        float targetCutoff = isInside ? cutoffInside : 22000f;

        // Les paramètres seront progressivement modifiés ici.
    }
}
