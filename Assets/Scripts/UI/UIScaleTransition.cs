using UnityEngine;
using System.Collections;

public class UIScaleTransition : MonoBehaviour
{
    public float duration = 0.2f;

    public void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(Scale(Vector3.zero, Vector3.one));
    }

    IEnumerator Scale(Vector3 from, Vector3 to)
    {
        float t = 0;
        transform.localScale = from;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;

            transform.localScale = Vector3.Lerp(from, to, t / duration);
            yield return null;
        }

        transform.localScale = to;
    }
}
