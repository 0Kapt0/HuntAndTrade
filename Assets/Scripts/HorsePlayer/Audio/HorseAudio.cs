using System.Collections;
using UnityEngine;

[DefaultExecutionOrder(500)]
public class HorseAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HorseController horse;
    [SerializeField] private SoundData passiveSoundData;
    [SerializeField] private SoundData stepsSoundData;

    [Header("Speed scaling")]
    [SerializeField] private float minimumSpeedRatio = 0.02f;
    [SerializeField] private AnimationCurve volumeBySpeedRatio = AnimationCurve.Linear(0f, 0.2f, 1f, 1f);
    [SerializeField] private AnimationCurve pitchBySpeedRatio = AnimationCurve.Linear(0f, 0.8f, 1f, 1.3f);
    [SerializeField] private float volumeFadeSpeed = 4f;
    [SerializeField] private float stepInterval = 0.4f;
    [SerializeField] private float minStepTime = 1f;
    [SerializeField] private float maxStepTime = 2f;

    [Header("Sounds")]
    [SerializeField] private float minTimePassiveSound = 10;
    [SerializeField] private float maxTimePassiveSound = 25;

    private float stepTimer;

    private AudioSource footstepHorseAudioSource;
    private AudioSource sabotHorseAudioSource;
    private AudioSource passiveAudioSource;

    private void Start()
    {
        footstepHorseAudioSource = gameObject.AddComponent<AudioSource>();
        footstepHorseAudioSource.outputAudioMixerGroup = SoundsManagerScript.instance.SFXGroup;
        sabotHorseAudioSource = gameObject.AddComponent<AudioSource>();
        sabotHorseAudioSource.outputAudioMixerGroup = SoundsManagerScript.instance.SFXGroup;
        passiveAudioSource = gameObject.AddComponent<AudioSource>();
        passiveAudioSource.outputAudioMixerGroup = SoundsManagerScript.instance.SFXGroup;

        FootStepsManager.instance.InitFootsteps("FootSteps/");

        StartCoroutine(PlayPassiveSounds());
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

        UpdatePlaybackState(targetVolume);
    }

    private void UpdatePlaybackState(float target)
    {
        bool isAudible = footstepHorseAudioSource.volume > 0.01f;

        if (!isAudible)
        {
            footstepHorseAudioSource.Stop();
            sabotHorseAudioSource.Stop();
            stepTimer = 0f;
            return;
        }

        stepTimer -= Mathf.Lerp(minStepTime * Time.deltaTime, maxStepTime * Time.deltaTime, target);

        if (stepTimer <= 0f)
        {
            int clipIndex = Random.Range(0, stepsSoundData.Clips.Length);
            AudioClip clip = stepsSoundData.Clips[clipIndex];

            FootStepsManager.instance.SurfaceDetection(transform.position, footstepHorseAudioSource);
            stepsSoundData.SetAllDatas(footstepHorseAudioSource);

            sabotHorseAudioSource.PlayOneShot(clip);

            stepTimer = stepInterval;
        }
    }

    private IEnumerator PlayPassiveSounds()
    {
        while (true)
        {
            float randTime = Random.Range(minTimePassiveSound, maxTimePassiveSound);
            yield return new WaitForSeconds(randTime);

            int clipIndex = Random.Range(0, passiveSoundData.Clips.Length);
            AudioClip clip = passiveSoundData.Clips[clipIndex];
            passiveSoundData.SetAllDatas(passiveAudioSource);
            SoundsManagerScript.instance.PlaySFX(passiveAudioSource, passiveSoundData.Clips[clipIndex]);
        }
    }
}