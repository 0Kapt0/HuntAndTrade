using UnityEngine;

[DefaultExecutionOrder(500)]
public class HorseAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HorseController horse;
    [SerializeField] private AudioClip[] clipHorseSabot;

    [Header("Speed scaling")]
    [SerializeField] private float minimumSpeedRatio = 0.02f;
    [SerializeField] private AnimationCurve volumeBySpeedRatio = AnimationCurve.Linear(0f, 0.2f, 1f, 1f);
    [SerializeField] private AnimationCurve pitchBySpeedRatio = AnimationCurve.Linear(0f, 0.8f, 1f, 1.3f);
    [SerializeField] private float volumeFadeSpeed = 4f;

    private AudioSource footstepHorseAudioSource;
    private AudioSource sabotHorseAudioSource;

    private void Start()
    {
        sabotHorseAudioSource = SoundsManagerScript.instance.InitAudioSource(SoundsManagerScript.instance.SFXGroup);
        footstepHorseAudioSource = SoundsManagerScript.instance.InitAudioSource(SoundsManagerScript.instance.SFXGroup);
        FootStepsManager.instance.InitFootsteps("FootSteps/");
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

        footstepHorseAudioSource.volume = Mathf.MoveTowards(footstepHorseAudioSource.volume, targetVolume, volumeFadeSpeed * Time.deltaTime);

        sabotHorseAudioSource.volume = Mathf.MoveTowards(sabotHorseAudioSource.volume, targetVolume, volumeFadeSpeed * Time.deltaTime);
        sabotHorseAudioSource.pitch = pitchBySpeedRatio.Evaluate(speedRatio);

        UpdatePlaybackState();
    }

    private void UpdatePlaybackState()
    {
        bool isAudible = footstepHorseAudioSource.volume > 0f;

        if (isAudible && !footstepHorseAudioSource.isPlaying && !sabotHorseAudioSource.isPlaying)
        {
            AudioClip clip = clipHorseSabot[Random.Range(0, clipHorseSabot.Length)];
            sabotHorseAudioSource.clip = clip;

            FootStepsManager.instance.SurfaceDetection(transform.position, footstepHorseAudioSource);
            sabotHorseAudioSource.PlayOneShot(clip);
        }
        else if (!isAudible && footstepHorseAudioSource.isPlaying && sabotHorseAudioSource.isPlaying)
        {
            footstepHorseAudioSource.Stop();
            sabotHorseAudioSource.Stop();
        }
    }
}