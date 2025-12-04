using UnityEngine;

namespace Scripts.Physics
{
    public class CollisionChecker_Unity : MonoBehaviour
    {
        private CollisionChecker _collisionChecker;

        public void Initialize(CollisionChecker collisionChecker)
        {
            _collisionChecker = collisionChecker;
        }
        public void Remove()
        {
            Destroy(this);
        }

        private void OnCollisionEnter(Collision collision)
        {
            _collisionChecker.OnCollisionEnter?.Invoke(collision);
        }

        private void OnCollisionExit(Collision collision)
        {
            _collisionChecker.OnCollisionExit?.Invoke(collision);
        }

        private void OnCollisionStay(Collision collision)
        {
            _collisionChecker.OnCollisionStay?.Invoke(collision);
        }

        private void OnTriggerEnter(Collider other)
        {
            _collisionChecker.OnTriggerEnter?.Invoke(other);
        }

        private void OnTriggerExit(Collider other)
        {
            _collisionChecker.OnTriggerExit?.Invoke(other);
        }

        private void OnTriggerStay(Collider other)
        {
            _collisionChecker.OnTriggerStay?.Invoke(other);
        }
    }
}