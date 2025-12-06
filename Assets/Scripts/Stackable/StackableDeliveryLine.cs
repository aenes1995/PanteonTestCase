using System.Collections;
using DG.Tweening;
using Scripts.ContextSystem;
using Scripts.Core;
using Scripts.InGameItem;
using Scripts.Pooling;
using UnityEngine;

namespace Scripts.Stackable
{
    public class StackableDeliveryLine : MonoBehaviour, IInitializableComponent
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

        [SerializeField] private Transform _itemThrowPoint;
        [SerializeField] private float _itemThrowDuration = 0.5f;
        [SerializeField] private float _itemThrowJump = 2;
        
        public EState State { get; private set; }
        
        public bool IsInitialized { get; set; }

        private DeliveredLuggageTracker _deliveredLuggageTracker;

        private WaitForSeconds _routineDelay = new WaitForSeconds(0.4f);

        private GameObjectPool_Luggage _gameObjectPoolLuggage;
        
        public void Initialize()
        {
            if (IsInitialized)
                return;

            IsInitialized = true;

            Context.Container_Singleton.TryGetObject(out _deliveredLuggageTracker);
            Context.Container_Singleton.TryGetObject(out _gameObjectPoolLuggage);
        }
        
        private IEnumerator SendRoutine()
        {
            var items = StackableContainer.DequeueAll();

            for (int i = items.Count - 1; i >= 0; i--)
            {
                var item = items[i];

                _deliveredLuggageTracker.Increase();
                item.RootTransform.DOJump(_itemThrowPoint.position, _itemThrowJump, 1, _itemThrowDuration).OnComplete(() =>
                {
                    _gameObjectPoolLuggage.Dealloc(item.RootTransform.gameObject);
                });
                
                yield return _routineDelay;
            }
            
            ComeBack();
        }
        
        private void TransportAll()
        {
            State = EState.Transporting;

            _truckTransform.DOMove(_targetTransform.position, _deliverDuration).SetEase(Ease.InOutSine)
                .OnComplete(onArrived);

            void onArrived()
            {
                State = EState.Delivering;
                StartCoroutine(SendRoutine());
            }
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
            if (State == EState.Idle && StackableContainer.IsFull)
            {
                TransportAll();
            }
        }
    }
}