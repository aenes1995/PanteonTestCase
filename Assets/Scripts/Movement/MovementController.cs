using Scripts.Animation;
using UnityEngine;

namespace Scripts.Movement
{
    public class MovementController
    {
        private Transform _playerTransform;
        private Animator _animator;
        private Rigidbody _rigidbody;

        private float _moveSpeed;
        
        private bool _isEnabled;

        public MovementController(Transform playerTransform, Animator animator, Rigidbody rigidbody, float moveSpeed)
        {
            _playerTransform = playerTransform;
            _animator = animator;
            _rigidbody = rigidbody;
            _moveSpeed = moveSpeed;
        }

        bool HasGroundBelow(Vector3 pos, float distance = 1f)
        {
            bool hasGroundBelow = UnityEngine.Physics.Raycast(
                pos + Vector3.up * 0.1f,
                Vector3.down,
                distance
            );

            return hasGroundBelow;
        }

        public void Stop()
        {
            _animator.SetBool(AnimatorParams.IS_MOVING, false);
            _rigidbody.angularVelocity = Vector3.zero;
        }

        public void Move(Vector2 inputVector)
        {
            _rigidbody.angularVelocity = Vector3.zero;
            
            if (inputVector.magnitude <= 0.1)
            {
                _animator.SetBool(AnimatorParams.IS_MOVING, false);
                return;
            }

            Vector3 directionVector = new Vector3(inputVector.x, 0, inputVector.y);
            Vector3 moveVector = (_moveSpeed * Time.deltaTime) * directionVector;

            Vector3 targetPosition = _playerTransform.position + moveVector;

            _animator.SetBool(AnimatorParams.IS_MOVING, true);

            if (HasGroundBelow(targetPosition))
            {
                _playerTransform.position = targetPosition;
            }

            // _playerTransform.position = targetPosition;
            _playerTransform.forward = directionVector;
        }
    }
}
