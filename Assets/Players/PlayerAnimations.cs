using UnityEngine;

public abstract class PlayerAnimations : MonoBehaviour
{
    [SerializeField] protected Animator animator;
    [SerializeField] protected AnimationClip walkClip;

    public abstract void WalkForDuration(float duration);
}
