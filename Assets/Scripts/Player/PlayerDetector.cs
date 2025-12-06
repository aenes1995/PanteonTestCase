using System;
using DG.Tweening;
using UnityEngine;

namespace Scripts.Player
{
    public class PlayerDetector : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;

        [SerializeField] private Color _detectedColor;
        [Min(0.01f)][SerializeField] private float _colorChangeDuration = 0.2f;

        private Color _defaultColor;

        public Action<PlayerComponents> OnPlayerDetected;
        public Action OnPlayerUndetected;
        public bool IsPlayerDetected { get; private set; }
        
        private Sequence _colorSequence;

        private void Awake()
        {
            _defaultColor = _spriteRenderer.color;
        }
        
        private void OnTriggerEnter(Collider obj)
        {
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

        private void OnTriggerExit(Collider obj)
        {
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