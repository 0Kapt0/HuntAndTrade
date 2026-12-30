using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class SoundsManagerScript : MonoBehaviour
{
    static public SoundsManagerScript instance;

    [Header("Mixer")]
    public AudioMixer audioMixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup SFXGroup;
    public AudioMixerGroup ambienceGroup;
    [HideInInspector] public AudioSource globalSource;
    [HideInInspector] public float currentAudioMixerValue;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        globalSource = gameObject.AddComponent<AudioSource>();
        globalSource.outputAudioMixerGroup = SFXGroup;

        currentAudioMixerValue = 1;

        StartCoroutine(PreloadAllSounds());
    }

    public void PlayMusic(AudioSource source, AudioClip clip, bool isLooping = true)
    {
        source.clip = clip;
        source.loop = isLooping;
        source.Play();
    }

    public void PlayAmbience(AudioSource source, AudioClip clip, bool isLooping = true)
    {
        source.clip = clip;
        source.loop = isLooping;
        source.Play();
    }

    public void PlaySFX(AudioSource source, AudioClip clip)
    {
        if (source == null) return;
        source.PlayOneShot(clip);
    }

    public void StopAllSounds()
    {
        AudioSource[] sources = GetComponentsInChildren<AudioSource>(true);

        foreach (AudioSource source in sources)
        {
            source.Stop();
        }
    }

    // Pour ton super menu romain (touche pas a ceux au dessus c'est pour les AudioClips seuls genre leur réglages de base).
    public void SetMasterVolume(float level)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(level, 0.0001f)) * 20); // calcul qui permet de convertir une valeur Slider en décibels (car le volume est en decibel sur Unity)
    }

    public void SetSFXVolume(float level)
    {
        audioMixer.SetFloat("SFX_Volume", Mathf.Log10(Mathf.Max(level, 0.0001f)) * 20);
    }

    public void SetMusicsVolume(float level)
    {
        audioMixer.SetFloat("Musics_Volume", Mathf.Log10(Mathf.Max(level, 0.0001f)) * 20);
    }

    public void SetAmbienceVolume(float level)
    {
        audioMixer.SetFloat("Ambience_Volume", Mathf.Log10(Mathf.Max(level, 0.0001f)) * 20);
    }

    public float GetMasterVolume()
    {
        audioMixer.GetFloat("MasterVolume", out float volume);
        return Mathf.Pow(10, volume / 20f) * 100f;
    }

    public float GetSFXVolume()
    {
        audioMixer.GetFloat("SFX_Volume", out float volume);
        return Mathf.Pow(10, volume / 20f) * 100f;
    }

    public float GetMusicsVolume()
    {
        audioMixer.GetFloat("Musics_Volume", out float volume);
        return Mathf.Pow(10, volume / 20f) * 100f;
    }

    public float GetAmbienceVolume()
    {
        audioMixer.GetFloat("Ambience_Volume", out float volume);
        return Mathf.Pow(10, volume / 20f) * 100f;
    }

    private IEnumerator PreloadAllSounds()
    {
        AudioClip[] allClips = Resources.LoadAll<AudioClip>("");

        // Demande le chargement de tous les sons
        foreach (AudioClip clip in allClips)
        {
            clip.LoadAudioData();
        }

        // Attend que tous les sons soient chargés
        bool allLoaded = false;

        while (!allLoaded)
        {
            allLoaded = true;

            foreach (AudioClip clip in allClips)
            {
                if (clip.loadState == AudioDataLoadState.Loading ||
                    clip.loadState == AudioDataLoadState.Unloaded)
                {
                    allLoaded = false;
                    break;
                }
            }

            yield return null;
        }

        Debug.Log($"Préchargement terminé : {allClips.Length} sons.");
    }
}