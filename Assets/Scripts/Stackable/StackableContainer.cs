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
        [SerializeField] private float _updatePositionDuration = 0.1f;
        [SerializeField] private float _jumpAmount = 2;

        [SerializeField] private bool _disableItemColliders = true;
        
        public bool IsFull => _stackableItems.Count >= Capacity;
        public bool IsEmpty => _stackableItems.Count == 0;

        public int Count => _stackableItems.Count;

        private List<IStackableItem> _stackableItems = new();

        private Sequence _sequence;

        private Sequence _allStackableSequence;

        public bool TryAdd(IStackableItem item, Action onCompletedCallback = null)
        {
            if (IsFull)
                return false;

            if (_targetItemType != EStackableItemType.None && _targetItemType != item.StackableItemType)
                return false;
            
            var targetPos = _startPoint.localPosition + (Vector3.up * (item.Size * _stackableItems.Count));

            if(_disableItemColliders)
                item.DisableCollision();
            
            _stackableItems.Add(item);
            item.OwnerStackableContainer = this;
            
            item.RootTransform.SetParent(_containerTransform);
            
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            _sequence.Append(item.RootTransform.DOLocalRotate(Vector3.zero, _itemMoveDuration));
            _sequence.Join(item.RootTransform.DOLocalJump(targetPos, _jumpAmount, 1, _itemMoveDuration));
            
            _sequence.OnComplete(() =>
            {
                onCompletedCallback?.Invoke();
            });

            _sequence.Play();
            
            return true;
        }

        public bool TryRemove(out IStackableItem stackableItem)
        {
            stackableItem = default;
            
            if (IsEmpty)
                return false;

            stackableItem = _stackableItems[^1];

            stackableItem.OwnerStackableContainer = null;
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
                _allStackableSequence.Append(stackableItem.RootTransform.DOLocalMoveY(pos.y - stackableItem.Size, _updatePositionDuration));
            }
        }
        
        public bool TryRemoveFirst(out IStackableItem stackableItem)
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

        public bool TryRemoveThis(IStackableItem stackableItem)
        {
            if (IsEmpty)
                return false;

            int index = _stackableItems.IndexOf(stackableItem);

            if (index == -1)
                return false;
            
            _stackableItems.RemoveAt(index);
            
            stackableItem.EnableCollision();
            stackableItem.RootTransform.SetParent(null);

            UpdateAllStackablePositions();
            
            return true;
        }

        public List<IStackableItem> DequeueAll()
        {
            List<IStackableItem> items = new();

            foreach (var item in _stackableItems)
            {            
                item.EnableCollision();
                item.RootTransform.SetParent(null);
                items.Add(item);
            }
            
            _stackableItems.Clear();
            
            return items;
        }
    }
}