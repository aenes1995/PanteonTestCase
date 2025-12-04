using System;
using PathCreation;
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
        }

        public CustomerSystemInstaller(GlobalParams globalParams)
        {
            WaitingLine_Luggage waitingLineLuggage =
                new WaitingLine_Luggage(globalParams.WaitingLineComponents_Luggage);

            WaitingLineProcessor waitingLineProcessor = new WaitingLineProcessor(waitingLineLuggage,
                globalParams.WaitingLineComponents_Luggage.CollisionChecker_ActivationTrigger);
            
            WaitingLine_Checkout waitingLineComponentsCheckout =
                new WaitingLine_Checkout(globalParams.WaitingLineComponents_Checkout);
            
            WaitingLineProcessor waitingLineProcessor_2 = new WaitingLineProcessor(waitingLineComponentsCheckout,
                globalParams.WaitingLineComponents_Checkout.CollisionChecker_ActivationTrigger);
            
            waitingLineLuggage.SetNext(waitingLineComponentsCheckout);
            

            CustomerSpawner customerSpawner = new CustomerSpawner(globalParams.CustomerPrefabRef,
                globalParams.LuggagePrefabRef, globalParams.SpawnPoint, waitingLineLuggage, globalParams.StairsPath);
            
            customerSpawner.StartSpawn();
            
        }
    }
}