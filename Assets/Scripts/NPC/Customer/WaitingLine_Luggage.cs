using Scripts.ContextSystem;

namespace Scripts.NPC.Customer
{
    public class WaitingLine_Luggage : WaitingLineBase
    {
        public WaitingLine_Luggage(WaitingLineComponents waitingLineComponents) : base(waitingLineComponents)
        {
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