using System;
using System.Collections.Generic;
using UnityEngine;

public class ButcherScript : MonoBehaviour
{
    private static readonly int TalkHash = Animator.StringToHash("Talk");

    [SerializeField] private Animator animator;
    [SerializeField] private QuestManager questManager;

    [Tooltip("Said when a quest is running, or when there is no quest left to give.")]
    [SerializeField, TextArea] private string loopDialogue;

    [Tooltip("Quests given in order. Must also be in the QuestManager catalogue.")]
    [SerializeField] private List<QuestSO> questsToGive;

    private int offerIndex;

    public static event Action<Dialogue> butcherTalking;

    private void OnEnable()
    {
        //PlayerInteraction.OnInteract += HandleInteract; // Replace with the real name of your interaction event
    }

    private void OnDisable()
    {
        //PlayerInteraction.OnInteract -= HandleInteract;
    }

    // The interaction event is global, so ignore interactions with other NPCs
    private void HandleInteract(GameObject target)
    {
        if (target != gameObject) return;
        Interact();
    }

    /// <summary>
    /// Decides what the butcher says: loop dialogue while a quest is running,
    /// otherwise hands in the finished quest and plays the next quest offer.
    /// </summary>
    private void Interact()
    {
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

        QuestSO next = GetNextQuest();
        if (next == null)
        {
            // No quest left to give
            SayLoop();
            return;
        }

        PlayOffer(next);
    }

    /// <summary>Plays the next line of the offer scene, and starts the quest after the last one.</summary>
    private void PlayOffer(QuestSO quest)
    {
        IReadOnlyList<Dialogue> lines = quest.OfferDialogues;

        if (offerIndex < lines.Count)
            Say(lines[offerIndex++]);

        // Last line played: the quest starts
        if (offerIndex >= lines.Count)
        {
            offerIndex = 0;
            questManager.TryStartQuest(quest);
        }
    }

    /// <summary>Returns the first quest of the list that is not completed yet, or null.</summary>
    private QuestSO GetNextQuest()
    {
        foreach (QuestSO quest in questsToGive)
        {
            if (!questManager.IsCompleted(quest))
                return quest;
        }
        return null;
    }

    private void SayLoop()
    {
        Say(new Dialogue { dialogue = loopDialogue, playerDialogue = false });
    }

    /// <summary>Raises the dialogue event and plays the talk animation (butcher lines only).</summary>
    private void Say(Dialogue line)
    {
        if (!line.playerDialogue)
            animator.SetTrigger(TalkHash);

        butcherTalking?.Invoke(line);
    }
}