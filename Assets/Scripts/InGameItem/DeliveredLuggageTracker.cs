namespace Scripts.InGameItem
{
    public class DeliveredLuggageTracker
    {
        public int CurrentCount { get; private set; }

        public void Increase()
        {
            CurrentCount++;
        }

        public void Decrease()
        {
            if (CurrentCount == 0)
                return;
            
            CurrentCount--;
        }
    }
}