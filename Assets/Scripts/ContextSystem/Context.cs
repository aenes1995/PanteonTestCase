using System;
using Scripts.NPC;
using Scripts.ObjectContainerSystem;
using Scripts.Player;

namespace Scripts.ContextSystem
{
    public class Context
    {
        [Serializable]
        public class GlobalParams
        {
            public PlayerInstaller.GlobalParams PlayerParams;
            public CustomerInstaller.GlobalParams CustomerParams;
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
            CustomerInstaller customerInstaller = new CustomerInstaller(_globalParams.CustomerParams);
        }
    }
}