using System;
using FSM;

namespace Scripts.NPC.Customer
{
    public class CustomerState_MoveTo_Stairs : IFSMState
    {
        public Enum GetFSMStateID()
        {
            return CustomerFSM.EState.MoveTo_Stairs;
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