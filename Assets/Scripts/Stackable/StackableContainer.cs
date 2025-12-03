using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Scripts.Stackable
{
    public class StackableContainer : MonoBehaviour
    {
        [field: Min(1)]
        [field: SerializeField]
        public int Capacity { get; private set; } = 5;

        [Min(0)] [SerializeField] private float _offsetY = 1;

        [SerializeField] private Transform _containerTransform;
        [SerializeField] private Transform _startPoint;

        [SerializeField] private Animator _animator;

        [SerializeField] private float _itemMoveDuration = 0.2f;
        [SerializeField] private float _jumpAmount = 2;
        
        public bool IsFull => _stackableItems.Count >= Capacity;
        public bool IsEmpty => _stackableItems.Count == 0;

        private List<StackableItem> _stackableItems = new();

        private Sequence _sequence;

        private Sequence _allStackableSequence;

        public bool TryEnqueue(StackableItem item, Action onCompletedCallback = null)
        {
            if (IsFull)
                return false;
            
            var targetPos = _startPoint.localPosition + (Vector3.up * (_offsetY * _stackableItems.Count));

            item.DisableCollision();
            _stackableItems.Add(item);
            
            
            item.transform.SetParent(_containerTransform);
            
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            _sequence.Append(item.transform.DOLocalRotate(Vector3.zero, _itemMoveDuration));
            _sequence.Join(item.transform.DOLocalMoveX(targetPos.x, _itemMoveDuration).SetEase(Ease.InOutSine));
            _sequence.Join(item.transform.DOLocalMoveZ(targetPos.z, _itemMoveDuration).SetEase(Ease.InOutSine));
            _sequence.Join(item.transform.DOLocalMoveY(targetPos.y + _jumpAmount, _itemMoveDuration / 2).SetEase(Ease.OutSine));
            _sequence.Append(item.transform.DOLocalMoveY(targetPos.y, _itemMoveDuration / 2).SetEase(Ease.InSine));
            
            _sequence.OnComplete(() =>
            {
                onCompletedCallback?.Invoke();
            });
            
            return true;
        }

        public bool TryDequeue(out StackableItem stackableItem)
        {
            stackableItem = default;
            
            if (IsEmpty)
                return false;

            stackableItem = _stackableItems[^1];
            
            _stackableItems.RemoveAt(_stackableItems.Count - 1);
            
            stackableItem.EnableCollision();
            stackableItem.transform.SetParent(null);

            return true;
        }

        private void UpdateAllStackablePositions()
        {
            _allStackableSequence?.Kill();
            _allStackableSequence = DOTween.Sequence();

            foreach (var stackableItem in _stackableItems)
            {
                var pos = stackableItem.transform.localPosition;
                _allStackableSequence.Append(stackableItem.transform.DOLocalMoveY(pos.y - _offsetY, _itemMoveDuration));
            }
        }
        
        public bool TryDequeueFirst(out StackableItem stackableItem)
        {
            stackableItem = default;

            if (IsEmpty)
                return false;

            stackableItem = _stackableItems[0];
            _stackableItems.RemoveAt(0);
            
            stackableItem.EnableCollision();
            stackableItem.transform.SetParent(null);

            UpdateAllStackablePositions();
            
            return true;
        }

        private void Update()
        {
            if(_animator != null)
                _animator.SetBool("_isHolding", _stackableItems.Count != 0);
        }
    }
}