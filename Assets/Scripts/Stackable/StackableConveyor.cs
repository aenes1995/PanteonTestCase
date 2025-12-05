using DG.Tweening;
using UnityEngine;

namespace Scripts.Stackable
{
    // TODO: need refactor
    public class StackableConveyor : MonoBehaviour
    {
        [SerializeField] private StackableContainer _stackableContainer;
        [SerializeField] private Transform _targetTransform;

        [SerializeField] private float _duration = 0.5f;
        [SerializeField] private float _duration_2 = 0.5f;

        [SerializeField] private Transform _launcherTransform;
        [SerializeField] private Transform _launcherTopTransform;

        [SerializeField] private Transform _launcherStartTransform;
        [SerializeField] private Transform _launcherEndTransform;
        
        [SerializeField] private float _launchDuration = 0.2f;
        [SerializeField] private float _unlaunchDuration = 0.5f;

        [SerializeField] private StackableTruck _truck;
        
        private bool _isProcessing = false;

        private Sequence _sequence;

        private void Transport(IStackableItem stackableItem)
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            stackableItem.RootTransform.SetParent(_launcherTransform);

            _sequence.Append(stackableItem.RootTransform.DOMove(_targetTransform.position, _duration));
            _sequence.Append(stackableItem.RootTransform.DOMove(_launcherTopTransform.position, _duration_2));
            
            _sequence.Append(_launcherTransform.DOMove(_launcherEndTransform.position, _launchDuration).OnComplete(() =>
            {
                _truck.StackableContainer.TryEnqueue(stackableItem);
            }));
            
            _sequence.Append(_launcherTransform.DOMove(_launcherStartTransform.position, _unlaunchDuration));

            _sequence.OnComplete(() =>
            {
                _isProcessing = false;
            });
        }
        
        private void Update()
        {
            if (_stackableContainer.IsEmpty)
                return;

            if (_truck.StackableContainer.IsFull)
                return;

            if (_isProcessing)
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