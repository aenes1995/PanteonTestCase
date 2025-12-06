using System;
using Scripts.ContextSystem;

namespace Scripts.NPC.Customer
{
    // For tracking customers waiting line progress
    public class WaitingLineProgressTracker : ContextScript
    {
        public Action OnProgressed;
        
        private WaitingLineBase _firstWaitingLine { get; }
        
        private int _selfInstanceID { get; }
        
        private WaitingLineBase _currentWaitingLine;

        private bool _isProgressing;
        private bool _isWaitingForEnqueue;

        public WaitingLineProgressTracker(int selfInstanceID, WaitingLineBase firstWaitingLine)
        {
            _selfInstanceID = selfInstanceID;
            _firstWaitingLine = firstWaitingLine;
            _currentWaitingLine = firstWaitingLine;
        }

        public override void Dispose()
        {
            if (_currentWaitingLine != null)
            {
                Reset();
            }
        }

        public void Reset()
        {
            if (_currentWaitingLine != null)
            {
                _currentWaitingLine.OnCustomerExited = null;
            }
            
            _currentWaitingLine = _firstWaitingLine;
        }

        public void Progress()
        {
            if (_isProgressing)
                return;

            _isProgressing = true;

            if (_currentWaitingLine == null)
            {
                return;
            }
            
            bool canEnqueue = _currentWaitingLine.TryEnqueue(_selfInstanceID, OnProgressedHook);

            if (!canEnqueue)
            {
                _isWaitingForEnqueue = true;
            }
        }

        private void OnProgressedHook()
        {
            _currentWaitingLine = _currentWaitingLine.Next;

            _isProgressing = false;
            OnProgressed?.Invoke();
        }

        public override void Update()
        {
            if (!_isProgressing)
                return;

            if (!_isWaitingForEnqueue)
                return;

            bool canEnqueue = _currentWaitingLine.CanEnqueue();

            if (canEnqueue)
            {
                _isWaitingForEnqueue = false;
                _currentWaitingLine.TryEnqueue(_selfInstanceID, OnProgressedHook);
            }
        }
    }
}