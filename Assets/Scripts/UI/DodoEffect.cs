
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DodoEffect : MonoBehaviour
{
    [SerializeField] private Image blackImage;
    [SerializeField] private float duration = 4f;
    [SerializeField] private float blackDuration = 1f;
    [SerializeField] GameObject player;
    [SerializeField] GameObject horse;

    public bool dodo = true;

    private bool isPlaying = false;

    private void OnEnable()
    {
        StopAllCoroutines();

        isPlaying = false;
        SetAlpha(1f);

        StartCoroutine(InitialFade());
    }

    private IEnumerator InitialFade()
    {
        yield return StartCoroutine(Fade(0f));
        isPlaying = true;
    }

    public void StartDodoEffect()
    {
        if (isPlaying)
        {
            StartCoroutine(DodoCycle());
            isPlaying = false;
        }
    }

    private IEnumerator DodoCycle()
    {
        // Transparent vers noir
        yield return StartCoroutine(Fade(1f));
        ResetPlayer();
        // Attente écran noir
        yield return new WaitForSeconds(blackDuration);
        

        // Noir vers transparent
        yield return StartCoroutine(Fade(0f));

        dodo = true;
        isPlaying = true;
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = blackImage.color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / duration)
            );

            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    private void SetAlpha(float alpha)
    {
        Color color = blackImage.color;
        color.a = alpha;
        blackImage.color = color;
    }

    void ResetPlayer()
    {
        player.transform.position = new Vector3(82.36f, 46.22f, 124.76f);
        horse.transform.position = new Vector3(79.95f, 46.35f, 118f);
    }
}
