using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class HitOverlay : MonoBehaviour
{


    [Header("Others")]
    Coroutine hitFlashCoroutine;
    Image hitOverlay;
    [SerializeField] float hitOverlayDuration = 0.1f;
    [SerializeField] AnimationCurve hitOverlayCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] Color player1HitColor = Color.softRed;
    [SerializeField] Color player2HitColor = Color.blueViolet;

    void Awake()
    {
        hitOverlay = GetComponent<Image>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetOpacity(0);
    }

    void SetOpacity(float value)
    {
        Color current = hitOverlay.color;
        current.a = value;
        hitOverlay.color = current;
    }

    void SetToColorOpacity(Color color, float value)
    {
        Color current = color;
        current.a = value;
        hitOverlay.color = current;
    }

    public void OnHit(PlayerManager.PlayerID player)
    {
        if (hitFlashCoroutine != null) return;
        Color color = player == PlayerManager.PlayerID.P1 ? player1HitColor : player2HitColor;
        hitFlashCoroutine = StartCoroutine(HitOverlayFlash(color, hitOverlayDuration));
    }

    public IEnumerator HitOverlayFlash(Color color, float duration)
    {
        SetToColorOpacity(color, 0);
        
        Debug.Log("Started hit coroutine");

        float elapsedTime = 0;
        while(elapsedTime < duration)
        {
            SetOpacity(hitOverlayCurve.Evaluate(elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        SetOpacity(0);
        hitFlashCoroutine = null;
        yield return null;
    }
}
