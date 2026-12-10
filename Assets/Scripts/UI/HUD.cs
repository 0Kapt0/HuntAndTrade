using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    public static HUD Instance;

    public enum CrosshairState
    {
        PlayerUnequipped,
        PlayerEquipped,
        Aiming
    }

    //[Header("references")]
    //public PlayerShooting playerShooting;
    //public PlayerController playerController;
    //public HorseController horseController;

    //[Header("weapon")]
    //public TMP_Text weaponNameText;
    //public TMP_Text ammoText;

    //[Header("status")]
    //public GameObject playerStunnedIcon;
    //public GameObject horseStunnedIcon;

    [Header("crosshair")]
    public Image crosshairPlayer;
    public RawImage crosshairHorse;
    public RawImage crosshairFocus;

    [Header("quests")]
    public TMP_Text questTitle1;
    public TMP_Text animal1;
    public TMP_Text questTitle2;
    public TMP_Text animal2;
    public TMP_Text daysLeft;

    [Header("action")]
    public Image backgroundAction;
    public TMP_Text action;

    [Header("stealth")]
    public RawImage eye;

    private void Awake()
    {
        Instance = this;
    }



    public void SetDay(int currentDay, int totalDays)
    {
        if (daysLeft != null)
            daysLeft.text = "Day " + currentDay + " / " + totalDays;
    }

    public void SetQuests(string title1, string progress1, string title2, string progress2)
    {
        if (questTitle1  != null)
            questTitle1.text = title1;

        if (animal1 != null)
            animal1.text = progress1;

        if (questTitle2 != null)
            questTitle2.text = title2;

        if (animal2 != null)
            animal2.text = progress2;
    }

    public void SetAction(string text)
    {
        bool hasAction =! string.IsNullOrWhiteSpace(text);

        if (action != null)
            action.text = hasAction ? text : "";

        if (backgroundAction != null)
            backgroundAction.gameObject.SetActive(hasAction);
    }

    public void SetCrosshair(CrosshairState state)
    {
        if (crosshairPlayer != null)
            crosshairPlayer.gameObject.SetActive(state == CrosshairState.PlayerUnequipped);

        if (crosshairHorse != null)
            crosshairHorse.gameObject.SetActive(state == CrosshairState.PlayerEquipped);

        if (crosshairFocus != null)
            crosshairFocus.gameObject.SetActive(state == CrosshairState.Aiming);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetAction("");
        SetCrosshair(CrosshairState.PlayerUnequipped);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}