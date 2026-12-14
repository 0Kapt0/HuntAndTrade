using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Displays NPC conversations letter by letter.
/// Left click completes the current line, then moves to the next one.
/// The window closes by itself after the last line.
/// IMPORTANT: this script must NOT be on the talk window (or on a hidden object),
/// otherwise it would be disabled and stop listening to the butcher.
/// </summary>
public class DialogueUI : MonoBehaviour
{
    [Header("Talk window")]
    [SerializeField] private GameObject talkWindow;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Speakers")]
    [SerializeField] private string playerName = "Player";
    [SerializeField] private string npcName = "Butcher";

    [Header("Typewriter")]
    [SerializeField, Min(0.001f)] private float secondsPerLetter = 0.03f;

    [Header("Hidden while talking")]
    [SerializeField] private List<GameObject> objectsToHide = new List<GameObject>();

    // Only the objects that were active before the conversation are restored afterwards
    private readonly List<GameObject> hiddenObjects = new List<GameObject>();

    private IReadOnlyList<Dialogue> lines;
    private Action onFinished;
    private int lineIndex;
    private int talkStartFrame;
    private bool isTalking;
    private bool isTyping;
    private Coroutine typingRoutine;

    /// <summary>Raised each time a new line starts being displayed. Used to sync NPC animations.</summary>
    public static event Action<Dialogue> lineStarted;

    private void Awake()
    {
        talkWindow.SetActive(false);
    }

    private void OnEnable()
    {
        ButcherScript.butcherTalking += Talk;
    }

    private void OnDisable()
    {
        ButcherScript.butcherTalking -= Talk;

        // Restore the UI if we get disabled in the middle of a conversation.
        // The finish callback is NOT invoked on purpose (the scene may be unloading).
        if (isTalking)
            ResetState();
    }

    private void Update()
    {
        // Ignore the click of the frame that opened the conversation
        if (!isTalking || Time.frameCount == talkStartFrame) return;
        if (!WasClickPressed()) return;

        if (isTyping)
            FinishTyping();
        else
            NextLine();
    }

    /// <summary>
    /// Opens the talk window and plays the lines one after the other.
    /// onFinished is called once the player has read the last line.
    /// </summary>
    private void Talk(IReadOnlyList<Dialogue> dialogueLines, Action finishedCallback)
    {
        // Nothing to say: finish right away so the caller is never blocked
        if (dialogueLines == null || dialogueLines.Count == 0)
        {
            finishedCallback?.Invoke();
            return;
        }

        lines = dialogueLines;
        onFinished = finishedCallback;
        lineIndex = 0;
        talkStartFrame = Time.frameCount;
        isTalking = true;

        SetObjectsHidden(true);
        talkWindow.SetActive(true);
        ShowLine(lines[lineIndex]);
    }

    private void ShowLine(Dialogue line)
    {
        speakerText.text = line.playerDialogue ? playerName : npcName;

        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        typingRoutine = StartCoroutine(TypeLine(line.dialogue));

        lineStarted?.Invoke(line);
    }

    /// <summary>Reveals the text one character at a time.</summary>
    private IEnumerator TypeLine(string text)
    {
        isTyping = true;

        // The full text is set once and revealed with maxVisibleCharacters,
        // so rich text tags are never displayed half-written
        dialogueText.text = text;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        int totalCharacters = dialogueText.textInfo.characterCount;
        var wait = new WaitForSeconds(secondsPerLetter);

        for (int i = 1; i <= totalCharacters; i++)
        {
            dialogueText.maxVisibleCharacters = i;
            yield return wait;
        }

        isTyping = false;
        typingRoutine = null;
    }

    /// <summary>Instantly displays the whole current line.</summary>
    private void FinishTyping()
    {
        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        dialogueText.maxVisibleCharacters = int.MaxValue;
        isTyping = false;
        typingRoutine = null;
    }

    private void NextLine()
    {
        lineIndex++;

        if (lineIndex >= lines.Count)
            CloseTalk();
        else
            ShowLine(lines[lineIndex]);
    }

    /// <summary>Closes the window, restores the hidden objects, then notifies the caller.</summary>
    private void CloseTalk()
    {
        Action callback = onFinished;
        ResetState();

        // Called last: the callback may start a quest, which can spawn animals
        callback?.Invoke();
    }

    private void ResetState()
    {
        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        typingRoutine = null;
        isTyping = false;
        isTalking = false;
        lines = null;
        onFinished = null;

        talkWindow.SetActive(false);
        SetObjectsHidden(false);
    }

    private void SetObjectsHidden(bool hide)
    {
        if (hide)
        {
            hiddenObjects.Clear();
            foreach (GameObject go in objectsToHide)
            {
                if (go == null || !go.activeSelf) continue;

                go.SetActive(false);
                hiddenObjects.Add(go);
            }
        }
        else
        {
            foreach (GameObject go in hiddenObjects)
            {
                if (go != null)
                    go.SetActive(true);
            }
            hiddenObjects.Clear();
        }
    }

    /// <summary>Supports both the new Input System and the legacy Input Manager.</summary>
    private static bool WasClickPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }
}