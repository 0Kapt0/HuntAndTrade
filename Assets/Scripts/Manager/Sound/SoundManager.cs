using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private static SoundManager instance;

    [Header("Pool")]
    [SerializeField] private int poolSize = 16;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] public static float masterVolume = 0.5f;

    private AudioSource[] audioSources;
    private int nextSourceIndex;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        CreatePool();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public static void Play(SoundData soundData, Vector3 position)
    {
        if (instance == null || soundData == null || !soundData.HasClips)
        {
            return;
        }

        instance.PlayFromPool(soundData, position);
    }

    public static void Play2D(SoundData soundData)
    {
        Play(soundData, Vector3.zero);
    }

    private void CreatePool()
    {
        audioSources = new AudioSource[poolSize];

        for (int index = 0; index < poolSize; index++)
        {
            GameObject sourceObject = new GameObject("PooledAudioSource_" + index);
            sourceObject.transform.SetParent(transform);

            AudioSource audioSource = sourceObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSources[index] = audioSource;
        }
    }

    private AudioSource GetAvailableSource()
    {
        for (int offset = 0; offset < poolSize; offset++)
        {
            int index = (nextSourceIndex + offset) % poolSize;

            if (!audioSources[index].isPlaying)
            {
                nextSourceIndex = (index + 1) % poolSize;
                return audioSources[index];
            }
        }

        AudioSource stolenSource = audioSources[nextSourceIndex];
        nextSourceIndex = (nextSourceIndex + 1) % poolSize;
        return stolenSource;
    }

    private void PlayFromPool(SoundData soundData, Vector3 position)
    {
        AudioSource audioSource = GetAvailableSource();

        audioSource.transform.position = position;
        audioSource.clip = soundData.PickClip();
        audioSource.volume = soundData.PickVolume() * masterVolume;
        audioSource.pitch = soundData.PickPitch();
        audioSource.spatialBlend = soundData.SpatialBlend;
        audioSource.minDistance = soundData.MinimumDistance;
        audioSource.maxDistance = soundData.MaximumDistance;
        audioSource.Play();
    }
}