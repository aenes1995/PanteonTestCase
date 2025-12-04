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
        
        private bool _inLinkTransition;
        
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

            _rootTransform.DOMove(currentLink.End.position, 0.6f)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    _inLinkTransition = false;
                });
        }
    }
}