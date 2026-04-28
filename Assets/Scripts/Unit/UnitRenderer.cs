using UnityEngine;

public static class UnitRenderer
{
    public static class State
    {
        public static readonly int Idle = Animator.StringToHash(nameof(Idle));
        public static readonly int Run = Animator.StringToHash(nameof(Run));
        public static readonly int GatherObject = Animator.StringToHash(nameof(GatherObject));
    }
}