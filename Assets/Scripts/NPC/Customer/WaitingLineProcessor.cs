using Scripts.ContextSystem;
using Scripts.Physics;
using Scripts.Player;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class WaitingLineProcessor : ContextScript
    {
        private readonly WaitingLineBase _waitingLine;
        private bool _isActive;

        private CollisionChecker _activationTrigger;
        private float _delayDuration;
        private float _currentDuration;

        public WaitingLineProcessor(
            WaitingLineBase waitingLine,
            CollisionChecker_Unity activationTrigger,
            float delayDuration = 0.2f) : base(true)
        {
            _waitingLine = waitingLine;
            _delayDuration = delayDuration;

            _activationTrigger = new CollisionChecker(activationTrigger);

            _activationTrigger.OnTriggerEnter += OnTriggerEnterHook;
            _activationTrigger.OnTriggerExit  += OnTriggerExitHook;
        }

        public override void Dispose()
        {
            _activationTrigger.OnTriggerEnter -= OnTriggerEnterHook;
            _activationTrigger.OnTriggerExit  -= OnTriggerExitHook;
        }

        private void OnTriggerEnterHook(Collider obj)
        {
            var rootTransformProvider = obj.GetComponent<RootTransformProvider>();
            if (rootTransformProvider == null)
            {
                _isActive = false;
                return;
            }

            var playerComponents =
                rootTransformProvider.RootTransform.GetComponent<PlayerComponents>();

            _isActive = playerComponents != null;
        }

        private void OnTriggerExitHook(Collider obj)
        {
            var rootTransformProvider = obj.GetComponent<RootTransformProvider>();
            if (rootTransformProvider == null)
                return;

            var playerComponents =
                rootTransformProvider.RootTransform.GetComponent<PlayerComponents>();

            if (playerComponents != null)
            {
                _isActive = false;
            }
        }

        public override void Update()
        {
            if (!_isActive)
                return;

            if (_waitingLine.Count == 0)
                return;

            _currentDuration -= Time.deltaTime;
            if (_currentDuration > 0f)
                return;

            _currentDuration = _delayDuration;

            _waitingLine.TryDequeue(out var customer);
        }
    }
}
