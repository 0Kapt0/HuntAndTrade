using UnityEngine;
using System.Collections.Generic;
using System;

[System.Serializable]
public struct Dialogue
{
    [TextArea] public string dialogue;
    public bool playerDialogue;
}

public class ButcherScript : MonoBehaviour
{

    [SerializeField] private Animator animator;

    [SerializeField] private List<Dialogue> dialogueList;
    [SerializeField, TextArea] private string loopDialogue;

    private int dialogueIndex = 0;

    public static event Action<string> butcherTalking;

    private void OnEnable()
    {
           
    }


    private void Talk()
    {
        animator.SetTrigger("Talk");
        butcherTalking.Invoke(dialogueList[dialogueIndex].dialogue);
    }

}
