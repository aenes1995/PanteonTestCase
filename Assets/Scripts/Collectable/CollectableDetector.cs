using System;
using Scripts.Physics;
using UnityEngine;

namespace Scripts.Collectable
{
    public class CollectableDetector : MonoBehaviour
    {
        public Action<ICollectableItem> OnDetected;
        
        private void OnTriggerEnter(Collider other)
        {
            var rootTransformProvider = other.gameObject.GetComponent<RootTransformProvider>();

            if (rootTransformProvider == null)
                return;

            ICollectableItem collectableItem = rootTransformProvider.RootTransform.GetComponent<ICollectableItem>();

            if (collectableItem != null)
            {
                OnDetected?.Invoke(collectableItem);
            }
        }
    }
}