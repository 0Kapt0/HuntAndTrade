using UnityEngine;
using static Unity.VisualScripting.Member;

[CreateAssetMenu(fileName = "NewSoundData", menuName = "Scriptable Objects/Sound Data")]
public class SoundData : ScriptableObject
{
    [Header("Clips")]
    [SerializeField] private AudioClip[] clips;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField, Range(0f, 0.5f)] private float volumeVariation = 0.05f;

    [Header("Pitch")]
    [SerializeField] private float pitch = 1f;
    [SerializeField, Range(0f, 0.5f)] private float pitchVariation = 0.05f;

    [Header("Spatial")]
    [SerializeField, Range(0f, 1f)] private float spatialBlend = 0f;
    [SerializeField] private float minimumDistance = 1f;
    [SerializeField] private float maximumDistance = 30f;

    [System.NonSerialized] private int lastClipIndex = -1;

    public AudioClip[] Clips => clips;
    public bool HasClips => clips != null && clips.Length > 0;
    public float SpatialBlend => spatialBlend;
    public float MinimumDistance => minimumDistance;
    public float MaximumDistance => maximumDistance;

    public AudioClip PickClip()
    {
        if (clips.Length == 1)
        {
            return clips[0];
        }

        int clipIndex = Random.Range(0, clips.Length);

        if (clipIndex == lastClipIndex)
        {
            clipIndex = (clipIndex + 1) % clips.Length;
        }

        lastClipIndex = clipIndex;
        return clips[clipIndex];
    }

    public float PickVolume()
    {
        return Mathf.Clamp01(volume + Random.Range(-volumeVariation, volumeVariation));
    }

    public float PickPitch()
    {
        return pitch + Random.Range(-pitchVariation, pitchVariation);
    }

    public void SetAllDatas(AudioSource source)
    {
        source.volume = PickVolume();
        source.pitch = PickPitch();
        source.spatialBlend = SpatialBlend;
        source.minDistance = MinimumDistance;
        source.maxDistance = MaximumDistance;
    }
}