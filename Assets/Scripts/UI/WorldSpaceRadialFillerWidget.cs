using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.UI
{
    public class WorldSpaceRadialFillerWidget : MonoBehaviour
    {
        [SerializeField] private Image _fillImage;
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private float _duration = 0.4f;
        [SerializeField] private Ease _ease = Ease.OutCubic;
        [SerializeField] private string _textFormat = "{0}/{1}";

        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private float _fadeDuration = 0.3f;

        private Tween _activeTween;

        private float _minValue;
        private float _maxValue;
        private float _currentValue;

        private bool _isInitialized;

        public void Initialize(float minValue, float maxValue, float startValue)
        {
            _minValue = minValue;
            _maxValue = Mathf.Max(maxValue, minValue + 0.0001f);
            _currentValue = Mathf.Clamp(startValue, _minValue, _maxValue);

            _isInitialized = true;

            ApplyDirect(_currentValue);
        }

        private void OnDestroy()
        {
            _activeTween?.Kill();
        }
        
        public void SetTarget(float targetValue, Action onComplete = null)
        {
            if (!_isInitialized)
                return;

            targetValue = Mathf.Clamp(targetValue, _minValue, _maxValue);

            _activeTween?.Kill();

            float startValue = _currentValue;

            _activeTween = DOTween.To(() => startValue, x =>
            {
                startValue = x;
                _currentValue = x;
                ApplyDirect(x);
            }, targetValue, _duration)
            .SetEase(_ease)
            .OnComplete(() =>
            {
                _currentValue = targetValue;
                _activeTween = null;
                onComplete?.Invoke();
            });
        }

        private void ApplyDirect(float value)
        {
            float normalized = Mathf.InverseLerp(_minValue, _maxValue, value);
            _fillImage.fillAmount = normalized;

            if (_valueText != null)
                _valueText.text = string.Format(_textFormat, Mathf.RoundToInt(value), Mathf.RoundToInt(_maxValue));
        }

        public void Hide()
        {
            _canvasGroup.DOFade(0, _fadeDuration);
        }
        
        public void ForceSet(float value)
        {
            _activeTween?.Kill();
            value = Mathf.Clamp(value, _minValue, _maxValue);
            _currentValue = value;
            ApplyDirect(value);
            _activeTween = null;
        }
    }

}