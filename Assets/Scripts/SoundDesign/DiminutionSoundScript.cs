
using UnityEngine;
using UnityEngine.Audio;

public class DiminutionSoundScript : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private float volumeInside = -12f;
    [SerializeField] private float cutoffInside = 500f;

    [Header("Transition")]
    [SerializeField] private float transitionSpeed = 2f;

    private bool isInside;

    private float currentVolume = 0f;
    private float currentCutoff = 22000f;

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

        currentVolume = Mathf.MoveTowards(
            currentVolume,
            targetVolume,
            transitionSpeed * 10f * Time.deltaTime
        );

        currentCutoff = Mathf.MoveTowards(
            currentCutoff,
            targetCutoff,
            transitionSpeed * 10000f * Time.deltaTime
        );

        SoundsManagerScript.instance.audioMixer.SetFloat("Ambience_Volume", currentVolume);
        SoundsManagerScript.instance.audioMixer.SetFloat("CutoffAmbience", currentCutoff);
    }
}
