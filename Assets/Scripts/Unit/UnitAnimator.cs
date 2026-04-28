using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UnitAnimator : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    public void SetStateIdle(bool value)
    {
        _animator.SetBool(UnitRenderer.State.Idle, value);
    }

    public void SetStateRun(bool value)
    {
        _animator.SetBool(UnitRenderer.State.Run, value);
    }

    public void RunStateGather()
    {
        _animator.SetTrigger(UnitRenderer.State.GatherObject);
    }
}