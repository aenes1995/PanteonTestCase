using System;
using DG.Tweening;
using Scripts.ContextSystem;
using Scripts.Movement;
using UnityEngine;

namespace Scripts.Navigation
{
    public class AreaLinkHandler : ContextScript
    {
        private Transform _rootTransform;
        private Mover _mover { get; }
        private AreaLinkDetector _areaLinkDetector { get; }

        public Action OnAreaLinkCompleted;
        
        private bool _inLinkTransition;

        private Sequence _sequence;
        
        public AreaLinkHandler(Transform rootTransform, Mover mover, AreaLinkDetector areaLinkDetector) :base(true)
        {
            _rootTransform = rootTransform;
            _mover = mover;
            _areaLinkDetector = areaLinkDetector;
        }
        
        public override void Update()
        {
            if (_areaLinkDetector.CurrentLink != null)
            {
                UseAreaLink(_areaLinkDetector.CurrentLink);
            }
        }

        private void UseAreaLink(AreaLink currentLink)
        {
            if (_inLinkTransition)
                return;
            
            _inLinkTransition = true;
            
            _mover.Stop();

            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            Vector3 end = new Vector3(currentLink.End.position.x, 0, currentLink.End.position.z);
            Vector3 start = new Vector3(currentLink.Start.position.x, 0, currentLink.Start.position.z);

            Vector3 dir = (end - start).normalized;

            var rotation = Quaternion.LookRotation(dir);
            
            _sequence.Append(_rootTransform.DOMove(currentLink.Start.position, 0.2f)
                .SetEase(Ease.Linear));
            
            _sequence.Join(_rootTransform.DORotateQuaternion(rotation, 0.2f).SetEase(Ease.InOutSine));
            
            _sequence.Append(_rootTransform.DOMove(currentLink.End.position, 1.5f)
                    .SetEase(Ease.Linear)
                    .OnComplete(() =>
                    {
                        _inLinkTransition = false;
                        
                        OnAreaLinkCompleted?.Invoke();
                    }));
        }
    }
}