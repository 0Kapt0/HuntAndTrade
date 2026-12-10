using UnityEngine;

public class HorseAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HorseController horse;
    [SerializeField] private AudioSource hoofLoopSource;

    [Header("Speed scaling")]
    [SerializeField] private float minimumSpeedRatio = 0.02f;
    [SerializeField] private AnimationCurve volumeBySpeedRatio = AnimationCurve.Linear(0f, 0.2f, 1f, 1f);
    [SerializeField] private AnimationCurve pitchBySpeedRatio = AnimationCurve.Linear(0f, 0.8f, 1f, 1.3f);
    [SerializeField] private float volumeFadeSpeed = 4f;

    private void Awake()
    {
        hoofLoopSource.loop = true;
        hoofLoopSource.playOnAwake = false;
        hoofLoopSource.volume = 0f;
    }

    private void Update()
    {
        UpdateHoofLoop();
    }

    private void UpdateHoofLoop()
    {
        float speedRatio = Mathf.Clamp01(horse.SpeedRatio);
        bool isMoving = speedRatio > minimumSpeedRatio;

        float targetVolume = isMoving ? volumeBySpeedRatio.Evaluate(speedRatio) : 0f;
        hoofLoopSource.volume = Mathf.MoveTowards(hoofLoopSource.volume, targetVolume, volumeFadeSpeed * Time.deltaTime);
        hoofLoopSource.pitch = pitchBySpeedRatio.Evaluate(speedRatio);

        UpdatePlaybackState();
    }

    private void UpdatePlaybackState()
    {
        bool isAudible = hoofLoopSource.volume > 0f;

        if (isAudible && !hoofLoopSource.isPlaying)
        {
            hoofLoopSource.Play();
        }
        else if (!isAudible && hoofLoopSource.isPlaying)
        {
            hoofLoopSource.Stop();
        }
    }
}