using UnityEngine;
using TMPro;
using System.Collections;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private TMP_Text pausedTitle;
    [SerializeField] private int _blinkingTime = 1; //Seconds
    bool _isVisible = true;

    private void Awake()
    {
        pausedTitle = GetComponent<TMP_Text>();
    }
    private void OnEnable()
    {
        StartCoroutine(Blink());
    }
    void Update()
    {
        if (_isVisible) pausedTitle.alpha = 1f;
        else pausedTitle.alpha = 0f;
    }

    public IEnumerator Blink()
    {
        yield return new WaitForSeconds(_blinkingTime);
        _isVisible = !_isVisible;
        StartCoroutine(Blink());
    }
}
