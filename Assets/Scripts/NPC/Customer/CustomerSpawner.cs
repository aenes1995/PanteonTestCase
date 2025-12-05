using System;
using System.Collections.Generic;
using FSM;
using PathCreation;
using Scripts.ContextSystem;
using Scripts.Movement;
using Scripts.Navigation;
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerSpawner
    {
        private GameObject _customerPrefabRef;
        private GameObject _luggagePrefabRef;
        private Transform _spawnPoint;
        private WaitingLineBase _firstWaitingLine;
        private PathCreator _stairsPath;
        private PathCreator _stairsPath_2;
        private CustomerPlane _customerPlane;

        // TODO: TEST REMOVE LATER
        private int _limit = 1;
        private int _currentCount;
        //
        
        // TODO: integrate pool
        public CustomerSpawner(GameObject customerPrefabRef, GameObject luggagePrefabRef, 
            Transform spawnPoint, WaitingLineBase fistWaitingLine, 
            PathCreator stairsPath, PathCreator stairsPath_2, CustomerPlane customerPlane)
        {
            _customerPrefabRef = customerPrefabRef;
            _luggagePrefabRef = luggagePrefabRef;
            _spawnPoint = spawnPoint;
            _firstWaitingLine = fistWaitingLine;
            _stairsPath = stairsPath;
            _stairsPath_2 = stairsPath_2;
            _customerPlane = customerPlane;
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
            var customerGameObj = GameObject.Instantiate(_customerPrefabRef, _spawnPoint.position, Quaternion.identity);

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

            CustomerFSM customerFsm = new CustomerFSM(new Dictionary<Enum, IFSMState>()
            {
                {CustomerFSM.EState.Idle, new CustomerState_Idle()},
                {CustomerFSM.EState.MoveTo_Stairs, new CustomerState_MoveTo_Stairs(mover, customerComponents.StackableContainer, 
                    _stairsPath, _stairsPath_2, waitingLineProgressTracker, areaLinkHandler)},
                {CustomerFSM.EState.MoveTo_Plane, new CustomerState_MoveTo_Plane(mover, _customerPlane.CustomerTarget)},
            }, CustomerFSM.EState.Idle);
            
            customerFsm.Initialize();
            
            var luggageGameObj = GameObject.Instantiate(_luggagePrefabRef, customerGameObj.transform.position + Vector3.up, Quaternion.identity);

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