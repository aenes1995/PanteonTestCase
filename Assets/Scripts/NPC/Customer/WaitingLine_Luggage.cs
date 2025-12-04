namespace Scripts.NPC.Customer
{
    public class WaitingLine_Luggage : WaitingLineBase
    {
        public WaitingLine_Luggage(WaitingLineComponents waitingLineComponents) : base(waitingLineComponents)
        {
        }

        protected override void OnExitedHook()
        {
            // throw luggage to player
        }
    }
}