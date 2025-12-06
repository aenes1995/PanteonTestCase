using System;
using Scripts.Core;
using Scripts.NPC.Customer;
using Scripts.ObjectContainerSystem;
using Scripts.Player;
using Scripts.Pooling;
using Scripts.UI;

namespace Scripts.ContextSystem
{
    public class Context
    {
        [Serializable]
        public class GlobalParams
        {
            public PoolSystemInstaller.GlobalParams PoolParams;
            public PlayerInstaller.GlobalParams PlayerParams;
            public CustomerSystemInstaller.GlobalParams CustomerParams;
            public UIInstaller.GlobalParams UIParams;
        }

        public static ObjectContainer_Singleton Container_Singleton { get; } = new();
        public static ObjectContainer_InstanceID Container_InstanceID { get; } = new();
        
        private GlobalParams _globalParams;
        
        public Context(GlobalParams globalParams)
        {
            _globalParams = globalParams;
        }

        public void InitializeContext()
        {
            PoolSystemInstaller poolSystemInstaller = new PoolSystemInstaller(_globalParams.PoolParams);
            PlayerInstaller playerInstaller = new PlayerInstaller(_globalParams.PlayerParams);
            CustomerSystemInstaller customerSystemInstaller = new CustomerSystemInstaller(_globalParams.CustomerParams);
            UIInstaller uiInstaller = new UIInstaller(_globalParams.UIParams);
        }
    }
}