using System;
using System.Collections.Generic;
using Scripts.ObjectContainerSystem;
using Scripts.Player.Input;
using UnityEngine;

namespace Scripts.ContextSystem
{
    public class Context
    {
        [Serializable]
        public class GlobalParams
        {
            [SerializeField] public Transform PlayerTransform;
            [SerializeField] public Animator PlayerAnimator;
            [SerializeField] public Joystick Joystick;
            [Min(1)][SerializeField] public float MoveSpeed;
        }
        
        public ObjectContainer_Singleton Container_Singleton { get; }
        public ObjectContainer_InstanceID Container_InstanceID { get; }
        
        private GlobalParams _globalParams;
        
        public Context(GlobalParams globalParams)
        {
            _globalParams = globalParams;

            Container_Singleton = new();
            Container_InstanceID = new();
        }

        public void InitializeContext()
        {
            // do things here

            PlayerInputReceiver_Joystick inputReceiver = new PlayerInputReceiver_Joystick(_globalParams.Joystick);
            MovementController movementController = new MovementController(_globalParams.PlayerTransform,
                _globalParams.PlayerAnimator, inputReceiver, _globalParams.MoveSpeed);
        }
    }
}