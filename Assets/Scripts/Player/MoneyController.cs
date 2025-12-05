using System;

namespace Scripts.Player
{
    public class MoneyController
    {
        public int CurrentValue { get; private set; }

        public Action<int, int> OnUpdated;
        
        public MoneyController(int initialValue)
        {
            CurrentValue = initialValue;
        }

        public bool CanSpentMoney(int value)
        {
            if (value > CurrentValue)
                return false;
            
            return true;
        }

        public bool TrySpentMoney(int value)
        {
            if (!CanSpentMoney(value))
                return false;

            int oldValue = CurrentValue;
            CurrentValue -= value;

            OnUpdated?.Invoke(oldValue, CurrentValue);
            
            return true;
        }

        public void AddMoney(int value)
        {
            if (value < 0)
                return;

            int oldValue = CurrentValue;
            CurrentValue += value;
            
            OnUpdated?.Invoke(oldValue, CurrentValue);
        }
    }
}