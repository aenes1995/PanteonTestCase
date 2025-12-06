using Scripts.ContextSystem;

namespace Scripts.NPC.Customer
{
    public class WaitingLine_Luggage : WaitingLineBase
    {
        private WaitingLineComponents_Luggage _castedComponents;  
        
        public WaitingLine_Luggage(WaitingLineComponents waitingLineComponents) : base(waitingLineComponents)
        {
            _castedComponents = waitingLineComponents as WaitingLineComponents_Luggage;
        }

        public override bool IsAvailable()
        {
            return _castedComponents.AreaStatus_Part2.IsEnabled;
        }

        protected override void OnExitedHook(int customerInstanceID)
        {
            // Context.Container_InstanceID.TryGetInstance(customerInstanceID, out CustomerInfo customer);
            Context.Container_InstanceID.TryGetInstance(customerInstanceID, out CustomerFSM customerFSM);
            
            customerFSM.SwitchState(CustomerFSM.EState.MoveTo_Stairs);
            // throw luggage to player
        }
    }
}