using System;
using FSM;

namespace Scripts.NPC.Customer
{
    public class CustomerState_Idle : IFSMState
    {
        public Enum GetFSMStateID()
        {
            return CustomerFSM.EState.Idle;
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