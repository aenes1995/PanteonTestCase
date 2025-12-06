using System;
using DG.Tweening;
using Scripts.Core;
using Scripts.Physics;
using UnityEngine;

namespace Scripts.Player
{
    public class PlayerDetector : MonoBehaviour, IInitializableComponent
    {
        [SerializeField] private CollisionChecker_Unity _collisionCheckerUnity;

        [SerializeField] private SpriteRenderer _spriteRenderer;

        [SerializeField] private Color _detectedColor;
        [Min(0.01f)][SerializeField] private float _colorChangeDuration = 0.2f;

        private Color _defaultColor;

        public Action<PlayerComponents> OnPlayerDetected;
        public Action OnPlayerUndetected;
        public bool IsPlayerDetected { get; private set; }

        private CollisionChecker _collisionChecker;

        public bool IsInitialized { get; set; }

        private Sequence _colorSequence;

        public void Initialize()
        {
            if (IsInitialized)
                return;

            IsInitialized = true;

            _defaultColor = _spriteRenderer.color;

            _collisionChecker = new CollisionChecker(_collisionCheckerUnity);

            _collisionChecker.OnTriggerEnter += OnTriggerEnterHook;
            _collisionChecker.OnTriggerExit += OnTriggerExitHook;
        }

        private void OnDestroy()
        {
            if (_collisionChecker != null)
            {
                _collisionChecker.OnTriggerEnter -= OnTriggerEnterHook;
                _collisionChecker.OnTriggerExit -= OnTriggerExitHook;
            }
        }

        private void OnTriggerEnterHook(Collider obj)
        {
            if (!IsInitialized)
                return;

            if (IsPlayerDetected)
                return;
            
            var playerComponents = obj.gameObject.GetComponent<PlayerComponents>();

            if (playerComponents != null)
            {
                _colorSequence?.Kill();
                _colorSequence = DOTween.Sequence();

                _colorSequence.Append(_spriteRenderer.DOColor(_detectedColor, _colorChangeDuration));
                
                IsPlayerDetected = true;
                OnPlayerDetected?.Invoke(playerComponents);
            }
        }

        private void OnTriggerExitHook(Collider obj)
        {
            if (!IsInitialized)
                return;
            
            if (!IsPlayerDetected)
                return;
            
            var playerComponents = obj.gameObject.GetComponent<PlayerComponents>();

            if (playerComponents != null)
            {
                _colorSequence?.Kill();
                _colorSequence = DOTween.Sequence();

                _colorSequence.Append(_spriteRenderer.DOColor(_defaultColor, _colorChangeDuration));
                
                IsPlayerDetected = false;
                OnPlayerUndetected?.Invoke();
            }
        }
    }
}