using System;
using FSM;
using Scripts.Movement;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerState_MoveTo_Plane : IFSMState
    {
        public Enum GetFSMStateID()
        {
            return CustomerFSM.EState.MoveTo_Plane;
        }

        public FSMBase FSM { get; set; }

        private Mover _mover;
        private Transform _planeTransform;

        public CustomerState_MoveTo_Plane(Mover mover, Transform planeTransform)
        {
            _mover = mover;
            _planeTransform = planeTransform;
        }
        
        public void OnEnterHook()
        {
            _mover.MoveTo(_planeTransform.position);
        }

        public void OnExitHook()
        {
        }
    }
}