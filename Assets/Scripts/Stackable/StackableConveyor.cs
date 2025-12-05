using DG.Tweening;
using Scripts.Player;
using UnityEngine;

namespace Scripts.Stackable
{
    // TODO: need refactor
    public class StackableConveyor : MonoBehaviour
    {
        [SerializeField] private StackableContainer _stackableContainer;
        [SerializeField] private Transform _targetTransform;
        [SerializeField] private PlayerDetector _playerDetector;

        [SerializeField] private float _conveyorTransferDuration = 0.5f;
        [SerializeField] private float _conveyorToLaunchPadDuration = 0.5f;
        [SerializeField] private float _conveyorToLaunchPadJump = 0.5f;

        [SerializeField] private Transform _launcherTransform;
        [SerializeField] private Transform _launcherContainerTransform;

        [SerializeField] private Transform _launcherBottomPoint;
        [SerializeField] private Transform _launcherTopPoint;
        
        [SerializeField] private float _launchDuration = 0.2f;
        [SerializeField] private float _unlaunchDuration = 0.5f;

        [SerializeField] private StackableDeliveryLine _deliveryLine;
        
        private bool _isProcessing = false;

        private Sequence _sequence;

        private void Transport(IStackableItem stackableItem)
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            stackableItem.RootTransform.SetParent(_launcherTransform);
            
            _sequence.Append(stackableItem.RootTransform.DOMove(_targetTransform.position, _conveyorTransferDuration));
            _sequence.Append(stackableItem.RootTransform.DOLocalJump(_launcherContainerTransform.localPosition, _conveyorToLaunchPadJump, 
                1, _conveyorToLaunchPadDuration));
            
            _sequence.Append(_launcherTransform.DOMove(_launcherTopPoint.position, _launchDuration).OnComplete(() =>
            {
                _deliveryLine.StackableContainer.TryEnqueue(stackableItem);
            }));
            
            _sequence.Append(_launcherTransform.DOMove(_launcherBottomPoint.position, _unlaunchDuration));

            _sequence.OnComplete(() =>
            {
                _isProcessing = false;
            });
        }

        private bool CanProcess()
        {
            if (!_playerDetector.IsPlayerDetected)
                return false;

            if (_deliveryLine.State != StackableDeliveryLine.EState.Idle)
                return false;
            
            if (_stackableContainer.IsEmpty)
                return false;

            if (_deliveryLine.StackableContainer.IsFull)
                return false;

            if (_isProcessing)
                return false;

            return true;
        }
        
        private void Update()
        {
            if (!CanProcess())
                return;
            
            _isProcessing = true;
            
            bool canDequeue = _stackableContainer.TryDequeueFirst(out var stackableItem);

            if (!canDequeue)
            {
                _isProcessing = false;
                return;
            }
            
            Transport(stackableItem);
        }
    }
}