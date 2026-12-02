using System;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 
/// </summary>
[Serializable]
public class Beat : MonoBehaviour
{
    public double positionInBeats;
    [NonSerialized] public RectTransform rectTransform;
    [SerializeField] public Animator animator;
    [SerializeField] public string hitTriggerName = "Hit";
    [SerializeField] public float fadeDuration = 0.15f;
    [SerializeField] AnimationClip hitAnimationClip;
    [NonSerialized] public float hitClipLength = 0;
    [NonSerialized] public Image image;
    [NonSerialized] public bool isFading = false;

    void Awake()
    {
        hitClipLength = hitAnimationClip.length;
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        isFading = false;
    }

    public void SetOpacity(float opacity)
    {
        Color current = image.color;
        current.a = Mathf.Clamp01(opacity);
        image.color = current;
    }
}

/// <summary>
/// Holds minimal beat data for all beats to be constantly updated by beatManager
/// </summary>
[Serializable]
public struct BeatData
{
    public double positionInBeats;
    public bool isPlayer2;

    public BeatData(double positionInBeats, bool isPlayer2)
    {
        this.positionInBeats = positionInBeats;
        this.isPlayer2 = isPlayer2;
    }
}
