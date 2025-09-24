using UnityEngine;


public class ScrollAnimator : MonoBehaviour
{
    public RectTransform target;
    public float openDuration = 0.8f;
    public float closeDuration = 0.5f;
    public float closedHeight = 80f;

    float fullHeight;
    bool opened;

    void Awake()
    {
        if (target == null) target = GetComponent<RectTransform>();
        fullHeight = target.sizeDelta.y <= 0 ? 600f : target.sizeDelta.y;
        target.sizeDelta = new Vector2(target.sizeDelta.x, closedHeight);
        opened = false;
    }

    public void Open()
    {
        if (opened) return;
        opened = true;
        StopAllCoroutines();
        StartCoroutine(AnimateHeight(target.sizeDelta.y, fullHeight, openDuration));
    }

    public void Close()
    {
        if (!opened) return;
        opened = false;
        StopAllCoroutines();
        StartCoroutine(AnimateHeight(target.sizeDelta.y, closedHeight, closeDuration));
    }

    System.Collections.IEnumerator AnimateHeight(float from, float to, float dur)
    {
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.SmoothStep(0, 1, t / dur);
            float h = Mathf.Lerp(from, to, k);
            target.sizeDelta = new Vector2(target.sizeDelta.x, h);
            yield return null;
        }
        target.sizeDelta = new Vector2(target.sizeDelta.x, to);
    }
}

