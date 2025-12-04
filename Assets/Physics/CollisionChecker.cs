using Unity.VisualScripting;
using UnityEngine;

namespace Scripts.Physics
{
    public class CollisionChecker
    {
        public System.Action<Collision> OnCollisionEnter;
        public System.Action<Collision> OnCollisionExit;
        public System.Action<Collision> OnCollisionStay;

        public System.Action<Collider> OnTriggerEnter;
        public System.Action<Collider> OnTriggerExit;
        public System.Action<Collider> OnTriggerStay;

        private CollisionChecker_Unity _unityCollisionChecker;

        public CollisionChecker(Transform transform)
        {
            _unityCollisionChecker = transform.AddComponent<CollisionChecker_Unity>();
            _unityCollisionChecker.Initialize(this);
        }
        public CollisionChecker(CollisionChecker_Unity unityCollisionChecker)
        {
            _unityCollisionChecker = unityCollisionChecker;
            _unityCollisionChecker.Initialize(this);
        }

        public void Enable()
        {
            _unityCollisionChecker.enabled = true;
        }
        public void Disable()
        {
            _unityCollisionChecker.enabled = false;
        }
        public void Remove()
        {
            _unityCollisionChecker.Remove();
        }
    }
}