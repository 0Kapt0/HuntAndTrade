using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }
    public static event Action<bool> PauseChanged;
    public static bool IsPaused { get; private set; }

    [Header("Pause menu")]
    [SerializeField] private GameObject pauseMenuPrefab;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Scripts to freeze while paused")]
    [SerializeField] private Behaviour[] behavioursToPause;

    private Controls controls;
    private GameObject pauseMenuInstance;
    private bool[] wasEnabledBeforePause;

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
        wasEnabledBeforePause = new bool[behavioursToPause.Length];

        ResetPauseState();
    }

    private void OnEnable()
    {
        KeyBindingStorage.Load(controls.asset);
        KeyBindingStorage.BindingsChanged += ReloadBindings;
        controls?.Player.Enable();
    }

    private void OnDisable()
    {
        KeyBindingStorage.BindingsChanged -= ReloadBindings;
        controls?.Player.Disable();
    }

    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }

        Instance = null;
        controls.Dispose();
        ResetPauseState();
    }

    private void Update()
    {
        HandlePauseInput();
    }

    public void Pause()
    {
        if (IsPaused)
        {
            return;
        }

        IsPaused = true;
        DisableBehaviours();
        Time.timeScale = 0f;
        //AudioListener.pause = true;
        UnlockCursor();
        SetPauseMenuVisible(true);
        PauseChanged?.Invoke(true);
    }

    public void Resume()
    {
        if (!IsPaused)
        {
            return;
        }

        IsPaused = false;
        Time.timeScale = 1f;
        //AudioListener.pause = false;
        RestoreBehaviours();
        LockCursor();
        SetPauseMenuVisible(false);
        PauseChanged?.Invoke(false);
    }

    public void Restart()
    {
        ResetPauseState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        ResetPauseState();
        UnlockCursor();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void ResetPauseState()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        //AudioListener.pause = false;
    }

    private void HandlePauseInput()
    {
        if (!controls.Player.Pause.WasPressedThisFrame())
        {
            return;
        }

        if (IsPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    private void DisableBehaviours()
    {
        for (int index = 0; index < behavioursToPause.Length; index++)
        {
            if (behavioursToPause[index] == null)
            {
                wasEnabledBeforePause[index] = false;
                continue;
            }

            wasEnabledBeforePause[index] = behavioursToPause[index].enabled;
            behavioursToPause[index].enabled = false;
        }
    }

    private void RestoreBehaviours()
    {
        for (int index = 0; index < behavioursToPause.Length; index++)
        {
            if (behavioursToPause[index] == null)
            {
                continue;
            }

            behavioursToPause[index].enabled = wasEnabledBeforePause[index];
        }
    }

    private void SetPauseMenuVisible(bool isVisible)
    {
        if (isVisible && pauseMenuInstance == null)
        {
            pauseMenuInstance = Instantiate(pauseMenuPrefab);
        }

        if (pauseMenuInstance != null)
        {
            pauseMenuInstance.SetActive(isVisible);
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    private void ReloadBindings()
    {
        KeyBindingStorage.Load(controls.asset);
    }
}