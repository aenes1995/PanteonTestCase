using System;
using System.Linq;
using PathCreation;
using Scripts.ContextSystem;
using Scripts.Core;
using Scripts.InGameItem;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerSystemInstaller
    {
        [Serializable]
        public class GlobalParams
        {
            public GameObject CustomerPrefabRef;
            public GameObject LuggagePrefabRef;

            public WaitingLineComponents WaitingLineComponents_Luggage;
            public WaitingLineComponents_Checkout WaitingLineComponents_Checkout;
            
            public Transform SpawnPoint;

            public PathCreator StairsPath;
            public PathCreator StairsPath_2;

            public CustomerPlane CustomerPlane;
        }

        public CustomerSystemInstaller(GlobalParams globalParams)
        {
            DeliveredLuggageTracker deliveredLuggageTracker = new DeliveredLuggageTracker();
            
            Context.Container_Singleton.TryAddObject(deliveredLuggageTracker);
            
            // NEED TO BE TESTED
            var intializableComponents =
                GameObject.FindObjectsOfType<MonoBehaviour>().OfType<IInitializableComponent>();
            
            foreach (IInitializableComponent component in intializableComponents) {
                component.Initialize();
            }
            //
            
            WaitingLine_Luggage waitingLineLuggage =
                new WaitingLine_Luggage(globalParams.WaitingLineComponents_Luggage);

            WaitingLineProcessor waitingLineProcessor = new WaitingLineProcessor(waitingLineLuggage,
                globalParams.WaitingLineComponents_Luggage.PlayerDetector);
            
            WaitingLine_Checkout waitingLineComponentsCheckout =
                new WaitingLine_Checkout(globalParams.WaitingLineComponents_Checkout, deliveredLuggageTracker);
            
            WaitingLineProcessor waitingLineProcessor_2 = new WaitingLineProcessor(waitingLineComponentsCheckout,
                globalParams.WaitingLineComponents_Checkout.PlayerDetector);
            
            waitingLineLuggage.SetNext(waitingLineComponentsCheckout);
            

            CustomerSpawner customerSpawner = new CustomerSpawner(globalParams.CustomerPrefabRef,
                globalParams.LuggagePrefabRef, globalParams.SpawnPoint, waitingLineLuggage, 
                globalParams.StairsPath, globalParams.StairsPath_2, globalParams.CustomerPlane);
            
            customerSpawner.StartSpawn();
            
        }
    }
}