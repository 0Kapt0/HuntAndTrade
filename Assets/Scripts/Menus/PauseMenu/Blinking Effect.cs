
using UnityEngine;
using TMPro;
using System.Collections;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private TMP_Text pausedTitle;

    [SerializeField] private float _blinkingTime = 0.5f;

    private bool _isVisible = false;

    private void Awake()
    {
        pausedTitle = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        pausedTitle.alpha = 1f;
        StartCoroutine(Blink());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        pausedTitle.alpha = 1f;
        _isVisible = false;
    }

    private IEnumerator Blink()
    {
        while (true)
        {
            _isVisible = !_isVisible;
            pausedTitle.alpha = _isVisible ? 1f : 0f;

            yield return new WaitForSecondsRealtime(_blinkingTime);
        }
    }
}
