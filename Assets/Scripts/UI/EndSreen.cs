using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    [Header("references")]
    [SerializeField] private QuestManager questManager;

    [Header("lose")]
    [SerializeField] private GameObject resultLose;
    [SerializeField] private TMP_Text loseQuestsText;

    [Header("win")]
    [SerializeField] private GameObject resultWin;
    [SerializeField] private TMP_Text winQuestsText;

    [Header("rules")]
    [SerializeField] private int questsToWin = 9;
    [SerializeField] private int totalQuests = 12;

    private bool talkedToButcher = false;
    private int questsCompleted;

    private void HandleQuestCompleted(RuntimeQuestData quest)
    {
        questsCompleted++;
    }

    public int GetQuestsCompleted => questsCompleted;

    private void OnEnable()
    {
        if (questManager != null)
            questManager.QuestCompleted += HandleQuestCompleted;
    }

    private void OnDisable()
    {
        if (questManager != null)
            questManager.QuestCompleted -= HandleQuestCompleted;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (resultLose != null)
            resultLose.SetActive(false);

        if (resultWin != null)
            resultWin.SetActive(false);
    }

    public void ShowResult()
    {
        while (talkedToButcher)
        {

        }

        string text = "Quests completed: " + questsCompleted + " / " + totalQuests;

        if (questsCompleted >= questsToWin)
        {
            resultWin.SetActive(true);
            winQuestsText.text = text;
        }
        else
        {
            resultLose.SetActive(true);
            loseQuestsText.text = text;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void SetTalkedButcher(bool newState) { talkedToButcher = newState; }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
