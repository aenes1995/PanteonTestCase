using System;
using Scripts.Core;
using Scripts.UI;
using UnityEngine;

namespace Scripts.UnlockableSystem
{
    public abstract class UnlockableContentBase : MonoBehaviour, IInitializableComponent
    {
        [field: SerializeField] public Transform TargetTransform { get; private set; }
        
        [Min(0)][SerializeField] private int _targetResourceCount;

        [SerializeField] private WorldSpaceRadialFillerWidget _radialFillerWidget;

        public int RemainingResourceCount { get; private set; }
        public bool IsInitialized { get; set; }

        public void Initialize()
        {
            if (IsInitialized)
                return;

            IsInitialized = true;
            RemainingResourceCount = _targetResourceCount;

            _radialFillerWidget.Initialize(0, _targetResourceCount, 0);
            
            OnInitialized();
        }

        protected virtual void OnInitialized() { }

        protected abstract void OnProgressedHook(int resourceToAdd, Action<bool> onUnlockedCallback = null);

        protected abstract void OnUnlockedHook();
        
        private void OnProgressed(int resourceToAdd, Action<bool> onUnlockedCallback = null)
        {
            if (RemainingResourceCount <= 0)
            {
                onUnlockedCallback?.Invoke(false);
                return;
            }

            int oldRemaining = RemainingResourceCount;

            RemainingResourceCount -= resourceToAdd;
            RemainingResourceCount = Mathf.Max(RemainingResourceCount, 0);

            int usedAmount = oldRemaining - RemainingResourceCount;
            OnProgressedHook(usedAmount, onUnlockedCallback);

            if (RemainingResourceCount == 0)
            {
                
                _radialFillerWidget.SetTarget(_targetResourceCount - RemainingResourceCount, () =>
                {
                    _radialFillerWidget.Hide();
                    OnUnlockedHook();
                    onUnlockedCallback?.Invoke(true);
                });
            }
            else
            {
                onUnlockedCallback?.Invoke(false);
            }
        }

        public void Progress(int resourceToAdd, Action<bool> onUnlockedCallback = null)
        {
            if (resourceToAdd <= 0 || RemainingResourceCount == 0)
            {
                onUnlockedCallback?.Invoke(false);
                return;
            }

            OnProgressed(resourceToAdd, onUnlockedCallback);
        }
    }
}
