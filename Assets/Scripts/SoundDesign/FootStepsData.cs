using UnityEngine;

[CreateAssetMenu(fileName = "NewFootStepData", menuName = "Audio/FootStep Data")]
public class FootStepsData : ScriptableObject
{
    public enum SurfaceType
    {
        Meadow,
        PineEdge,
        ScrubTrail,
        Path, 
        Default
    }

    [Header("Sounds")]
    [SerializeField] private SurfaceType surfaceType;
    [HideInInspector] public AudioClip[] footsteps; 

    [Header("Parameters")]
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField, Range(0.1f, 3f)] private float pitch = 1f;

    [SerializeField, Range(0f, 1f)] private float spatialBlend;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 20f;

    [Header("Playback")]
    [SerializeField] private bool randomClips = true;

    public SurfaceType Surface => surfaceType;
    public AudioClip[] Sounds => footsteps;

    public float Volume => volume;
    public float Pitch => pitch;
    public float SpatialBlend => spatialBlend;
    public float MinDistance => minDistance;
    public float MaxDistance => maxDistance;
    public bool RandomClips => randomClips;
}