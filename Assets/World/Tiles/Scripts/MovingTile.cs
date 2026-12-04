using System.Collections;
using UnityEngine;

public class MovingTile : TileGroup
{
    [SerializeField] BeatManager beatManager;
    [SerializeField] SongManager songManager;

    [SerializeField] int patternLengthBeats;
    [SerializeField] float lookaheadBeats;

    [Tooltip("Time before pose change finishes where player can hop to the new connections")]
    [SerializeField] float stitchAnticipationTime;

    [Tooltip("Controls interpolation between poses")]
    [SerializeField] AnimationCurve animationCurve = AnimationCurve.EaseInOut(0, 0, 1f, 1f);
    int nextBeat;
    int patternIndex;
    int patternLoop;
    Pose[] beatPattern => _poses;

    protected override void GizmosDrawPoses()
    {
        foreach (Pose pose in _poses)
        {
            int colorIndex = pose.beat % beatManager.patternLengthBeats;
            if (colorIndex >= rainbow.Length)
            {
                Debug.LogWarning("MovingTile: Number of beats exceeds # of different hard coded pose colors");
                Gizmos.color = Color.bisque;
            }
            Gizmos.color = rainbow[colorIndex];
            GizmosDrawPose(pose);
        }
    }

    void Start()
    {
        OnStart();
    }

    public override void OnStart()
    {
        nextBeat = 0;
        patternIndex = 0;
        patternLoop = 0;
    }

    // Update is called once per frame
    void Update()
    {
        double delayBeats = CalibrationBeatManager.audioDelay / songManager.timePerBeat;
        double now = songManager.beatInSong;
        float timeUntilNextBeat = (float)(nextBeat - now + delayBeats);

        //Spawn the next beat in the pattern if it should be close to the edge of the screen
        if (timeUntilNextBeat <= lookaheadBeats)
        {
            ChangePose(patternIndex, timeUntilNextBeat * (float)songManager.timePerBeat);
            if (++patternIndex == beatPattern.Length)
            {
                patternLoop++;
                patternIndex = 0;
            }
            nextBeat = patternLoop * patternLengthBeats + beatPattern[patternIndex].beat;
        }
    }

    Coroutine lerpCoroutine = null;
    Vector3 currentDestination;
    Quaternion currentDestinationRotation;
    IEnumerator LerpToPose(int newIndex, float duration)
    {
        Pose pose = _poses[newIndex];
        currentDestination = PositionOf(pose);
        currentDestinationRotation = RotationOf(pose);

        transform.GetPositionAndRotation(out Vector3 p0, out Quaternion r0);
        Quaternion r1 = RotationOf(pose);
        Quaternion fullDR = r1 * Quaternion.Inverse(r0);
        Vector3 p1 = pivot + r1 * (PositionOf(pose) - pivot);

        //Extra change in position not associated with rotation about the pivot 
        Vector3 residual = p1 - (pivot + fullDR * (p0 - pivot));

        float elapsedTime = 0;
        bool hasStitched = false;

        while (elapsedTime < duration)
        {
            if ((duration - elapsedTime) < stitchAnticipationTime && !hasStitched)
            {
                //Debug.Log($"Changed stich at {duration - elapsedTime}");
                ChangeStitchPose(newIndex);
                hasStitched = true;
            }
            float rawT = Mathf.Clamp01(elapsedTime / duration);
            float t = animationCurve.Evaluate(rawT);

            Quaternion r = Quaternion.Lerp(r0, r1, t);
            Quaternion dr = r * Quaternion.Inverse(r0);
            transform.rotation = r;
            transform.position = pivot + dr * (p0 - pivot) + residual * t;

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        SetVisualPosition();
        lerpCoroutine = null;
        yield return null;
    }

    protected void ChangePose(int newIndex, float duration)
    {
        if (lerpCoroutine != null)
        {
            StopCoroutine(lerpCoroutine);
            transform.position = currentDestination;
            transform.rotation = currentDestinationRotation;
        } 
        lerpCoroutine = StartCoroutine(LerpToPose(newIndex, duration));
    }
}
