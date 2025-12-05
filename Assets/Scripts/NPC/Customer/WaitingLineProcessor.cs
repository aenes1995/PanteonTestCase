using Scripts.ContextSystem;
using Scripts.Player;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class WaitingLineProcessor : ContextScript
    {
        private readonly WaitingLineBase _waitingLine;

        private PlayerDetector _playerDetector;
        private float _delayDuration;
        private float _currentDuration;

        public WaitingLineProcessor(
            WaitingLineBase waitingLine,
            PlayerDetector playerDetector,
            float delayDuration = 0.2f) : base(true)
        {
            _waitingLine = waitingLine;
            _delayDuration = delayDuration;
            _playerDetector = playerDetector;
        }

        public override void Update()
        {
            if (!_playerDetector.IsPlayerDetected)
                return;

            if (_waitingLine.IsEmpty || _waitingLine.IsDequeuing || !_waitingLine.IsAvailable())
                return;

            _currentDuration -= Time.deltaTime;
            if (_currentDuration > 0f)
                return;

            _currentDuration = _delayDuration;

            _waitingLine.TryDequeue(out var customer);
        }
    }
}
