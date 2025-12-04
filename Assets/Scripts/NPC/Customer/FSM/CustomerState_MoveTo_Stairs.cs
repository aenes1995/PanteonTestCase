using System;
using FSM;
using PathCreation;
using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Player;
using Scripts.Stackable;

namespace Scripts.NPC.Customer
{
    public class CustomerState_MoveTo_Stairs : IFSMState
    {
        private Mover _mover { get; }
        private StackableContainer _stackableContainer { get; }
        private PathCreator _stairsPath { get; }

        private PlayerInfo _playerInfo;
        
        public Enum GetFSMStateID()
        {
            return CustomerFSM.EState.MoveTo_Stairs;
        }

        public CustomerState_MoveTo_Stairs(Mover mover, StackableContainer stackableContainer, PathCreator stairsPath)
        {
            _mover = mover;
            _stackableContainer = stackableContainer;
            _stairsPath = stairsPath;

            Context.Container_Singleton.TryGetObject(out _playerInfo);
        }

        public FSMBase FSM { get; set; }
        
        public void OnEnterHook()
        {
            var playerStackableContainer = _playerInfo.PlayerComponents.StackableContainer;
            
            bool canDequeue = _stackableContainer.TryDequeue(out var stackableItem);

            if (canDequeue)
            {
                playerStackableContainer.TryEnqueue(stackableItem);
            }
            
            _mover.MoveTo(_stairsPath.path, () =>
            {
                // do things here
            });
        }

        public void OnExitHook()
        {
        }
    }
}