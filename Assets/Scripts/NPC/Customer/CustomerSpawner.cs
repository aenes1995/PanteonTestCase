using System;
using System.Collections.Generic;
using FSM;
using PathCreation;
using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Navigation;
using Scripts.Pooling;
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerSpawner
    {
        private Transform _spawnPoint;
        private WaitingLineBase _firstWaitingLine;
        private PathCreator _stairsPath;
        private PathCreator _stairsPath_2;
        private CustomerPlane _customerPlane;

        // TODO: TEST REMOVE LATER
        private int _limit = 10;
        private int _currentCount;
        //
        
        // TODO: integrate pool

        private GameObjectPool_Luggage _gameObjectPoolLuggage;
        private GameObjectPool_Customer _gameObjectPoolCustomer;
        
        public CustomerSpawner(Transform spawnPoint, WaitingLineBase fistWaitingLine, 
            PathCreator stairsPath, PathCreator stairsPath_2, CustomerPlane customerPlane)
        {
            _spawnPoint = spawnPoint;
            _firstWaitingLine = fistWaitingLine;
            _stairsPath = stairsPath;
            _stairsPath_2 = stairsPath_2;
            _customerPlane = customerPlane;

            Context.Container_Singleton.TryGetObject(out _gameObjectPoolLuggage);
            Context.Container_Singleton.TryGetObject(out _gameObjectPoolCustomer);
        }

        public void StartSpawn()
        {
            _currentCount++;

            var waitingLineTracker = SpawnCustomer();

            waitingLineTracker.OnProgressed += onProgressed;

            void onProgressed()
            {
                waitingLineTracker.OnProgressed -= onProgressed;

                if (_currentCount < _limit)
                {
                    StartSpawn();
                }
            }
        }
        
        private WaitingLineProgressTracker SpawnCustomer()
        {
            var customerGameObj = _gameObjectPoolCustomer.Alloc();
            
            customerGameObj.transform.position = _spawnPoint.position;
            customerGameObj.transform.rotation = Quaternion.identity;
            
            customerGameObj.transform.SetParent(null);
            
            int instanceID = customerGameObj.GetInstanceID();
            
            CustomerComponents customerComponents = customerGameObj.GetComponent<CustomerComponents>();

            CustomerInfo customerInfo = new CustomerInfo()
            {
                Instance = customerGameObj,
                CustomerComponents = customerComponents
            };
            
            Context.Container_InstanceID.TryAddInstance(instanceID, customerInfo);

            MovementController movementController = new MovementController(customerGameObj.transform, customerComponents.Animator,
                customerComponents.Rigidbody, customerComponents.MoveSpeed);

            AreaLinkDetector areaLinkDetector = new AreaLinkDetector(customerGameObj.transform);

            Mover mover = new Mover(movementController, customerGameObj.transform);
            AreaLinkHandler areaLinkHandler = new AreaLinkHandler(customerGameObj.transform, mover, areaLinkDetector);

            WaitingLineProgressTracker waitingLineProgressTracker = new WaitingLineProgressTracker(instanceID, _firstWaitingLine);

            Context.Container_InstanceID.TryAddInstance(instanceID, waitingLineProgressTracker);

            CustomerFSM customerFsm = new CustomerFSM(new Dictionary<Enum, IFSMState>()
            {
                {CustomerFSM.EState.Idle, new CustomerState_Idle()},
                {CustomerFSM.EState.MoveTo_Stairs, new CustomerState_MoveTo_Stairs(mover, customerComponents.StackableContainer, 
                    _stairsPath, _stairsPath_2, waitingLineProgressTracker, areaLinkHandler)},
                {CustomerFSM.EState.MoveTo_Plane, new CustomerState_MoveTo_Plane(mover, _customerPlane.CustomerTarget)},
            }, CustomerFSM.EState.Idle);
            
            customerFsm.Initialize();

            var luggageGameObj = _gameObjectPoolLuggage.Alloc();
            luggageGameObj.transform.position = customerGameObj.transform.position + Vector3.up;
            luggageGameObj.transform.rotation = Quaternion.identity;
            
            var stackableItem = luggageGameObj.GetComponent<IStackableItem>();

            customerComponents.StackableContainer.TryEnqueue(stackableItem);

            StackableContainerTracker_HoldAnimation stackableTracker =
                new StackableContainerTracker_HoldAnimation(customerComponents.StackableContainer,
                    customerComponents.Animator);
            
            Context.Container_InstanceID.TryAddInstance(instanceID, mover);
            Context.Container_InstanceID.TryAddInstance(instanceID, waitingLineProgressTracker);
            Context.Container_InstanceID.TryAddInstance(instanceID, customerFsm);
            
            waitingLineProgressTracker.Enable();
            waitingLineProgressTracker.Progress();

            return waitingLineProgressTracker;
        }
    }
}