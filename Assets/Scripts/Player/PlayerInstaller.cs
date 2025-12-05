using System;
using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Navigation;
using Scripts.Player.Input;
using Scripts.Stackable;
using Scripts.UI;
using UnityEngine;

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

            PlayerMoneyEmitter playerMoneyEmitter = new PlayerMoneyEmitter(globalParams.PlayerComponents.Particle_MoneyFlow, moneyController);
            
            MovementController movementController = new MovementController(globalParams.PlayerComponents.transform,
                globalParams.PlayerComponents.Animator, globalParams.PlayerComponents.Rigidbody, globalParams.MoveSpeed);

            AreaLinkDetector areaLinkDetector =
                new AreaLinkDetector(globalParams.PlayerComponents.transform);

            PlayerController playerController = new PlayerController(movementController, inputReceiver,
                globalParams.PlayerComponents.transform, areaLinkDetector);

            StackableContainerTracker_HoldAnimation stackableTracker =
                new StackableContainerTracker_HoldAnimation(globalParams.PlayerComponents.StackableContainer,
                    globalParams.PlayerComponents.Animator);

            PlayerInfo playerInfo = new PlayerInfo()
            {
                Instance = globalParams.PlayerComponents.gameObject,
                PlayerComponents = globalParams.PlayerComponents,
            };

            Context.Container_Singleton.TryAddObject(playerInfo);
        }
    }
}