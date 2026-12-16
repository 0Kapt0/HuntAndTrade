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

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public AudioSource InitAudioSource(AudioMixerGroup group)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = group;

        return source;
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
        source.PlayOneShot(clip);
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
}