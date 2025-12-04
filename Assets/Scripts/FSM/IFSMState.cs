using System;

namespace FSM
{
    public interface IFSMState
    {
        public Enum GetFSMStateID();

        public FSMBase FSM { get; set; }


        // public bool IsCurrentState()
        // {
        //     return _FSM.CurrentFSMState.GetFSMStateID().Equals(GetFSMStateID());
        // }

        // protected virtual void OnInitializedHook()
        // {
        // }

        public void OnEnterHook();

        public void OnExitHook();
    }
}