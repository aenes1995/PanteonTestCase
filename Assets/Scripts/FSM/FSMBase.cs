using System;
using System.Collections.Generic;
using UnityEngine;

namespace FSM
{
    public abstract class FSMBase
    {
        private Enum _initialStateID;
        
        private Dictionary<Enum, IFSMState> _fsmStateIDToFSMState =
            new Dictionary<Enum, IFSMState>();

        public IFSMState CurrentFSMState { get; private set; }

        public Enum CurrentFSMStateID
        {
            get
            {
                if (CurrentFSMState == null)
                    return null;

                return CurrentFSMState.GetFSMStateID();
            }
        }
        
        public Action<Enum> OnFSMStateSwitch; 
        
        private bool _isDebugEnabled = false;

        public bool IsInitialized { get; private set; }

        private bool _isStateTransitionsEnabled = true;

        public FSMBase(Dictionary<Enum, IFSMState> fsmStateIdToFSMState, Enum initialStateID, bool isDebugEnabled = false)
        {
            _fsmStateIDToFSMState = fsmStateIdToFSMState;
            _initialStateID = initialStateID;
            
            _isDebugEnabled = false;
        }

        public void Initialize()
        {
            if (IsInitialized)
                return;
        
            InitializeFSMStates();
            
            IsInitialized = true;
        
            EnterFSMState(_initialStateID);
        }

        public void EnableStateTransition()
        {
            _isStateTransitionsEnabled = true;
        }

        public void DisableStateTransition()
        {
            _isStateTransitionsEnabled = false;
        }

        public void EnableDebug()
        {
            _isDebugEnabled = true;
        }

        public void DisableDebug()
        {
            _isDebugEnabled = false;
        }
        
        public void SwitchState(Enum newState)
        {
            if (!IsInitialized || !_isStateTransitionsEnabled)
                return;

            if (CurrentFSMState != null)
            {
                CurrentFSMState.OnExitHook();
                
                if(_isDebugEnabled)
                    Debug.Log("FSM EXITED : " + CurrentFSMState.GetFSMStateID());
            }

            OnFSMStateSwitch?.Invoke(newState);
            EnterFSMState(newState);
        }

        public bool TryGetFSMState(Enum stateID, out IFSMState fsmStateBase)
        {
            return _fsmStateIDToFSMState.TryGetValue(stateID, out fsmStateBase);
        }

        private void InitializeFSMStates()
        {
            foreach (var keyValuePair in _fsmStateIDToFSMState)
            {
                keyValuePair.Value.FSM = this;
            }
        }

        private void EnterFSMState(Enum newState)
        {
            IFSMState newFSMState = _fsmStateIDToFSMState[newState];
            
            if(_isDebugEnabled)
                Debug.Log("FSM ENTERED : " + newState);
            
            CurrentFSMState = newFSMState;
            newFSMState.OnEnterHook();
        }
    }
}