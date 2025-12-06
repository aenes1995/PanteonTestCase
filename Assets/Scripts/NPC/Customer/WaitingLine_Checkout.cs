using Scripts.ContextSystem;
using Scripts.InGameItem;
using Scripts.Pooling;
using Scripts.Stackable;
using UnityEngine;

namespace Scripts.NPC.Customer
{
    public class WaitingLine_Checkout : WaitingLineBase
    {
        private DeliveredLuggageTracker _deliveredLuggageTracker { get; }

        private CustomerPlane _customerPlane { get; }

        private WaitingLineComponents_Checkout _castedComponents;

        private GameObjectPool_Money _gameObjectPoolMoney;
        
        public WaitingLine_Checkout(WaitingLineComponents waitingLineComponents, DeliveredLuggageTracker deliveredLuggageTracker, CustomerPlane customerPlane) : base(waitingLineComponents)
        {
            _deliveredLuggageTracker = deliveredLuggageTracker;
            _customerPlane = customerPlane;

            _castedComponents = waitingLineComponents as WaitingLineComponents_Checkout;

            Context.Container_Singleton.TryGetObject(out _gameObjectPoolMoney);
        }

        public override bool IsAvailable()
        {
            return _deliveredLuggageTracker.CurrentCount > 0 && !_customerPlane.IsProcessing;
        }

        protected override void OnEnteredHook(int customerInstanceID)
        {
        }

        protected override void OnExitedHook(int customerInstanceID)
        {
            _deliveredLuggageTracker.Decrease();

            Context.Container_InstanceID.TryGetInstance(customerInstanceID, out CustomerInfo customerInfo);
            Context.Container_InstanceID.TryGetInstance(customerInstanceID, out CustomerFSM customerFSM);
            customerFSM.SwitchState(CustomerFSM.EState.MoveTo_Plane);
            
            for (int i = 0; i < _castedComponents.StackableContainers_Money.Count; i++)
            {
                var stackableContainer = _castedComponents.StackableContainers_Money[i];
                var obj = _gameObjectPoolMoney.Alloc();

                obj.transform.position = customerInfo.Instance.transform.position + Vector3.up;

                var stackableItem = obj.GetComponent<IStackableItem>();

                stackableContainer.TryAdd(stackableItem);
            }
        }
    }
}