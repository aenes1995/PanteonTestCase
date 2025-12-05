using System;
using UnityEngine;
using PathCreation;
using Scripts.ContextSystem;

namespace Scripts.Movement
{
    public class Mover : ContextScript
    {
        public Transform RootTransform { get; }
        private MovementController _movementController { get; }

        private Vector3 _targetPos;
        private VertexPath _path;

        private int _currentPathIndex;
        private bool _hasTarget;
        private bool _isPathMode;

        private Action _onCompletedCallback;

        private const float TARGET_EPSILON = 0.1f;
        public bool IsMoving => _hasTarget || _isPathMode;

        public Mover(MovementController movementController, Transform rootTransform)
            : base(true)
        {
            _movementController = movementController;
            RootTransform = rootTransform;
        }

        // ✅ TEK NOKTAYA YÜRÜME
        public void MoveTo(Vector3 targetPos, Action onCompleted = null)
        {
            _targetPos = targetPos;
            _hasTarget = true;
            _isPathMode = false;
            _onCompletedCallback = onCompleted;
        }

        // ✅ PATH BOYUNCA YÜRÜME
        public void MoveTo(VertexPath path, Action onCompleted = null)
        {
            if (path == null || path.NumPoints < 2)
                return;

            _path = path;
            _currentPathIndex = 0;
            _isPathMode = true;
            _hasTarget = false;
            _onCompletedCallback = onCompleted;

            _targetPos = _path.GetPoint(0);
        }

        // ✅ CONTEXT SYSTEM / UPDATE LOOP’TAN ÇAĞIR
        public override void Update()
        {
            if (!_hasTarget && !_isPathMode)
                return;

            Vector3 toTarget = _targetPos - RootTransform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude < TARGET_EPSILON)
            {
                if (_isPathMode)
                    AdvancePath();
                else
                    Complete();

                return;
            }

            Vector2 input = new Vector2(
                toTarget.normalized.x,
                toTarget.normalized.z
            );

            _movementController.Move(input);
        }

        // ✅ PATH'TE BİR SONRAKİ NOKTAYA GEÇ
        private void AdvancePath()
        {
            _currentPathIndex++;

            if (_currentPathIndex >= _path.NumPoints)
            {
                Complete();
                return;
            }

            _targetPos = _path.GetPoint(_currentPathIndex);
        }

        // ✅ HAREKETİ KES + CALLBACK
        public void Stop()
        {
            ClearMovement();
        }

        private void Complete()
        {
            ClearMovement();

            var callback = _onCompletedCallback;
            _onCompletedCallback = null;
            callback?.Invoke();
        }

        private void ClearMovement()
        {
            _hasTarget = false;
            _isPathMode = false;
            _movementController.Move(Vector2.zero);
        }
    }
}
