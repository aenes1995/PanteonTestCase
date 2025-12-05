using System.Collections.Generic;
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.InGameItem
{
    public class Luggage : MonoBehaviour, IStackableItem
    {
        [field: SerializeField] public Transform RootTransform { get; set; }
        [field: SerializeField] public List<Collider> Colliders { get; set; }
        [field: SerializeField] public EStackableItemType StackableItemType { get; set; }
        [field: SerializeField] public float Size { get; set; } = 0.4f;
        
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
    }
}