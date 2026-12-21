using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DodoEffect : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private Image blackImage;
    [SerializeField] private float duration = 4f;
    [SerializeField] private float blackDuration = 1f;

    [Header("Teleport")]
    [SerializeField] private MountController mountController;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Transform horseSpawnPoint;

    [Header("Pause")]
    [SerializeField] private List<MonoBehaviour> scriptsToPause = new List<MonoBehaviour>();

    [SerializeField] private Clock clock;
    public bool dodo = true;

    private readonly List<MonoBehaviour> pausedScripts = new List<MonoBehaviour>();
    private bool canStartDodo;

    private void OnEnable()
    {
        canStartDodo = false;
        SetAlpha(1f);
        StartCoroutine(InitialFade());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        ResumeScripts();
    }

    private void Start()
    {
        AddClockToPause();
    }

    private void AddClockToPause()
    {
        Clock clock = FindAnyObjectByType<Clock>(FindObjectsInactive.Include);

        if (clock == null)
        {
            Debug.LogWarning("Clock introuvable dans la scène");
            return;
        }

        scriptsToPause.Add(clock);
    }

    public void StartDodoEffect()
    {
        if (!canStartDodo)
        {
            return;
        }

        canStartDodo = false;
        StartCoroutine(DodoCycle());
    }

    private IEnumerator InitialFade()
    {
        yield return Fade(0f);
        canStartDodo = true;
    }

    private IEnumerator DodoCycle()
    {
        PauseScripts();
        mountController.StopMovement();

        yield return Fade(1f);

        mountController.TeleportToSpawn(playerSpawnPoint, horseSpawnPoint);
        yield return new WaitForSeconds(blackDuration);

        yield return Fade(0f);

        ResumeScripts();
        dodo = true;
        canStartDodo = true;
    }

    private void PauseScripts()
    {
        foreach (MonoBehaviour script in scriptsToPause)
        {
            if (script != null && script.enabled)
            {
                script.enabled = false;
                pausedScripts.Add(script);
            }
        }
    }

    private void ResumeScripts()
    {
        foreach (MonoBehaviour script in pausedScripts)
        {
            if (script != null)
            {
                script.enabled = true;
            }
        }

        clock.endOfDay = false;
        Debug.Log(clock.endOfDay);
        pausedScripts.Clear();
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = blackImage.color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            SetAlpha(Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration));
            SoundsManagerScript.instance.SetMasterVolume(Mathf.Lerp(0, SoundsManagerScript.instance.currentAudioMixerValue, elapsed / duration));
            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    private void SetAlpha(float alpha)
    {
        Color color = blackImage.color;
        color.a = alpha;
        blackImage.color = color;
    }
}