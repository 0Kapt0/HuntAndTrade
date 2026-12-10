
using UnityEngine;
using TMPro;
using System.Collections;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private TMP_Text pausedTitle;

    [SerializeField] private float _blinkingTime = 1f;

    private bool _isVisible = true;

    private void Awake()
    {
        pausedTitle = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        StartCoroutine(Blink());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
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
