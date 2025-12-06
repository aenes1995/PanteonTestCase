using System;
using Scripts.Player;
using UnityEngine;

namespace Scripts.UnlockableSystem
{
    public class UnlockableController
    {
        private readonly MoneyController _moneyController;
        private readonly UnlockableDetector _unlockableDetector;

        public Action<int, Transform> OnMoneySpentForUnlockable;

        public UnlockableController(
            MoneyController moneyController,
            UnlockableDetector unlockableDetector)
        {
            _moneyController = moneyController;
            _unlockableDetector = unlockableDetector;

            _unlockableDetector.OnUnlockableEntered += OnUnlockableEntered;
        }

        private void OnUnlockableEntered(UnlockableContentBase unlockable)
        {
            if (unlockable == null)
                return;

            int remainingCost = unlockable.RemainingResourceCount;
            int wallet = _moneyController.CurrentValue;

            int spendAmount = Mathf.Min(wallet, remainingCost);

            if (spendAmount <= 0)
                return;

            bool spent = _moneyController.TrySpentMoney(spendAmount);
            if (!spent)
                return;

            OnMoneySpentForUnlockable?.Invoke(spendAmount, unlockable.TargetTransform);

            unlockable.Progress(spendAmount, OnUnlocked);
        }

        private void OnUnlocked(bool unlocked)
        {
        }

        public void Dispose()
        {
            _unlockableDetector.OnUnlockableEntered -= OnUnlockableEntered;
        }
    }
}