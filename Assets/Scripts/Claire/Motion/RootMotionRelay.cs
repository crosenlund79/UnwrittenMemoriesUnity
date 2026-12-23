// Reused unchanged from Naughty (M003 Motion Lab, FrogBox Games).
using UnityEngine;

namespace Naughty.Motion
{
    /// <summary>Receives root motion on the Animator's GameObject and hands it to the <see cref="MotionPlayer"/>.</summary>
    [DisallowMultipleComponent]
    public class RootMotionRelay : MonoBehaviour
    {
        public MotionPlayer player;
        Animator _animator;

        void OnAnimatorMove()
        {
            if (!_animator) _animator = GetComponent<Animator>();
            if (player && player.isActiveAndEnabled) player.OnAnimatorMoved(_animator.deltaPosition, _animator.deltaRotation);
        }
    }
}
