using System;
using System.Collections.Generic;
using DG.Tweening;
using Scripts.Animation;
using Scripts.ContextSystem;
using Scripts.Movement;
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
        private HashSet<int> _customersToEnqueue = new();

        private Dictionary<int, Action> _onEnqueuedCallbacks = new();

        private Dictionary<int, Mover> _cachedMovers = new();
        
        public int Count => _customers.Count;

        public bool IsFull => _customers.Count + _customersToEnqueue.Count >= _WaitingLineComponents.Capacity;
        public bool IsEmpty => _customers.Count == 0;

        public bool IsDequeuing { get; private set; }

        private Vector3 _offsetDirection;
        
        public WaitingLineBase(WaitingLineComponents waitingLineComponents)
        {
            _WaitingLineComponents = waitingLineComponents;

            _offsetDirection =
                (waitingLineComponents.LineStartPoint.position - waitingLineComponents.ExitPoint.position).normalized;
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

        public virtual bool IsAvailable()
        {
            return true;
        }

        private Vector3 GetLinePosition(int count)
        {
            Transform startPoint = _WaitingLineComponents.LineStartPoint;
            float offset = _WaitingLineComponents.Offset;
            
            Vector3 pos = startPoint.position + (_offsetDirection * (offset * count));
            return pos;
        }

        private void UpdateCustomer(HashSet<int> processedCustomers, Mover mover, int instanceID, int count)
        {
            var pos = GetLinePosition(count);
            
            mover.Animator.SetBool(AnimatorParams.IS_MOVING, true);
            mover.RootTransform.DOMove(pos, 5).OnComplete(() =>
            {
                mover.Animator.SetBool(AnimatorParams.IS_MOVING, false);
            }).SetSpeedBased(true);

            processedCustomers.Add(instanceID);
        }
        
        // TODO: refactor later
        private void UpdateAllPositions(int dequeuedInstanceID = -1)
        {
            int count = 0;

            HashSet<int> processedCustomers = new(); 

            foreach (var instanceID in _customers)
            {
                if (processedCustomers.Contains(instanceID))
                    return;
                
                bool canGetMover = _cachedMovers.TryGetValue(instanceID, out var mover);

                if (!canGetMover)
                    continue;

                UpdateCustomer(processedCustomers, mover, instanceID, count);
            
                count++;
            }
        }

        public bool TryDequeue(out int customerInstanceID, Action onCompletedCallback = null)
        {
            customerInstanceID = -1;
            
            if (IsEmpty || IsDequeuing)
                return false;
            
            IsDequeuing = true;

            int id = _customers.Dequeue();

            customerInstanceID = id;
            
            bool canGetMover = _cachedMovers.TryGetValue(customerInstanceID, out var mover);
            
            if (!canGetMover)
            {
                Context.Container_InstanceID.TryGetInstance(customerInstanceID, out mover);
            }
            
            mover.MoveTo(_WaitingLineComponents.ExitPoint.position, onCompleted);
            
            void onCompleted()
            {
                IsDequeuing = false;

                _cachedMovers.Remove(id);
                
                UpdateAllPositions();
                
                OnExitedHook(id);
                OnCustomerExited?.Invoke(id);
                onCompletedCallback?.Invoke();
            }

            return true;
        }

        public bool CanEnqueue()
        {
            if (IsFull)
                return false;

            return true;
        }

        public bool TryEnqueue(int customerInstanceID, Action onCompletedCallback = null)
        {
            if (!CanEnqueue())
                return false;

            if (_customers.Contains(customerInstanceID) || _customersToEnqueue.Contains(customerInstanceID))
                return false;

            Context.Container_InstanceID.TryGetInstance(customerInstanceID, out Mover mover);
            _customersToEnqueue.Add(customerInstanceID);

            _cachedMovers[customerInstanceID] = mover;

            int index = (_customersToEnqueue.Count - 1) + (_customers.Count);
            var linePosition = GetLinePosition(index);

            _onEnqueuedCallbacks[customerInstanceID] = onCompleted;

            var rot = Quaternion.LookRotation(-_offsetDirection);

            mover.MoveTo(linePosition, () =>
            {
                mover.RootTransform.DORotateQuaternion(rot, 0.2f);

                if (_onEnqueuedCallbacks.TryGetValue(customerInstanceID, out var callback))
                {
                    _onEnqueuedCallbacks.Remove(customerInstanceID);
                    callback?.Invoke();
                }
            });

            void onCompleted()
            {
                _customersToEnqueue.Remove(customerInstanceID);
                _customers.Enqueue(customerInstanceID);

                OnEnteredHook(customerInstanceID);
                OnCustomerEntered?.Invoke(customerInstanceID);
                onCompletedCallback?.Invoke();
            }

            return true;
        }
    }
}