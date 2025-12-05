using System;
using System.Collections.Generic;
using Scripts.Physics;
using UnityEngine;

namespace Scripts.Stackable
{
    public class StackableCollector : MonoBehaviour
    {
        [SerializeField] private StackableContainer _stackableContainer;

        private Queue<IStackableItem> _detectedItems = new();

        private bool _isProcessing = false;
        
        private void OnTriggerEnter(Collider other)
        {
            var rootTransformProvider = other.GetComponent<RootTransformProvider>();

            if (rootTransformProvider == null)
                return;

            var stackableItem = rootTransformProvider.RootTransform.GetComponent<IStackableItem>();

            if (stackableItem == null)
                return;

            if (_stackableContainer.IsFull)
                return;

            _detectedItems.Enqueue(stackableItem);
        }

        private void Collect(IStackableItem stackableItem)
        {
            _isProcessing = true;
            
            _stackableContainer.TryEnqueue(stackableItem, () =>
            {
                _isProcessing = false;
            });
        }

        private void Update()
        {
            if (_isProcessing)
                return;
            
            if (_detectedItems.Count == 0)
                return;

            var stackableItem = _detectedItems.Dequeue();
            
            Collect(stackableItem);
        }
    }
}