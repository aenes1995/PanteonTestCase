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
            _isProgressing = false;
            _isWaitingForEnqueue = false;

            _currentWaitingLine = _firstWaitingLine;
        }

        public void Progress()
        {
            if (_isProgressing)
                return;
            
            if (_currentWaitingLine == null)
            {
                return;
            }
            
            _isProgressing = true;
            
            bool canEnqueue = _currentWaitingLine.TryEnqueue(_selfInstanceID, OnProgressedHook);

            if (!canEnqueue)
            {
                _isWaitingForEnqueue = true;
            }
        }

        private void OnProgressedHook()
        {
            if(_currentWaitingLine != null)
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