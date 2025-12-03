using UnityEngine;

namespace Scripts.Stackable
{
    public class StackableItem : MonoBehaviour
    {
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