using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;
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

    [Header("references")]
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private HorseController horseController;
    [SerializeField] private QuestManager questManager;

    [Header("weapon")]
    [SerializeField] private TMP_Text weaponNameText;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private GameObject weaponIcon;
    [SerializeField] private GameObject ammoIcon;
    [SerializeField] private GameObject nameIcon;

    [Header("stun")]
    [SerializeField] private CanvasGroup stunPanel;
    [SerializeField] private float fadeSpeed = 4f;
    [SerializeField] private float pluseSpeed = 4f;
    [SerializeField] private float pulseStrength = 0.1f;

    [Header("crosshair")]
    [SerializeField] private Image crosshairPlayer;
    [SerializeField] private RawImage crosshairHorse;
    [SerializeField] private RawImage crosshairFocus;

    [Header("quests")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private TMP_Text questTitle1;
    [SerializeField] private TMP_Text animal1;
    [SerializeField] private TMP_Text daysLeft;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TMP_Text infoText;

    [Header("action")]
    [SerializeField] private Image backgroundAction;
    [SerializeField] private TMP_Text action;

    private RuntimeQuestData observedQuest;
    private int currentDay = 1;
    private HashSet<QuestSO> failedQuests = new();

    private Controls controls;

    private void ToggleQuestPanel()
    {
        if (questPanel == null || Keyboard.current == null)
            return;

        if (controls.Player.DisplayQuest.WasPressedThisFrame())
        {
            questPanel.SetActive(!questPanel.activeSelf);
            infoPanel.SetActive(!infoPanel.activeSelf);
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        controls = new Controls();
        KeyBindingStorage.Load(controls.asset);
        InteractableData.Initialize(controls.asset);
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void RefreshAmmo(int magazineAmmo, int reserveAmmo)
    {
        if (ammoText != null)
        {
            ammoText.text = magazineAmmo + " / " + reserveAmmo;
        }
    }

    private void UpdateCrosshair()
    {
        if (playerShooting == null)
            return;

        if (playerShooting.IsAiming)
        {
            SetCrosshair(CrosshairState.Aiming);
        }
        else if (playerShooting.State != WeaponState.Holstered)
        {
            SetCrosshair(CrosshairState.PlayerEquipped);
        }
        else
        {
            SetCrosshair(CrosshairState.PlayerUnequipped);
        }
    }

    private void RefreshWeaponState(WeaponState weaponState)
    {
        if (ammoText != null)
            ammoText.gameObject.SetActive(weaponState != WeaponState.Holstered);

        if (weaponIcon  != null)
            weaponIcon.gameObject.SetActive(weaponState != WeaponState.Holstered);

        if (ammoIcon != null)
            ammoIcon.gameObject.SetActive(weaponState != WeaponState.Holstered);

        if (nameIcon != null)
            nameIcon.gameObject.SetActive(weaponState != WeaponState.Holstered);

        if (weaponNameText != null && playerShooting != null && playerShooting.Data != null)
        {
            weaponNameText.text = weaponState == WeaponState.Holstered ? "" : playerShooting.Data.DisplayName;
        }

        UpdateCrosshair();
    }

    private string FormatQuestTime(QuestSO questSO)
    {
        if (questSO == null || !questSO.HasTimeLimit)
            return "";

        bool current = questManager.CurrentQuest != null && questManager.CurrentQuest.Definition == questSO;
        float seconds = current ? questManager.CurrentQuest.TimeRemaining : questSO.TimeLimit;
        int total = Mathf.CeilToInt(seconds);

        return (total / 60) + ":" + (total % 60).ToString("00");
    }

    private string FormatQuestTitle(QuestSO questSO)
    {
        if (questSO == null)
            return "";

        if (questManager.IsCompleted(questSO))
            return questSO.Title + "    Done";

        if (failedQuests.Contains(questSO))
            return questSO.Title + "    Failed";

        if (!questSO.HasTimeLimit)
            return questSO.Title;

        bool current = questManager.CurrentQuest != null && questManager.CurrentQuest.Definition == questSO;
        float seconds = current ? questManager.CurrentQuest.TimeRemaining : questSO.TimeLimit;
        int total = Mathf.CeilToInt(seconds);

        return questSO.Title + "    " + FormatQuestTime(questSO);
    }

    private string FormatQuestProgress(QuestSO questSO)
    {
        if (questSO == null)
            return "";

        string text = "";

        if (questManager.CurrentQuest != null && questManager.CurrentQuest.Definition == questSO)
        {
            foreach (var obj in questManager.CurrentQuest.Objectives)
                text += "- " + obj.Animal + " " + obj.Current + " / " + obj.Required + "\n";
        }
        else
        {
            bool done = questManager.IsCompleted(questSO);

            foreach (var obj in questSO.Objectives)
                text += "- " + obj.Animal + " " + (done ? obj.Count : 0) + " / " + obj.Count + "\n";
        }

        return text.TrimEnd();
    }

    private void RefreshQuestUI()
    {
        QuestSO current = questManager != null ? questManager.CurrentQuest?.Definition : null;

        SetQuests(FormatQuestTitle(current), FormatQuestProgress(current), "", "");

        if (infoText != null)
        {
            if (current != null)
            {
                string time = FormatQuestTime(current);
                infoText.text = current.Title + "   " + (time != "" ? time + "  " : "") + "      Day " + currentDay;
            }
            else
            {
                infoText.text = "No active quest    " + "      Day " + currentDay;
            }
        }
            
    }

    private void HandleObjectiveProgressed(RuntimeQuestData quest, RuntimeObjective objective)
    {
        RefreshQuestUI();
    }

    private void UnsubscribeObjectiveEvents()
    {
        if (observedQuest != null)
        {
            observedQuest.ObjectiveProgressed -= HandleObjectiveProgressed;
            observedQuest = null;
        }
    }

    private void HandleQuestChanged(RuntimeQuestData quest)
    {
        UnsubscribeObjectiveEvents();
        observedQuest = quest;

        if (observedQuest != null)
        {
            observedQuest.ObjectiveProgressed += HandleObjectiveProgressed;
        }

        RefreshQuestUI();
    }

    private void HandleQuestFinished(RuntimeQuestData quest)
    {
        if (quest.State == QuestState.Failed)
            failedQuests.Add(quest.Definition);

        if (observedQuest == quest)
        {
            UnsubscribeObjectiveEvents();
        }

        RefreshQuestUI();
    }

    private void OnEnable()
    {
        if (playerShooting != null)
        {
            playerShooting.StateChanged += RefreshWeaponState;

            if (playerShooting.Ammo != null)
            {
                playerShooting.Ammo.AmmoChanged += RefreshAmmo;
            }
        }

        if (questManager != null)
        {
            questManager.QuestStarted += HandleQuestChanged;
            questManager.QuestCompleted += HandleQuestFinished;
            questManager.QuestFailed += HandleQuestFinished;
            questManager.QuestAbandoned += HandleQuestFinished;
        }

        KeyBindingStorage.Load(controls.asset);
        KeyBindingStorage.BindingsChanged += ReloadBindings;

        controls.Player.Enable();
    }

    private void OnDisable()
    {
        if (playerShooting != null)
        {
            playerShooting.StateChanged -= RefreshWeaponState;

            if (playerShooting.Ammo != null)
            {
                playerShooting.Ammo.AmmoChanged -= RefreshAmmo;
            }
        }

        if (questManager != null)
        {
            questManager.QuestStarted -= HandleQuestChanged;
            questManager.QuestCompleted -= HandleQuestFinished;
            questManager.QuestFailed -= HandleQuestFinished;
            questManager.QuestAbandoned -= HandleQuestFinished;
        }

        UnsubscribeObjectiveEvents();

        KeyBindingStorage.BindingsChanged -= ReloadBindings;

        controls.Player.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (questPanel != null)
        {
            questPanel.SetActive(false);
            infoPanel.SetActive(true);
        }

        SetAction("");
        RefreshAll();
    }

    private void UpdateStun()
    {
        if (stunPanel == null)
            return;

        bool stunned = (playerController != null && playerController.IsStunned) || (horseController != null && horseController.IsStunned) ;

        float target = 0f;

        if (stunned)
        {
            float wave = Mathf.Sin(Time.unscaledTime * pluseSpeed);
            target = 1f - Mathf.Abs(wave) * pulseStrength;
        }

        stunPanel.alpha = Mathf.MoveTowards(stunPanel.alpha, target, fadeSpeed * Time.unscaledDeltaTime);
    }

    private void RefreshAll()
    {
        if (playerShooting != null)
        {
            RefreshWeaponState(playerShooting.State);

            if (playerShooting.Ammo != null)
            {
                RefreshAmmo(playerShooting.Ammo.MagazineAmmo, playerShooting.Ammo.ReserveAmmo);
            }
        }

        if (questManager != null)
        {
            HandleQuestChanged(questManager.CurrentQuest);
        }
        else
        {
            SetQuests("", "", "", "");
        }
    }

    public void SetDay(int day, int totalDays)
    {
        currentDay = day;

        if (daysLeft != null)
            daysLeft.text = "Day " + currentDay + " / " + totalDays;

        RefreshQuestUI();
    }

    public void SetQuests(string title1, string progress1, string title2, string progress2)
    {
        if (questTitle1 != null)
            questTitle1.text = title1;

        if (animal1 != null)
            animal1.text = progress1;
    }

    public void SetAction(string text)
    {
        bool hasAction = !string.IsNullOrWhiteSpace(text);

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

    public void ReloadBindings()
    {
        KeyBindingStorage.Load(controls.asset);
    }

    // Update is called once per frame
    private void Update()
    {
        ToggleQuestPanel();
        UpdateStun();

        if (questManager != null)
        {
            RefreshQuestUI();

            var quest = questManager.CurrentQuest;
            bool warning = quest != null && quest.Definition.HasTimeLimit && quest.TimeRemaining <= 60f;
            Color normalColor = new Color32(255, 250, 189, 255);
            Color color = (warning && Mathf.Repeat(Time.time, 0.5f) < 0.25f) ? Color.red : normalColor;

            if (questTitle1 != null)
                questTitle1.color = color;

            if (infoText != null)
                infoText.color = color;
        }
    }
}