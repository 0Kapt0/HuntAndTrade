using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Clock : MonoBehaviour
{
    [Header("clock")]
    public static Clock Instance;
    [SerializeField] private Image dayNightCircle;
    [SerializeField] private TMP_Text timeText;

    [Header("cycle")]
    [SerializeField] private float dayDuration = 600f;
    [SerializeField] private bool isRunning = true;
    [SerializeField] private float startHour = 6f;
    [SerializeField] private float endHour = 22f;

    [Header("lightning")]
    [SerializeField] private Light sun;
    [SerializeField] private Light moon;
    [SerializeField] private float sunIntensity = 1f;
    [SerializeField] private float moonIntensity = 0.25f;
    [SerializeField] private float sunriseHour = 6f;
    [SerializeField] private float lightYaw = -30f;

    [Header("questsTimer")]
    [SerializeField] private QuestManager questManager;

    [Header("days")]
    [SerializeField] private int totalDays = 6;
    [SerializeField] private EndScreen endScreen;
    [SerializeField] private DodoEffect dodoEffect;

    private float elapsed;
    private int currentDay;

    [HideInInspector] public bool endOfDay = false;
    public float GameHoursPerSecond => (endHour - startHour) / dayDuration;

    private void Awake()
    {
        Instance = this;
    }

    public float RealSecondsToGameMinutes(float realSeconds)
    {
        return realSeconds * GameHoursPerSecond * 60f;
    }

    public string FormatAsGameTime(float realSeconds)
    {
        int gameMinutes = Mathf.FloorToInt(RealSecondsToGameMinutes(realSeconds));
        return (gameMinutes / 60) + ":" + (gameMinutes % 60).ToString("00");
    }

    private float GetHour()
    {
        if (dayDuration <= 0)
            return startHour;

        return Mathf.Lerp(startHour, endHour, elapsed / dayDuration);
    }

    private void UpdateClockVisual()
    {
        if (dayNightCircle == null)
            return;

        float zAngle = 270f - GetHour() * 15f;
        dayNightCircle.rectTransform.localEulerAngles = new Vector3(0, 0, zAngle);
    }

    private void UpdateLighting()
    {
        if (sun == null || moon == null)
            return;

        float sunAngle = (GetHour() - sunriseHour) * 15f;

        sun.transform.rotation = Quaternion.Euler(sunAngle, lightYaw, 0f);
        moon.transform.rotation = Quaternion.Euler(sunAngle + 180f, lightYaw, 0f);

        float sunHeight = -sun.transform.forward.y;
        float moonHeight = -moon.transform.forward.y;

        sun.intensity = sunIntensity * Mathf.Clamp01(sunHeight * 4f);
        moon.intensity = moonIntensity * Mathf.Clamp01(moonHeight * 4f);
    }

    private void UpdateTimeText()
    {
        if (timeText == null)
            return;

        float hour = GetHour();
        int hour24 = Mathf.FloorToInt(hour) % 24;
        int minutes = Mathf.FloorToInt((hour - Mathf.Floor(hour)) * 60f);

        string ampm = "am";

        if (hour24 >= 12)
            ampm = "pm";

        int hour12 = hour24 % 12;
        if (hour12 == 0)
            hour12 = 12;

        timeText.text = hour12 + ":" + minutes.ToString("00") + " " + ampm;
    }

    private void UpdateDayText()
    {
        if (HUD.Instance != null)
            HUD.Instance.SetDay(currentDay, totalDays);
    }

    private void StartDay()
    {
        dayDuration = Mathf.Max(1f, dayDuration);
        elapsed = 0f;
        isRunning = true;
    }

    public void EndDay()
    {
        if (questManager != null)
            questManager.AbandonCurrentQuest();

        if (currentDay < totalDays)
        {
            currentDay++;
            StartDay();
            UpdateDayText();
            dodoEffect.StartDodoEffect();
        }
        else
        {
            isRunning = false;

            if (endScreen != null)
                endScreen.ShowResult();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        currentDay = 1;
        StartDay();

        UpdateDayText();
        UpdateClockVisual();
        UpdateTimeText();
        UpdateLighting();
    }

    // Update is called once per frame
    private void Update()
    {
        if (isRunning)
        {
            elapsed = Mathf.Min(elapsed + Time.deltaTime, dayDuration);

            if (elapsed >= dayDuration)
                EndDay();
        }

        UpdateClockVisual();
        UpdateTimeText();
        UpdateLighting();
    }
}