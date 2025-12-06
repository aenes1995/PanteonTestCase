using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Pooling;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerPoolHandler : MonoBehaviour, IPoolObject
    {
        private Mover _mover;

        private Mover _Mover
        {
            get
            {
                if (_mover == null)
                {
                    Context.Container_InstanceID.TryGetInstance(gameObject.GetInstanceID(), out _mover);
                }

                return _mover;
            }
        }
        
        private CustomerFSM _customerFsm;

        private CustomerFSM _CustomerFsm
        {
            get
            {
                if (_customerFsm == null)
                {
                    Context.Container_InstanceID.TryGetInstance(gameObject.GetInstanceID(), out _customerFsm);
                }

                return _customerFsm;
            }
        }

        private WaitingLineProgressTracker _waitingLineProgressTracker;

        private WaitingLineProgressTracker _WaitingLineProgressTracker
        {
            get
            {
                if (_waitingLineProgressTracker == null)
                {
                    Context.Container_InstanceID.TryGetInstance(gameObject.GetInstanceID(), out _waitingLineProgressTracker);
                }

                return _waitingLineProgressTracker;
            }
        }
        
        
        public void OnAllocFromPool()
        {
            _WaitingLineProgressTracker.Reset();
        }

        public void OnDeallocToPool()
        {
            _WaitingLineProgressTracker.Disable();
            _WaitingLineProgressTracker.Reset();
            _Mover.Stop();
            _CustomerFsm.SwitchState(CustomerFSM.EState.Idle);
        }
    }
}