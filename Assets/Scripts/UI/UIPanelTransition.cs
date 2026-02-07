using UnityEngine;
using System.Collections;

public class UIPanelTransition : MonoBehaviour
{
    CanvasGroup group;
    public float fadeDuration = 0.25f;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(Fade(0, 1));
    }

    public void Hide()
    {
        StartCoroutine(Fade(1, 0));
    }

    IEnumerator Fade(float from, float to)
    {
        float t = 0;
        group.alpha = from;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }

        group.alpha = to;

        if (to == 0)
            gameObject.SetActive(false);
    }
    
}
