using System.Collections;
using UnityEngine;

public class FadeEffect : MonoBehaviour
{
    CanvasGroup blackscreen = new CanvasGroup();

    private void Awake()
    {
        blackscreen = GetComponent<CanvasGroup>();
        if (blackscreen == null)
        {
            Debug.LogError("Blackscreen component not found on the GameObject.");
        }
        blackscreen.alpha = 1f; // Start with a black screen
    }

    public void FadeIn(float duration)
    {
        StartCoroutine(FadeInCanvas(blackscreen, duration));
    }

    public void FadeOut(float duration)
    {
        StartCoroutine(FadeOutCanvas(blackscreen, duration));
    }

    IEnumerator FadeOutCanvas(CanvasGroup fadeshit, float time)
    {
        float elapsedTime = 0f;
        float startAlpha = fadeshit.alpha;

        while (elapsedTime < time)
        {
            float newAlpha = Mathf.Lerp(startAlpha, 0f, elapsedTime / time);
            fadeshit.alpha = newAlpha;
            elapsedTime += Time.deltaTime;

            yield return null;
        }
        fadeshit.alpha = 0f;
    }

    IEnumerator FadeInCanvas(CanvasGroup fadeshit, float time)
    {
        float elapsedTime = 0f;
        float startAlpha = fadeshit.alpha;

        while (elapsedTime < time)
        {
            float newAlpha = Mathf.Lerp(startAlpha, 1f, elapsedTime / time);
            fadeshit.alpha = newAlpha;
            elapsedTime += Time.deltaTime;

            yield return null;
        }
        fadeshit.alpha = 1f;
    }
}
