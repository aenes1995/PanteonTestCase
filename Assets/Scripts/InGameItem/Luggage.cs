using System.Collections.Generic;
using Scripts.Pooling;
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.InGameItem
{
    public class Luggage : MonoBehaviour, IStackableItem, IPoolObject
    {
        [field: SerializeField] public Transform RootTransform { get; set; }
        [field: SerializeField] public List<Collider> Colliders { get; set; }
        [field: SerializeField] public EStackableItemType StackableItemType { get; set; }
        [field: SerializeField] public float Size { get; set; } = 0.4f;
        
        public StackableContainer OwnerStackableContainer { get; set; }

        
        public void EnableCollision()
        {
            foreach (var collider in Colliders)
            {
                collider.enabled = true;
            }
        }

        public void DisableCollision()
        {
            foreach (var collider in Colliders)
            {
                collider.enabled = false;
            }        
        }
        
        public void OnAllocFromPool()
        {
            EnableCollision();
        }

        public void OnDeallocToPool()
        {
            DisableCollision();
        }
    }
}