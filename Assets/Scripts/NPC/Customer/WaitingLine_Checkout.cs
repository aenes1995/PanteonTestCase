using Scripts.ContextSystem;
using Scripts.InGameItem;

namespace Scripts.NPC.Customer
{
    public class WaitingLine_Checkout : WaitingLineBase
    {
        private DeliveredLuggageTracker _deliveredLuggageTracker { get; }
        
        public WaitingLine_Checkout(WaitingLineComponents waitingLineComponents, DeliveredLuggageTracker deliveredLuggageTracker) : base(waitingLineComponents)
        {
            _deliveredLuggageTracker = deliveredLuggageTracker;
        }

        public override bool IsAvailable()
        {
            return _deliveredLuggageTracker.CurrentCount > 0;
        }

        protected override void OnEnteredHook(int customerInstanceID)
        {
        }

        protected override void OnExitedHook(int customerInstanceID)
        {
            _deliveredLuggageTracker.Decrease();

            Context.Container_InstanceID.TryGetInstance(customerInstanceID, out CustomerFSM customerFSM);
            customerFSM.SwitchState(CustomerFSM.EState.MoveTo_Plane);
            
            // get money stackable from pool
            // enqueue to StackableContainer
            // stack money on side of the area
        }
    }
}