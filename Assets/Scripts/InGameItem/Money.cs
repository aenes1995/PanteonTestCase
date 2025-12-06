using System.Collections.Generic;
using Scripts.Collectable;
using Scripts.Pooling;
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.InGameItem
{
    public class Money : MonoBehaviour, IStackableItem, ICollectableItem, IPoolObject
    {
        [field: Min(0)] [field: SerializeField] public int Amount { get; private set; }

        [field: SerializeField] public Transform RootTransform { get; set; }
        [field: SerializeField] public List<Collider> Colliders { get; set; }
        [field: SerializeField] public EStackableItemType StackableItemType { get; set; }
        [field: SerializeField] public float Size { get; set; } = 0.1f;
        
        [field: SerializeField] public ECollectableItemType CollectableItemType { get; set; }
        
        public StackableContainer OwnerStackableContainer { get; set; }
        
        public bool IsCollected { get; set; }
        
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
            IsCollected = false;
        }

        public void Collect()
        {
            IsCollected = true;
            DisableCollision();
        }
    }
}