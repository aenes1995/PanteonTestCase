using System;
using System.Collections.Generic;
using FSM;
using PathCreation;
using Scripts.ContextSystem;
using Scripts.Core;
using Scripts.Movement;
using Scripts.Navigation;
using Scripts.Pooling;
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class CustomerSpawner : ContextScript
    {
        private Transform _spawnPoint;
        private WaitingLineBase _firstWaitingLine;
        private PathCreator _stairsPath;
        private PathCreator _stairsPath_2;
        private CustomerPlane _customerPlane;

        private int _batchCount = 5;
        private int _currentCount;

        private float _spawnDelay = 1f;
        private float _currentDuration;

        private GameObjectPool_Luggage _gameObjectPoolLuggage;
        private GameObjectPool_Customer _gameObjectPoolCustomer;
        
        public CustomerSpawner(Transform spawnPoint, WaitingLineBase fistWaitingLine, 
            PathCreator stairsPath, PathCreator stairsPath_2, CustomerPlane customerPlane, int batchCount)
        {
            _spawnPoint = spawnPoint;
            _firstWaitingLine = fistWaitingLine;
            _stairsPath = stairsPath;
            _stairsPath_2 = stairsPath_2;
            _customerPlane = customerPlane;
            _batchCount = batchCount;

            Context.Container_Singleton.TryGetObject(out _gameObjectPoolLuggage);
            Context.Container_Singleton.TryGetObject(out _gameObjectPoolCustomer);
            
            MessageBus.Subscribe<OnAllCustomersTransportedArgs>(OnAllCustomersTransported);

            _gameObjectPoolCustomer.OnNewInstanceCreated += OnNewInstanceCreatedCustomer;

            InitialPreCustomerPool();
        }

        private void InitialPreCustomerPool()
        {
            foreach (var obj in _gameObjectPoolCustomer.AvailableObjects)
            {
                CreateCustomer(obj);
            }
        }

        public override void Dispose()
        {
            MessageBus.Unsubscribe<OnAllCustomersTransportedArgs>(OnAllCustomersTransported);
            
            _gameObjectPoolCustomer.OnNewInstanceCreated -= OnNewInstanceCreatedCustomer;
        }
        
        private void OnNewInstanceCreatedCustomer(GameObject obj)
        {
            CreateCustomer(obj);
            Debug.Log("CUSTOMER INSTANCE CREATED");
        }

        private void OnAllCustomersTransported(OnAllCustomersTransportedArgs args)
        {
            _currentDuration = 0;
            _currentCount = 0;
        }
        
        public override void Update()
        {
            if (_currentCount >= _batchCount)
            {
                return;
            }

            if (_currentDuration >= _spawnDelay)
            {
                _currentDuration = 0;
                
                SpawnCustomer();
                
                _currentCount++;
                return;
            }

            _currentDuration += Time.deltaTime;
        }

        private void CreateCustomer(GameObject customerGameObj)
        {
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

            Mover mover = new Mover(movementController, customerComponents.Animator, customerGameObj.transform);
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

            StackableContainerTracker_HoldAnimation stackableTracker =
                new StackableContainerTracker_HoldAnimation(customerComponents.StackableContainer,
                    customerComponents.Animator);
            
            Context.Container_InstanceID.TryAddInstance(instanceID, mover);
            Context.Container_InstanceID.TryAddInstance(instanceID, waitingLineProgressTracker);
            Context.Container_InstanceID.TryAddInstance(instanceID, customerFsm);
        }

        private void SpawnCustomer()
        {
            var obj = _gameObjectPoolCustomer.Alloc();
            obj.transform.position = _spawnPoint.position;

            Context.Container_InstanceID.TryGetInstance(obj.GetInstanceID(), out CustomerInfo customerInfo);
            
            var luggageGameObj = _gameObjectPoolLuggage.Alloc();
            luggageGameObj.transform.position = obj.transform.position + Vector3.up;
            luggageGameObj.transform.rotation = Quaternion.identity;
            
            var stackableItem = luggageGameObj.GetComponent<IStackableItem>();

            customerInfo.CustomerComponents.StackableContainer.TryAdd(stackableItem);

            Context.Container_InstanceID.TryGetInstance(obj.GetInstanceID(),
                out WaitingLineProgressTracker waitingLineProgressTracker);
            
            waitingLineProgressTracker.Enable();
            waitingLineProgressTracker.Progress();
        }
    }
}