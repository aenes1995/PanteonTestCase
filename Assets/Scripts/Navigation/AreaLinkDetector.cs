using Scripts.ContextSystem;
using UnityEngine;

namespace Scripts.Navigation
{
    public class AreaLinkDetector : ContextScript
    {
        private Transform _rootTransform;
        private float _radius { get; }

        public AreaLink CurrentLink { get; private set; }

        private readonly Collider[] _overlapResults = new Collider[8];

        public AreaLinkDetector(Transform rootTransform, float radius = 0.5f)
            : base(true)
        {
            _rootTransform = rootTransform;
            _radius = radius;
        }

        public override void Update()
        {
            DetectLink();
        }

        private void DetectLink()
        {
            CurrentLink = null;

            int count = UnityEngine.Physics.OverlapSphereNonAlloc(
                _rootTransform.position,
                _radius,
                _overlapResults);

            for (int i = 0; i < count; i++)
            {
                AreaLink link =
                    _overlapResults[i].GetComponent<AreaLink>();

                if (link != null)
                {
                    CurrentLink = link;
                    return;
                }
            }
        }
    }
}