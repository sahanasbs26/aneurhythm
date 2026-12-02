using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Contains functions to spawn, despawn, and update positions of beats.
/// Should be a child of the SongManager prefab.
/// GameObject should also have a BeatPool attached. 
/// </summary>
public class Lane : MonoBehaviour
{
    public Beat beatPrefab;
    public RectTransform parent;
    
    //!Set via BeatManager
    [NonSerialized] public float beatSpacingFraction;
    [SerializeField] Vector2 startPos;
    [SerializeField] Vector2 endPos;
    Queue<Beat> queue;
    BeatPool pool;

    bool showBeat = true;

    void Awake()
    {
        if (beatPrefab == null) { Debug.LogError("Error in Lane: beatPrefab not assigned"); return; }
        if (parent == null) { Debug.LogError("Error in Lane: parent not assigned"); return; }
        if (startPos == null) { Debug.LogError("Error in Lane: startPos not assigned"); return; }
        if (endPos == null) { Debug.LogError("Error in Lane: endPos not assigned"); return; }
        queue = new Queue<Beat>();
        pool = GetComponent<BeatPool>();
    }

    public bool IsEmpty()
    {
        return queue == null || queue.Count == 0;
    }

    public Beat Peek()
    {
        if (IsEmpty()) return null;
        return queue.Peek();
    }

    /// <summary>
    /// Returns beat spacing in canvas pixel units. 
    /// </summary>
    /// <returns></returns>
    public float GetRawSpacing()
    {
        return beatSpacingFraction * (endPos - startPos).magnitude;
    }

    public void SetBeatVisibility(bool showBeat)
    {
        this.showBeat = showBeat;
        foreach (Beat beat in queue)
        {
            beat.GetComponent<Image>().enabled = showBeat;
        }
    }

    /// <summary>
    /// Returns the closest beat, including negative positions.
    /// Returns null if queue is empty.
    /// </summary>
    /// <param name="currentBeat">Position in song in beats</param>
    public Beat Nearest(double currentBeat)
    {
        if (IsEmpty()) return null;
        Beat nearest = queue.Peek();
        double closestDistance = nearest.positionInBeats - currentBeat;
        foreach (Beat beat in queue)
        {
            double distance = beat.positionInBeats - currentBeat;
            if (Math.Abs(distance) < Math.Abs(closestDistance))
            {
                nearest = beat;
                closestDistance = distance;
            }
        }
        return nearest;
    }

    /// <summary>
    /// Moves beat along its track from startPos to endPos.
    /// </summary>
    /// <param name="currentBeat">Current time in beats</param>
    public void UpdatePos(double currentBeat, double audioDelayBeats)
    {
        foreach (Beat beat in queue)
        {
            beat.rectTransform.anchoredPosition = 
                endPos + 
                (startPos - endPos) * 
                ((float)(beat.positionInBeats + audioDelayBeats - currentBeat) * beatSpacingFraction);
        }
    }

    /// <summary>
    /// Spawns and adds a beat object to the provided player's queues.
    /// </summary>
    public void Enqueue(double position)
    {
        Beat beat = pool.Get();
        beat.positionInBeats = position;
        beat.gameObject.GetComponent<Image>().enabled = showBeat;
        queue.Enqueue(beat);
    }

    /// <summary>
    /// Dequeues beat, plays the beat's hit animation, then releases after animation finishes.
    /// </summary>
    public void HitDequeue()
    {
        if (IsEmpty()) return;
        Beat beat = queue.Dequeue();
        beat.animator.SetTrigger(beat.hitTriggerName);
        StartCoroutine(ScheduledRelease(beat, beat.hitClipLength));
    }

    public void Dequeue()
    {
        if (IsEmpty()) return;
        pool.Release(queue.Dequeue());
    }

    public void MissDequeue()
    {
        if (IsEmpty()) return;
        Beat beat = queue.Dequeue();
        StartCoroutine(FadeRelease(beat, beat.fadeDuration));
    }

    public void FadeBeat(Beat beat, float time)
    {
        if (beat.isFading) return;
        beat.isFading = true;
        StartCoroutine(Fade(beat, time));
    }

    IEnumerator Fade(Beat beat, float time)
    {
        float elapsedTime = 0;
        while (elapsedTime < time)
        {
            float t = elapsedTime / time;
            beat.SetOpacity(1 - t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        yield return null;
    }

    public IEnumerator FadeRelease(Beat beat, float time)
    {
        float elapsedTime = 0;
        while (elapsedTime < time)
        {
            float t = elapsedTime / time;
            beat.SetOpacity(1 - t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        pool.Release(beat);
        yield return null;
    }

    IEnumerator ScheduledRelease(Beat beat, float time)
    {
        yield return new WaitForSeconds(time);
        pool.Release(beat);
        yield return null;
    }

    /// <summary>
    /// Dequeues all beats
    /// </summary>
    public void Clear()
    {
        while (!IsEmpty())
        {
            pool.Release(queue.Dequeue());
        }
    }
}