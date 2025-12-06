using System;
using Cinemachine;
using DG.Tweening;
using Scripts.Navigation;
using UnityEngine;

namespace Scripts.UnlockableSystem
{
    public class UnlockableContent_Part2 : UnlockableContentBase
    {
        [SerializeField] private AreaStatus _areaStatus;

        [SerializeField] private GameObject _areaContainer;
        
        [SerializeField] private Transform _mainArea;
        [SerializeField] private Transform _borders;
        [SerializeField] private Transform _airplaneVisual;
        [SerializeField] private Transform _truckVisual;
        [SerializeField] private Transform _stairsRight;
        [SerializeField] private Transform _stairsLeft;

        [SerializeField] private CinemachineVirtualCamera _virtualCamera_Part2;

        [SerializeField] private float _cameraDuration = 3f;

        private float _currentDuration;

        private bool _isStarted;
        
        protected override void OnProgressedHook(int resourceToAdd, Action<bool> onUnlockedCallback = null)
        {
        }

        private void Update()
        {
            if (!_isStarted)
                return;

            if (_currentDuration >= _cameraDuration)
            {
                _isStarted = false;
                _virtualCamera_Part2.Priority = 1;

                return;
            }

            _currentDuration += Time.deltaTime;
        }


        protected override void OnUnlockedHook()
        {
            _mainArea.localScale = Vector3.zero;
            _borders.localScale = Vector3.zero;
            _airplaneVisual.localScale = Vector3.zero;
            _truckVisual.localScale = Vector3.zero;
            _stairsRight.localScale = Vector3.zero;
            _stairsLeft.localScale = Vector3.zero;
            
            _areaContainer.SetActive(true);

            _virtualCamera_Part2.Priority = 100;
            
            Sequence sequence = DOTween.Sequence();

            sequence.Append(_mainArea.DOScale(Vector3.one, 0.4f));
            sequence.Append(_borders.DOScale(Vector3.one, 0.2f));
            sequence.Join(_airplaneVisual.DOScale(Vector3.one, 0.2f));
            sequence.Join(_truckVisual.DOScale(Vector3.one, 0.2f));
            sequence.Join(_stairsRight.DOScale(Vector3.one, 0.2f));
            sequence.Join(_stairsLeft.DOScale(Vector3.one, 0.2f).SetDelay(0.1f));
            
            _areaStatus.SetStatus(true);

            _isStarted = true;
        }
    }
}