namespace Scripts.Player
{
    public class MoneyController
    {
        public int CurrentValue { get; private set; }
        
        public MoneyController(int initialValue)
        {
            CurrentValue = initialValue;
        }

        public bool CanSpentMoney(int value)
        {
            return false;
        }

        public bool TrySpentMoney(int value)
        {
            return false;
        }
    }
}