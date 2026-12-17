using System;
using System.Collections.Generic;
using UnityEngine;

public class ButcherScript : MonoBehaviour, IInteractable
{
    [SerializeField] private InteractableData.AnimalName animalName = InteractableData.AnimalName.None;
    private static readonly int TalkHash = Animator.StringToHash("Talk");

    [SerializeField] private Animator animator;
    [SerializeField] private QuestManager questManager;

    [Tooltip("Said when a quest is running, or when there is no quest left to give.")]
    [SerializeField, TextArea] private string loopDialogue;

    [Tooltip("Empty object placed at the butcher's head. The player looks at it during dialogues.")]
    [SerializeField] private Transform headTarget;

    private bool isTalking;
    private PlayerDialogueLock playerLock;

    /// <summary>
    /// Raised when the butcher starts a conversation.
    /// Parameters: the lines to play, and a callback the listener must invoke
    /// once the player has read every line.
    /// </summary>
    public static event Action<IReadOnlyList<Dialogue>, Action> butcherTalking;

    private void OnDisable()
    {
        DialogueUI.lineStarted -= HandleLineStarted;
    }

    public bool CanInteract(PlayerInteractor player)
    {
        // The butcher cannot be interrupted while a conversation is running
        return player != null && !isTalking;
    }

    public string GetPrompt(PlayerInteractor player) => InteractableData.ApplyText(animalName);

    public void Interact(PlayerInteractor player)
    {
        // The lock component lives on the player
        playerLock = player.GetComponent<PlayerDialogueLock>();
        Interact();
    }

    /// <summary>
    /// Decides what the butcher says: loop dialogue while a quest is running,
    /// otherwise hands in the finished quest and plays the next quest offer.
    /// </summary>
    private void Interact()
    {
        // Safety net in case Interact is called without going through CanInteract
        if (isTalking) return;

        if (questManager.HasActiveQuest)
        {
            // Hunting is done: hand the quest in, then continue with the next offer
            // (whose first lines are the hand-in of the previous quest)
            if (!questManager.TurnInCurrentQuest())
            {
                SayLoop();
                return;
            }
        }

        // The butcher gives every quest of the catalogue, in order
        QuestSO next = questManager.GetNextQuest();
        if (next == null)
        {
            // No quest left to give
            SayLoop();
            return;
        }

        // The quest starts only once the player has read the whole offer
        Talk(next.OfferDialogues, () => questManager.TryStartQuest(next));
    }

    private void SayLoop()
    {
        Talk(new[] { new Dialogue { dialogue = loopDialogue, playerDialogue = false } }, null);
    }

    /// <summary>Plays the talk animation, only when the line is spoken by the butcher.</summary>
    private void HandleLineStarted(Dialogue line)
    {
        if (!line.playerDialogue)
            animator.SetTrigger(TalkHash);
    }

    /// <summary>Sends a conversation to the UI and calls onFinished when it is over.</summary>
    private void Talk(IReadOnlyList<Dialogue> lines, Action onFinished)
    {
        // No UI listening: skip the conversation so the quest flow is never blocked
        if (butcherTalking == null)
        {
            onFinished?.Invoke();
            return;
        }

        isTalking = true;

        // Listen to the UI so the talk animation plays on each butcher line
        DialogueUI.lineStarted += HandleLineStarted;

        // Freeze the player and make them look at the butcher's head
        if (playerLock != null)
            playerLock.Lock(headTarget != null ? headTarget : transform);

        butcherTalking.Invoke(lines, () =>
        {
            isTalking = false;
            DialogueUI.lineStarted -= HandleLineStarted;

            // Give the control back to the player
            if (playerLock != null)
                playerLock.Unlock();

            onFinished?.Invoke();
        });
    }
}