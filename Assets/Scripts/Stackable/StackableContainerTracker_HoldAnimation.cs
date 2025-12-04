using Scripts.Animation;
using Scripts.ContextSystem;
using UnityEngine;

namespace Scripts.Stackable
{
    public class StackableContainerTracker_HoldAnimation : ContextScript
    {
        private StackableContainer _stackableContainer { get; }
        private Animator _animator { get; }
        
        public StackableContainerTracker_HoldAnimation(StackableContainer stackableContainer, Animator animator) : base(true)
        {
            _stackableContainer = stackableContainer;
            _animator = animator;
        }

        public override void Update()
        {
            if (!_stackableContainer.IsEmpty)
            {
                _animator.SetBool(AnimatorParams.IS_HOLDING, true);
            }
        }
    }
}