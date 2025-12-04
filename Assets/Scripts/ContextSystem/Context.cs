using System;
using System.Collections.Generic;
using Scripts.ObjectContainerSystem;
using Scripts.Player;
using Scripts.Player.Input;
using UnityEngine;

namespace Scripts.ContextSystem
{
    public class Context
    {
        [Serializable]
        public class GlobalParams
        {
            public PlayerInstaller.GlobalParams PlayerParams;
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

            PlayerInstaller playerInstaller = new PlayerInstaller(_globalParams.PlayerParams);
        }
    }
}