using System.Collections;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] Vector3 rotation = new Vector3(35, 45, 0);
    [SerializeField] Vector3 focusPosition = Vector3.zero;
    [SerializeField] float cameraDistance = 10.0f;
    [SerializeField] float shakeDuration = 0.1f;
    [SerializeField] float shakeMagnitude = 0.5f;
    [SerializeField] AnimationCurve shakeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    Coroutine screenShakeCoroutine;

    void OnValidate()
    {
        SetPosition();
    }

    [ContextMenu("Set Position")]
    void SetPosition()
    {
        Quaternion rotationTransform = Quaternion.Euler(rotation);
        transform.localRotation = Quaternion.Euler(rotation);
        transform.localPosition = focusPosition - rotationTransform * Vector3.forward * cameraDistance;
    }

    public void ScreenShake()
    {
        if (screenShakeCoroutine != null) return;
        screenShakeCoroutine = StartCoroutine(Shake(shakeDuration, shakeMagnitude));
    }

    public IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 originalPosition = transform.position;

        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            Vector3 delta = new Vector3(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
            delta *= shakeCurve.Evaluate(elapsedTime / duration) * magnitude;
            transform.position = originalPosition + delta;
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPosition;
        screenShakeCoroutine = null;
        yield return null;
    }
}
