using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Clock : MonoBehaviour
{
    [Header("clock")]
    [SerializeField] private Image dayNightCircle;
    [SerializeField] private Image sunHalf;
    [SerializeField] private Image moonHalf;
    [SerializeField] private TMP_Text timeText;

    [Header("cycle")]
    [SerializeField] private float dayDuration = 600f;
    [SerializeField] private bool isRunning = true;
    [SerializeField] private float startHour = 6f;
    [SerializeField] private float endHour = 22f;

    [Header("days")]
    [SerializeField] private int totalDays = 6;
    [SerializeField] private EndScreen endScreen;

    private float elapsed;
    private int currentDay;

    private float GetHour()
    {
        if (dayDuration <= 0)
            return startHour;

        float progress = elapsed / dayDuration;
        return Mathf.Lerp(startHour, endHour, progress);
    }

    private void UpdateClockVisual()
    {
        if (dayNightCircle == null)
            return;

        float zAngle = 270f - GetHour() * 15f;
        dayNightCircle.rectTransform.localEulerAngles = new Vector3(0, 0, zAngle);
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

    private void StartDay(float duration)
    {
        dayDuration = Mathf.Max(1f, duration);
        elapsed = 0f;
        isRunning = true;
    }
    private bool IsDayFinished()
    {
        return elapsed >= dayDuration;
    }

    private void EndDay()
    {
        if (currentDay < totalDays)
        {
            currentDay++;
            StartDay(dayDuration);
            UpdateDayText();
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
        StartDay(dayDuration);

        UpdateClockVisual();
        UpdateTimeText();
        UpdateDayText();
    }

    // Update is called once per frame
    private void Update()
    {
        if (isRunning && elapsed < dayDuration)
        {
            elapsed += Time.deltaTime;

            if (elapsed > dayDuration)
                elapsed = dayDuration;
        }

        if (isRunning && IsDayFinished())
            EndDay();

        UpdateClockVisual();
        UpdateTimeText();
    }
}