using System.Collections;
using UnityEngine;

/// <summary>
/// Attached to a player as a playerAnimations object.
/// </summary>
public class FinchAnimations : PlayerAnimations
{

    Coroutine idleTriggerTimer;
    [SerializeField] float timeToIdle = 3.0f;

    /// <summary>
    /// Plays the walk animation for the specified duration. Walk is a jump.
    /// </summary>
    /// <param name="animationTrigger"></param>
    /// <param name="duration"></param>
    public override void WalkForDuration(float duration)
    {
        //Debug.Log("Triggered animation");
        float speed = walkClip.length / duration;
        animator.SetFloat(Finch.Walking_AnimSpeed, speed);
        animator.SetTrigger(Finch.Walking_Trigger);
        if (idleTriggerTimer != null)
        {
            StopCoroutine(idleTriggerTimer);
        }
        idleTriggerTimer = StartCoroutine(TriggerIdle(timeToIdle));
    }

    public IEnumerator TriggerIdle(float duration)
    {
        yield return new WaitForSeconds(timeToIdle);
        animator.SetTrigger(Finch.Idle_Trigger);
        yield return null;
    }
}

public static class Finch
{
    public const string Idle = "Finch_Walking_Idle_Anim";
    public const string Idle_Trigger = "IdleTrigger";
    public const string Flying = "Finch_Flying_Anim";
    public const string Walking = "Finch_Walking_Anim";
    public const string Walking_AnimSpeed = "WalkSpeed";
    public const string Walking_Trigger = "WalkTrigger";
    public const string Bind = "Finch_Bind_Anim";
    public const string Peck = "Finch_Walking_Peck_Anim";
}
