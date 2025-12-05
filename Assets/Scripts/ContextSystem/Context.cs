using System;
using System.Linq;
using Scripts.Core;
using Scripts.InGameItem;
using Scripts.NPC;
using Scripts.NPC.Customer;
using Scripts.ObjectContainerSystem;
using Scripts.Player;
using UnityEngine;

namespace Scripts.ContextSystem
{
    public class Context
    {
        [Serializable]
        public class GlobalParams
        {
            public PlayerInstaller.GlobalParams PlayerParams;
            public CustomerSystemInstaller.GlobalParams CustomerParams;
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
            DeliveredLuggageTracker deliveredLuggageTracker = new DeliveredLuggageTracker();

            Container_Singleton.TryAddObject(deliveredLuggageTracker);
            
            // NEED TO BE TESTED
            var intializableComponents =
                GameObject.FindObjectsOfType<MonoBehaviour>().OfType<IInitializableComponent>();
            
            foreach (IInitializableComponent component in intializableComponents) {
                component.Initialize();
            }
            //
            
            PlayerInstaller playerInstaller = new PlayerInstaller(_globalParams.PlayerParams);
            CustomerSystemInstaller customerSystemInstaller = new CustomerSystemInstaller(_globalParams.CustomerParams);
        }
    }
}