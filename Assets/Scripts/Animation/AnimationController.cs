using System;
using UnityEngine;

namespace Enhancer.Animation
{
    public class AnimationController
    {
        public Animator Animator { get; }
        
        private float _animationSpeed = 1f;
        private float _animatorSpeed = 1f;

        public Enum CurrentAnimationID { get; private set; }

        public AnimationController(Animator animator)
        {
            Animator = animator;
        }

        public Transform AnimatorTransform => Animator.transform;
        
        public void PlayAnimation(Enum animationID, int layerIndex = 0, float speed = 1,
            float transitionDuration = 0.1f, float timeOffset = 0, float normalizedTransitionTime = 0, bool hasRootMotion = false)
        {
            _animationSpeed = speed;
            Animator.speed = _animationSpeed * _animatorSpeed;

            if (layerIndex < 0)
                layerIndex = 0;

            CurrentAnimationID = animationID;

            Animator.applyRootMotion = hasRootMotion;
            Animator.CrossFadeInFixedTime(animationID.ToString(),
                transitionDuration,
                layerIndex,
                timeOffset,
                normalizedTransitionTime);
        }

        public void Pause()
        {
            Animator.speed = 0;
        }

        public void Unpause()
        {
            Animator.speed = _animatorSpeed;
        }

        public void StopAnimation()
        {
            Animator.StopPlayback();
            CurrentAnimationID = default;
        }

        public void PlayAnimationWithDuration(Enum animationID, float duration, int layerIndex = 0,
            float transitionDuration = 0.1f, float timeOffset = 0f, float normalizedTransitionTime = 0f, bool hasRootMotion = false)
        {
            if (animationID == default)
                return;


            if (!TryGetAnimationClip(animationID, out AnimationClip animationClip))
                return;


            float animationClipLength = animationClip.length;
            float speed = animationClipLength / duration;

            PlayAnimation(animationID, layerIndex, speed, transitionDuration, timeOffset,
                normalizedTransitionTime, hasRootMotion);
        }

        public void PlayAnimationWithDurationOffset(Enum animationID, float durationOffset,
            int layerIndex = 0,
            float transitionDuration = 0.1f, float timeOffset = 0f, float normalizedTransitionTime = 0f, bool hasRootMotion = false)
        {
            bool canGetAnimationClip = TryGetAnimationClip(animationID, out AnimationClip animationClip);

            if (!canGetAnimationClip)
                return;

            float animationClipLength = animationClip.length;

            float newAnimationClipLength = animationClipLength + durationOffset;

            if (newAnimationClipLength <= 0f)
                newAnimationClipLength = 0.1f;


            PlayAnimationWithDuration(animationID, newAnimationClipLength, layerIndex,
                transitionDuration, timeOffset, normalizedTransitionTime, hasRootMotion);
        }


        public void SetAnimatorSpeed(float value)
        {
            _animatorSpeed = value;
            Animator.speed = _animatorSpeed * _animationSpeed;
        }

        public void ResetAnimatorSpeed()
        {
            _animatorSpeed = 1f;
            Animator.speed = _animatorSpeed * _animationSpeed;
        }

        public bool TryGetAnimationClip(Enum animationID, out AnimationClip resultAnimationClip)
        {
            RuntimeAnimatorController runtimeAnimatorController = Animator.runtimeAnimatorController;
            AnimationClip[] animationClips = runtimeAnimatorController.animationClips;

            foreach (AnimationClip animationClip in animationClips)
            {
                if (animationClip.name != animationID.ToString())
                    continue;

                resultAnimationClip = animationClip;
                return true;
            }

            resultAnimationClip = null;
            return false;
        }

        public void SetFloat(string parameter, float value)
        {
            Animator.SetFloat(parameter, value);
        }

        public float GetFloat(string parameter)
        {
            return Animator.GetFloat(parameter);
        }

        public bool TryGetAnimationDuration(Enum animationID, out float duration)
        {
            duration = default;

            bool canGetAnimationClip = TryGetAnimationClip(animationID, out AnimationClip animationClip);

            if (canGetAnimationClip)
                duration = animationClip.length;
            
            return canGetAnimationClip;
        }

        public void EnableRootMotion()
        {
            Animator.applyRootMotion = true;
        }

        public void DisableRootMotion()
        {
            Animator.applyRootMotion = false;
        }

        public Transform GetAnimatedObjectTransform()
        {
            return Animator.transform;
        }
    }
}