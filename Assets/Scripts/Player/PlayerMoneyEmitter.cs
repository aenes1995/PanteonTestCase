using Scripts.ContextSystem;
using UnityEngine;

namespace Scripts.Player
{
    public class PlayerMoneyEmitter : ContextScript
    {
        private ParticleSystem _moneyParticle { get; }
        private MoneyController _moneyController { get; }

        private int _emitPerMoney = 10;

        private float _delayDuration = 0.1f;
        private float _currentDuration;

        private int _targetEmitCount;

        public PlayerMoneyEmitter(ParticleSystem moneyParticle, MoneyController moneyController) : base(true)
        {
            _moneyParticle = moneyParticle;
            _moneyController = moneyController;

            _moneyController.OnUpdated += OnMoneyUpdated;
        }

        public override void Dispose()
        {
            _moneyController.OnUpdated -= OnMoneyUpdated;
        }
        
        private void OnMoneyUpdated(int oldValue, int newValue)
        {
            if (newValue >= oldValue)
                return;
            
            _targetEmitCount = (oldValue - newValue) / _emitPerMoney;
            _currentDuration = 0;
        }

        public override void Update()
        {
            if (_targetEmitCount <= 0)
                return;

            if (_currentDuration >= _delayDuration)
            {
                _currentDuration = 0;
                Emit();
                
                return;
            }

            _currentDuration += Time.deltaTime;
        }

        public void Emit()
        {
            _targetEmitCount--;
            _moneyParticle.Emit(new ParticleSystem.EmitParams(), 1);
        }
    }
}