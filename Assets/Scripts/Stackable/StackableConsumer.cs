using System;
using Scripts.Physics;
using Scripts.Player;
using UnityEngine;

namespace Scripts.Stackable
{
    // TODO: need refactor
    public class StackableConsumer : MonoBehaviour
    {
        [SerializeField] private float _duration;
        [SerializeField] private StackableContainer _stackableContainer;

        private StackableContainer _otherStackableContainer;

        private bool _isProcessing = false;
        
        private void OnTriggerEnter(Collider other)
        {
            var rootTransformProvider = other.GetComponent<RootTransformProvider>();

            if (rootTransformProvider == null)
                return;

            var playerComponents = rootTransformProvider.RootTransform.GetComponent<PlayerComponents>();

            if (playerComponents == null)
                return;

            _otherStackableContainer = playerComponents.StackableContainer;
        }

        private void OnTriggerExit(Collider other)
        {
            var rootTransformProvider = other.GetComponent<RootTransformProvider>();

            if (rootTransformProvider == null)
                return;

            var playerComponents = rootTransformProvider.RootTransform.GetComponent<PlayerComponents>();

            if (playerComponents == null)
                return;

            _otherStackableContainer = null;
        }

        private void Collect(IStackableItem stackableItem)
        {
            bool canEnqueue = _stackableContainer.TryEnqueue(stackableItem, () =>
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

            if (_stackableContainer.IsFull)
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