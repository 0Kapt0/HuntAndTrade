using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class FootstepSurface
{
    public string surfaceName;
    public AudioClip[] footsteps;
}

public class SoundsManagerScript : MonoBehaviour
{
    static public SoundsManagerScript instance;

    private Dictionary<string, AudioClip> musics_Dictionary;
    private Dictionary<string, AudioClip> sfx_Dictionary;
    private Dictionary<string, AudioClip> ambience_Dictionary;

    [SerializeField] private FootstepSurface[] footstepSurface;

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] public AudioSource audioSource_Music;
    [SerializeField] public AudioSource audioSource_SFX;
    [SerializeField] public AudioSource audioSource_Ambience;

    void Awake()
    {
        if (instance == null)
            instance = this;

        InitSounds();
    }

    private void InitSounds()
    {
        AddNewDictionnarySound("Musics", ref musics_Dictionary);
        AddNewDictionnarySound("SFX", ref sfx_Dictionary);
        AddNewDictionnarySound("Ambience", ref ambience_Dictionary);
    }

    private void AddNewDictionnarySound(string nameFolderInResources, ref Dictionary<string, AudioClip> dict)
    {
        AudioClip[] sounds = Resources.LoadAll<AudioClip>(nameFolderInResources);
        dict = new Dictionary<string, AudioClip>();
        SetDictionarySounds(sounds, ref dict);
    }

    private void SetDictionarySounds(AudioClip[] sounds, ref Dictionary<string, AudioClip> dict)
    {
        foreach (AudioClip sound in sounds)
        {
            dict.Add(sound.name, sound);
        }
    }

    public void PlayAmbience(AudioClip clip, bool isLooping = true)
    {
        audioSource_Ambience.clip = clip;
        audioSource_Ambience.loop = isLooping;
        audioSource_Ambience.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        audioSource_SFX.PlayOneShot(clip);
    }

    public void PlayFootsteps(FootstepSurface footstep)
    {
        int randSound = Random.Range(0, footstep.footsteps.Length); // comme ca on prend un pas aléatoire hehe

        audioSource_SFX.PlayOneShot(footstep.footsteps[randSound]);
    }

    public void PlayMusic(AudioClip clip, bool isLooping = true)
    {
        audioSource_Music.clip = clip;
        audioSource_Music.loop = isLooping;
        audioSource_Music.Play();
    }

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
