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
    public float speed = .25f;

    private Vector3 baseScale;
    private Coroutine pulseRoutine;

    void Start()
    {
        heartIndex = 0;
        heartImage.sprite = heartSprites[0];
        baseScale = transform.localScale;
    }


    void Update()
    {
        //Testing
        /*if (UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            OnBeat();
        }
        if (UnityEngine.InputSystem.Keyboard.current.bKey.wasPressedThisFrame)
        {
            OnLivesLost();
        }*/
    }

    private IEnumerator PulseOnce()
    {
        float elapsed = 0f;
        Vector3 targetScale = baseScale * pulseScale;

        while (elapsed < speed)
        {
            elapsed += Time.deltaTime;
            // Smooth curve from 0 -> 1 -> 0 over the duration
            float t = Mathf.Sin((elapsed / speed) * Mathf.PI);
            heartImage.transform.localScale = Vector3.Lerp(baseScale, targetScale, t);
            yield return null;
        }

        heartImage.transform.localScale = baseScale;
        pulseRoutine = null;
    }

    public void OnBeat()
    {
        if (heartImage != null)
        {
            if (pulseRoutine != null)
            {
                StopCoroutine(pulseRoutine);
            }
            pulseRoutine = StartCoroutine(PulseOnce());
        }
    }

    public void OnLivesLost()
    {
        if (heartImage != null && heartIndex < heartSprites.Length - 1)
        {
            heartImage.sprite = heartSprites[++heartIndex];
        }
    }
}
