using System.Collections;
using UnityEngine;

public class FadeEffect : MonoBehaviour
{
    CanvasGroup blackscreen;
    Coroutine running;

    private void Awake()
    {
        blackscreen = GetComponent<CanvasGroup>();
        if (blackscreen == null) blackscreen = gameObject.AddComponent<CanvasGroup>();
        blackscreen.alpha = 1f; // Start with a black screen
        blackscreen.blocksRaycasts = true;
    }

    public void FadeIn(float duration)
    {
        Run(FadeInCanvas(blackscreen, duration));
    }

    public void FadeOut(float duration)
    {
        Run(FadeOutCanvas(blackscreen, duration));
    }

    void Run(IEnumerator routine)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(routine);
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
        fadeshit.blocksRaycasts = false;
        fadeshit.interactable = false;
    }

    IEnumerator FadeInCanvas(CanvasGroup fadeshit, float time)
    {
        float elapsedTime = 0f;
        float startAlpha = fadeshit.alpha;
        fadeshit.blocksRaycasts = true;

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
