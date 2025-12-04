namespace Scripts.NPC.Customer
{
    public class WaitingLine_Checkout : WaitingLineBase
    {
        public WaitingLine_Checkout(WaitingLineComponents waitingLineComponents) : base(waitingLineComponents)
        {
        }

        protected override void OnExitedHook(int customerInstanceID)
        {
            // stack money on side of the area
        }
    }
}