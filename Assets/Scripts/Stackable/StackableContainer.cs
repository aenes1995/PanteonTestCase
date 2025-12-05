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

        [SerializeField] private EStackableItemType _targetItemType = EStackableItemType.None;
        
        [SerializeField] private Transform _containerTransform;
        [SerializeField] private Transform _startPoint;
        
        [SerializeField] private float _itemMoveDuration = 0.2f;
        [SerializeField] private float _jumpAmount = 2;
        
        public bool IsFull => _stackableItems.Count >= Capacity;
        public bool IsEmpty => _stackableItems.Count == 0;

        private List<IStackableItem> _stackableItems = new();

        private Sequence _sequence;

        private Sequence _allStackableSequence;

        public bool TryEnqueue(IStackableItem item, Action onCompletedCallback = null)
        {
            if (IsFull)
                return false;

            if (_targetItemType != EStackableItemType.None && _targetItemType != item.StackableItemType)
                return false;
            
            var targetPos = _startPoint.localPosition + (Vector3.up * (item.Size * _stackableItems.Count));

            item.DisableCollision();
            _stackableItems.Add(item);
            
            
            item.RootTransform.SetParent(_containerTransform);
            
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            _sequence.Append(item.RootTransform.DOLocalRotate(Vector3.zero, _itemMoveDuration));
            _sequence.Join(item.RootTransform.DOLocalMoveX(targetPos.x, _itemMoveDuration).SetEase(Ease.InOutSine));
            _sequence.Join(item.RootTransform.DOLocalMoveZ(targetPos.z, _itemMoveDuration).SetEase(Ease.InOutSine));
            _sequence.Join(item.RootTransform.DOLocalMoveY(targetPos.y + _jumpAmount, _itemMoveDuration / 2).SetEase(Ease.OutSine));
            _sequence.Append(item.RootTransform.DOLocalMoveY(targetPos.y, _itemMoveDuration / 2).SetEase(Ease.InSine));
            
            _sequence.OnComplete(() =>
            {
                onCompletedCallback?.Invoke();
            });
            
            return true;
        }

        public bool TryDequeue(out IStackableItem stackableItem)
        {
            stackableItem = default;
            
            if (IsEmpty)
                return false;

            stackableItem = _stackableItems[^1];
            
            _stackableItems.RemoveAt(_stackableItems.Count - 1);
            
            stackableItem.EnableCollision();
            stackableItem.RootTransform.SetParent(null);

            return true;
        }

        private void UpdateAllStackablePositions()
        {
            _allStackableSequence?.Kill();
            _allStackableSequence = DOTween.Sequence();

            foreach (var stackableItem in _stackableItems)
            {
                var pos = stackableItem.RootTransform.localPosition;
                _allStackableSequence.Append(stackableItem.RootTransform.DOLocalMoveY(pos.y - stackableItem.Size, _itemMoveDuration));
            }
        }
        
        public bool TryDequeueFirst(out IStackableItem stackableItem)
        {
            stackableItem = default;

            if (IsEmpty)
                return false;

            stackableItem = _stackableItems[0];
            _stackableItems.RemoveAt(0);
            
            stackableItem.EnableCollision();
            stackableItem.RootTransform.SetParent(null);

            UpdateAllStackablePositions();
            
            return true;
        }
    }
}