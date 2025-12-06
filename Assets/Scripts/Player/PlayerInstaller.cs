using System;
using System.Collections.Generic;
using Scripts.Collectable;
using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Navigation;
using Scripts.Player.Input;
using Scripts.Stackable;
using Scripts.UnlockableSystem;

namespace Scripts.Player
{
    public class PlayerInstaller
    {
        [Serializable]
        public class GlobalParams
        {
            public PlayerComponents PlayerComponents;
            public Joystick Joystick;
            public float MoveSpeed = 10;
        }

        public PlayerInstaller(GlobalParams globalParams)
        {
            PlayerInputReceiver_Joystick inputReceiver = new PlayerInputReceiver_Joystick(globalParams.Joystick);

            MoneyController moneyController = new MoneyController(globalParams.PlayerComponents.InitialMoney);
            Context.Container_Singleton.TryAddObject(moneyController);

            UnlockableController unlockableController =
                new UnlockableController(moneyController, globalParams.PlayerComponents.UnlockableDetector);

            UnlockableControllerTracker_EmitMoney unlockableControllerTrackerEmitMoney =
                new UnlockableControllerTracker_EmitMoney(globalParams.PlayerComponents.Particle_MoneyFlow, unlockableController);
            
            Context.Container_Singleton.TryAddObject(unlockableController);
            
            MovementController movementController = new MovementController(globalParams.PlayerComponents.transform,
                globalParams.PlayerComponents.Animator, globalParams.PlayerComponents.Rigidbody, globalParams.MoveSpeed);

            AreaLinkDetector areaLinkDetector =
                new AreaLinkDetector(globalParams.PlayerComponents.transform);

            PlayerController playerController = new PlayerController(movementController, inputReceiver,
                globalParams.PlayerComponents.transform, areaLinkDetector);

            StackableContainerTracker_HoldAnimation stackableTracker =
                new StackableContainerTracker_HoldAnimation(globalParams.PlayerComponents.StackableContainer,
                    globalParams.PlayerComponents.Animator);

            Dictionary<ECollectableItemType, CollectableHandlerBase> collectableHandlers = new()
            {
                { ECollectableItemType.Money , new CollectableHandler_Money(moneyController, globalParams.PlayerComponents.transform)}
            };
            
            CollectableController collectableDetector = new CollectableController(collectableHandlers, 
                globalParams.PlayerComponents.CollectableDetector);

            PlayerInfo playerInfo = new PlayerInfo()
            {
                Instance = globalParams.PlayerComponents.gameObject,
                PlayerComponents = globalParams.PlayerComponents,
            };

            Context.Container_Singleton.TryAddObject(playerInfo);
        }
    }
}