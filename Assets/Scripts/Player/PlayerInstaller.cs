using System;
using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Navigation;
using Scripts.Player.Input;
using Scripts.Stackable;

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
            MovementController movementController = new MovementController(globalParams.PlayerComponents.RootTransform,
                globalParams.PlayerComponents.Animator, globalParams.PlayerComponents.Rigidbody, globalParams.MoveSpeed);

            AreaLinkDetector areaLinkDetector =
                new AreaLinkDetector(globalParams.PlayerComponents.RootTransform);

            PlayerController playerController = new PlayerController(movementController, inputReceiver,
                globalParams.PlayerComponents.RootTransform, areaLinkDetector);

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