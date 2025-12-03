using DG.Tweening;
using UnityEngine;

namespace Scripts.Stackable
{
    // TODO: need refactor
    public class StackableTruck : MonoBehaviour
    {
        public enum EState
        {
            Idle = 0,
            Transporting = 1,
            Delivering = 2,
            ComingBack = 3,
        }
        
        [field: SerializeField] public StackableContainer StackableContainer { get; private set; }

        [SerializeField] private StackableContainer _stackableContainerTarget;

        [SerializeField] private Transform _truckTransform;

        [SerializeField] private Transform _startTransform;
        [SerializeField] private Transform _targetTransform;

        [Min(0.1f)][SerializeField] private float _deliverDuration;
        
        public EState State { get; private set; }

        private bool _isDeliverProcessing = false;

        private void TransportAll()
        {
            State = EState.Transporting;
            
            _truckTransform.DOMove(_targetTransform.position, _deliverDuration).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                State = EState.Delivering;
            });
        }

        private void ComeBack()
        {
            State = EState.ComingBack;

            _truckTransform.DOMove(_startTransform.position, _deliverDuration).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                State = EState.Idle;
            });
        }

        private void Update()
        {
            // if (!StackableContainer.IsFull)
            //     return;
            //
            // if (State == EState.Transporting || State == EState.ComingBack)
            // {
            //     return;
            // }
            //
            // if (State == EState.Delivering && !_isDeliverProcessing)
            // {
            //     StackableContainer.TryDequeue(out var stackableItem);
            //
            //     _isDeliverProcessing = true;
            //     
            //     _stackableContainerTarget.TryEnqueue(stackableItem, () =>
            //     {
            //         _isDeliverProcessing = false;
            //
            //         if (StackableContainer.IsEmpty)
            //         {
            //             ComeBack();
            //         }
            //     });
            //     
            //     return;
            // }
            //
            // TransportAll();
        }
    }
}