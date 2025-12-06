using System;
using Scripts.Core;
using Scripts.Physics;
using UnityEngine;

namespace Scripts.UnlockableSystem
{
    public class UnlockableDetector : MonoBehaviour, IInitializableComponent
    {
        [SerializeField] private CollisionChecker_Unity _collisionCheckerUnity;

        public bool IsInitialized { get; set; }

        private CollisionChecker _collisionChecker;

        public UnlockableContentBase CurrentUnlockable { get; private set; }

        public Action<UnlockableContentBase> OnUnlockableEntered;
        public Action<UnlockableContentBase> OnUnlockableExited;

        public void Initialize()
        {
            if (IsInitialized)
                return;

            IsInitialized = true;

            _collisionChecker = new CollisionChecker(_collisionCheckerUnity);

            _collisionChecker.OnTriggerEnter += OnEnter;
            _collisionChecker.OnTriggerExit += OnExit;
        }

        private void OnDestroy()
        {
            _collisionChecker.OnTriggerEnter -= OnEnter;
            _collisionChecker.OnTriggerExit -= OnExit;
        }

        private void OnEnter(Collider obj)
        {
            var unlockable = obj.GetComponent<UnlockableContentBase>();

            if (unlockable == null)
                return;

            CurrentUnlockable = unlockable;
            OnUnlockableEntered?.Invoke(unlockable);
        }

        private void OnExit(Collider obj)
        {
            var unlockable = obj.GetComponent<UnlockableContentBase>();

            if (unlockable == null)
                return;

            if (unlockable != CurrentUnlockable)
                return;

            OnUnlockableExited?.Invoke(CurrentUnlockable);
            CurrentUnlockable = null;
        }
    }
}