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
            public WaitingLineComponents_Luggage WaitingLineComponents_Luggage;
            public WaitingLineComponents_Checkout WaitingLineComponents_Checkout;
            
            public Transform SpawnPoint;

            public PathCreator StairsPath;
            public PathCreator StairsPath_2;

            public CustomerPlane CustomerPlane;

            public int CustomerBatchCount = 5;
        }

        public CustomerSystemInstaller(GlobalParams globalParams)
        {
            DeliveredLuggageTracker deliveredLuggageTracker = new DeliveredLuggageTracker();
            
            Context.Container_Singleton.TryAddObject(deliveredLuggageTracker);
            
            // NEEDS TO BE TESTED
            var intializableComponents =
                GameObject.FindObjectsOfType<MonoBehaviour>(true).OfType<IInitializableComponent>();
            
            foreach (IInitializableComponent component in intializableComponents) {
                component.Initialize();
            }
            //
            
            WaitingLine_Luggage waitingLineLuggage =
                new WaitingLine_Luggage(globalParams.WaitingLineComponents_Luggage);

            WaitingLineProcessor waitingLineProcessor = new WaitingLineProcessor(waitingLineLuggage,
                globalParams.WaitingLineComponents_Luggage.PlayerDetector);
            
            WaitingLine_Checkout waitingLineCheckout =
                new WaitingLine_Checkout(globalParams.WaitingLineComponents_Checkout, deliveredLuggageTracker, 
                    globalParams.WaitingLineComponents_Checkout.CustomerPlane);
            
            WaitingLineProcessor waitingLineProcessor_2 = new WaitingLineProcessor(waitingLineCheckout,
                globalParams.WaitingLineComponents_Checkout.PlayerDetector);
            
            waitingLineLuggage.SetNext(waitingLineCheckout);
            

            CustomerSpawner customerSpawner = new CustomerSpawner(globalParams.SpawnPoint, waitingLineLuggage, 
                globalParams.StairsPath, globalParams.StairsPath_2, globalParams.CustomerPlane, globalParams.CustomerBatchCount);
            
            customerSpawner.Enable();
        }
    }
}