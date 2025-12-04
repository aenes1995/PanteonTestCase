using System;
using FSM;

namespace Scripts.NPC.Customer
{
    public class CustomerState_MoveTo_Plane : IFSMState
    {
        public Enum GetFSMStateID()
        {
            return CustomerFSM.EState.MoveTo_Plane;
        }

        public FSMBase FSM { get; set; }
        
        public void OnEnterHook()
        {
        }

        public void OnExitHook()
        {
        }
    }
}