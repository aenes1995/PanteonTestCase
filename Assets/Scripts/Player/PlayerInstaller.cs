using System;
using Scripts.Player.Input;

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
                globalParams.PlayerComponents.Animator, inputReceiver, globalParams.MoveSpeed);
        }
    }
}