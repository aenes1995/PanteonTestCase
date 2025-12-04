using System;
using System.Collections.Generic;
using FSM;

namespace Scripts.NPC.Customer
{
    public class CustomerFSM : FSMBase
    {
        public enum EState
        {
            None = 0,
            
            Idle = 1,
            
            MoveTo_Stairs = 4,
            
            MoveTo_Plane = 7,
        }

        public CustomerFSM(Dictionary<Enum, IFSMState> fsmStateIdToFSMState, Enum initialStateID, bool isDebugEnabled = false) 
            : base(fsmStateIdToFSMState, initialStateID, isDebugEnabled)
        {
        }
    }
}