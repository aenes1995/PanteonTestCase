using UnityEngine;

namespace Scripts.Stackable
{
    public class StackableItem : MonoBehaviour
    {
        [field: Min(0.1f)]
        [field: SerializeField]
        public float Size { get; private set; } = 0.2f;
        
        [SerializeField] private Collider _collider;

        public void EnableCollision()
        {
            _collider.enabled = true;
        }

        public void DisableCollision()
        {
            _collider.enabled = false;
        }
    }
}