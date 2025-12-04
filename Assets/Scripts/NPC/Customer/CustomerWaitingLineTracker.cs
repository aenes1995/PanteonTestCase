using System;
using Scripts.ContextSystem;

namespace Scripts.NPC.Customer
{
    public class CustomerWaitingLineTracker : ContextScript
    {
        public Action OnProgressed;
        
        public WaitingLineBase CurrentWaitingLine { get; private set; }
        
        private WaitingLineBase _firstWaitingLine { get; }
        
        private int _selfInstanceID { get; }

        private bool _waitingForEnqueue;

        public CustomerWaitingLineTracker(int selfInstanceID, WaitingLineBase firstWaitingLine)
        {
            _selfInstanceID = selfInstanceID;
            _firstWaitingLine = firstWaitingLine;
        }

        public override void Dispose()
        {
            if (CurrentWaitingLine != null)
            {
                Reset();
            }
        }

        public void Reset()
        {
            CurrentWaitingLine.OnCustomerExited = null;
            CurrentWaitingLine = null;
        }

        public void Progress()
        {
            if (_waitingForEnqueue)
                return;

            if (CurrentWaitingLine == null)
            {
                CurrentWaitingLine = _firstWaitingLine;
            }
            else
            {
                CurrentWaitingLine = CurrentWaitingLine.Next;
            }
            
            bool canEnqueue = CurrentWaitingLine.TryEnqueue(_selfInstanceID, () =>
            {
                OnProgressed?.Invoke();
            });

            if (!canEnqueue)
            {
                _waitingForEnqueue = true;
            }
        }

        public override void Update()
        {
            if (!_waitingForEnqueue)
                return;

            bool canEnqueue = CurrentWaitingLine.CanEnqueue();

            if (canEnqueue)
            {
                _waitingForEnqueue = false;
                CurrentWaitingLine.TryEnqueue(_selfInstanceID, () =>
                {
                    OnProgressed?.Invoke();
                });
            }
        }
    }
}