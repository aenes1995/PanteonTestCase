using System;
using System.Collections.Generic;
using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Physics;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public abstract class WaitingLineBase
    {
        public Action<int> OnCustomerExited;
        public Action<int> OnCustomerEntered;
        
        protected WaitingLineComponents _WaitingLineComponents { get; }
        
        public WaitingLineBase Next { get; private set; }

        private Queue<int> _customers = new();

        public int Count => _customers.Count;

        public bool IsFull => _customers.Count >= _WaitingLineComponents.Capacity;
        public bool IsEmpty => _customers.Count == 0;

        private bool _isProcessing;
        private bool _isActive;
        
        public WaitingLineBase(WaitingLineComponents waitingLineComponents)
        {
            _WaitingLineComponents = waitingLineComponents;
        }

        public void SetNext(WaitingLineBase next)
        {
            Next = next;
        }

        protected virtual void OnEnteredHook(int customerInstanceID)
        {
        }

        protected virtual void OnExitedHook(int customerInstanceID)
        {
        }

        private Vector3 GetLinePosition(int index)
        {
            Transform startPoint = _WaitingLineComponents.LineStartPoint;
            float offset = _WaitingLineComponents.Offset;
            
            Vector3 pos = startPoint.position + (-startPoint.forward * (offset * index));
            return pos;
        }

        private void UpdateAllPositions()
        {
            int index = 0;
            
            foreach (var customerInstanceID in _customers)
            {
                Context.Container_InstanceID.TryGetInstance(customerInstanceID, out Mover mover);
                var pos = GetLinePosition(index);
                mover.MoveTo(pos);

                index++;
            }
        }

        public bool TryDequeue(out int customerInstanceID, Action onCompletedCallback = null)
        {
            customerInstanceID = -1;
            
            if (IsEmpty || _isProcessing)
                return false;
            
            // _isProcessing = true;

            int id = _customers.Dequeue();

            customerInstanceID = id;
            
            Context.Container_InstanceID.TryGetInstance(customerInstanceID, out Mover mover);
            
            mover.MoveTo(_WaitingLineComponents.ExitPoint.position, () =>
            {
                _isProcessing = false;
                
                UpdateAllPositions();
                OnExitedHook(id);
                OnCustomerExited?.Invoke(id);
                onCompletedCallback?.Invoke();
            });

            return true;
        }

        public bool CanEnqueue()
        {
            if (IsFull || _isProcessing)
                return false;

            return true;
        }

        public bool TryEnqueue(int customerInstanceID, Action onCompletedCallback = null)
        {
            if (!CanEnqueue())
                return false;

            // _isProcessing = true;

            _customers.Enqueue(customerInstanceID);

            Context.Container_InstanceID.TryGetInstance(customerInstanceID, out Mover mover);

            var linePosition = GetLinePosition(_customers.Count - 1);
            mover.MoveTo(linePosition, () =>
            {
                _isProcessing = false;
                
                OnEnteredHook(customerInstanceID);
                OnCustomerEntered?.Invoke(customerInstanceID);
                onCompletedCallback?.Invoke();
            });
            
            return true;
        }
    }
}