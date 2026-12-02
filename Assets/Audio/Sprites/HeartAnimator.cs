using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HeartAnimator : MonoBehaviour
{
    [SerializeField] private Image heartImage;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private Sprite[] heartSprites;
    private int heartIndex;
    public float pulseScale = 1.1f;
    public float pulseTime = .25f;

    private Vector3 baseScale;
    private Coroutine pulseRoutine;

    void Start()
    {
        OnStart();
    }

    public void OnStart()
    {        
        heartIndex = 0;
        heartImage.sprite = heartSprites[0];
        baseScale = transform.localScale;
            
    }

    private IEnumerator PulseOnce()
    {
        float elapsed = 0f;
        Vector3 targetScale = baseScale * pulseScale;

        while (elapsed < pulseTime)
        {
            elapsed += Time.deltaTime;
            // Smooth curve from 0 -> 1 -> 0 over the duration
            float t = Mathf.Sin((elapsed / pulseTime) * Mathf.PI);
            heartImage.transform.localScale = Vector3.Lerp(baseScale, targetScale, t);
            yield return null;
        }

        heartImage.transform.localScale = baseScale;
        pulseRoutine = null;
    }

    public void OnBeat(float timeUntilBeat)
    {
        if (heartImage != null)
        {
            if (pulseRoutine != null)
            {
                StopCoroutine(pulseRoutine);
            }
            pulseRoutine = StartCoroutine(SchedulePulse(Mathf.Max(timeUntilBeat - (pulseTime/2), 0))); //assumes pulse reaches peak at half its pulse));
        }
    }

    public IEnumerator SchedulePulse(float time)
    {
        yield return new WaitForSeconds(time);
        StartCoroutine(PulseOnce());
        yield return null;
    }

    public void OnLivesLost()
    {
        if (heartImage != null && heartIndex < heartSprites.Length - 1)
        {
            heartImage.sprite = heartSprites[++heartIndex];
        }
    }
}
