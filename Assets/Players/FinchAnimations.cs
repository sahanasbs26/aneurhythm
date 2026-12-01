using UnityEngine;

/// <summary>
/// Attached to a player as a playerAnimations object.
/// </summary>
public class FinchAnimations : PlayerAnimations
{

    /// <summary>
    /// Plays the walk animation for the specified duration. Walk is a jump.
    /// </summary>
    /// <param name="animationTrigger"></param>
    /// <param name="duration"></param>
    public override void WalkForDuration(float duration)
    {
        Debug.Log("Triggered animation");
        float speed = walkClip.length / duration;
        animator.SetFloat(Finch.Walking_AnimSpeed, speed);
        animator.SetTrigger(Finch.Walking_Trigger);
    }
}

public static class Finch
{
    public const string Idle = "Finch_Walking_Idle_Anim";
    public const string Flying = "Finch_Flying_Anim";
    public const string Walking = "Finch_Walking_Anim";
    public const string Walking_AnimSpeed = "WalkSpeed";
    public const string Walking_Trigger = "WalkTrigger";
    public const string Bind = "Finch_Bind_Anim";
    public const string Peck = "Finch_Walking_Peck_Anim";
}
