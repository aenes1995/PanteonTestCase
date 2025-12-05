using Scripts.Core;
using Scripts.Player;
using UnityEngine;

namespace Scripts.Stackable
{
    public class StackableTransferProcessor : MonoBehaviour, IInitializableComponent
    {
        [SerializeField] private StackableContainer _targetContainer;
        [SerializeField] private PlayerDetector _playerDetector;

        private StackableContainer _otherStackableContainer;

        private bool _isProcessing;
        
        public bool IsInitialized { get; set; }
        
        public void Initialize()
        {            
            if (IsInitialized)
                return;

            IsInitialized = true;
            
            _playerDetector.OnPlayerDetected += OnPlayerDetectedHook;
            _playerDetector.OnPlayerUndetected += OnPlayerUndetectedHook;
        }

        private void OnDestroy()
        {
            _playerDetector.OnPlayerDetected -= OnPlayerDetectedHook;
            _playerDetector.OnPlayerUndetected -= OnPlayerUndetectedHook;
        }

        private void OnPlayerDetectedHook(PlayerComponents playerComponents)
        {
            _otherStackableContainer = playerComponents.StackableContainer;
        }

        private void OnPlayerUndetectedHook()
        {
            _otherStackableContainer = null;
        }

        private void Collect(IStackableItem stackableItem)
        {
            bool canEnqueue = _targetContainer.TryEnqueue(stackableItem, () =>
            {
                _isProcessing = false;
            });

            if (!canEnqueue)
            {
                _isProcessing = false;
            }
        }

        private void Update()
        {
            if (_otherStackableContainer == null || _otherStackableContainer.IsEmpty)
                return;

            if (_targetContainer.IsFull)
                return;
            
            if (_isProcessing)
                return;

            _isProcessing = true;
            
            bool canRemove = _otherStackableContainer.TryDequeue(out var stackableItem);

            if (!canRemove)
            {
                _isProcessing = false;
                return;
            }
            
            Collect(stackableItem);
        }
    }
}