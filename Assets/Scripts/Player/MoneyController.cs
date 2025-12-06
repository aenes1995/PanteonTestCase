using System;
using Scripts.Core;

namespace Scripts.Player
{
    public struct OnMoneyUpdatedArgs
    {
        public int OldValue;
        public int NewValue;
    }
    
    public class MoneyController
    {

        
        public int CurrentValue { get; private set; }

        public Action<int, int> OnUpdated;

        private OnMoneyUpdatedArgs _onMoneyUpdatedArgs = new();
        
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

            _onMoneyUpdatedArgs.OldValue = oldValue;
            _onMoneyUpdatedArgs.NewValue = CurrentValue;
            
            MessageBus.Publish(_onMoneyUpdatedArgs);
            
            return true;
        }

        public void AddMoney(int value)
        {
            if (value < 0)
                return;

            int oldValue = CurrentValue;
            CurrentValue += value;
            
            OnUpdated?.Invoke(oldValue, CurrentValue);
            
            _onMoneyUpdatedArgs.OldValue = oldValue;
            _onMoneyUpdatedArgs.NewValue = CurrentValue;
            
            MessageBus.Publish(_onMoneyUpdatedArgs);
        }
    }
}