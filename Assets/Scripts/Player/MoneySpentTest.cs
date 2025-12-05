using System;
using Scripts.ContextSystem;
using Scripts.Core;
using UnityEngine;

namespace Scripts.Player
{
    public class MoneySpentTest : MonoBehaviour
    {
        [SerializeField] private PlayerDetector _playerDetector;

        [SerializeField] private int _amount = 100;
        
        public bool IsInitialized { get; set; }

        private MoneyController _moneyController;

        private void Awake()
        {
            _playerDetector.OnPlayerDetected += OnDetected;
        }

        private void OnDestroy()
        {
            _playerDetector.OnPlayerDetected -= OnDetected;
        }

        private void OnDetected(PlayerComponents obj)
        {
            if (_moneyController == null)
            {
                Context.Container_Singleton.TryGetObject(out _moneyController);
            }
            
            _moneyController.TrySpentMoney(_amount);
        }
    }
}