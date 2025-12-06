using Scripts.ContextSystem;
using UnityEngine;

namespace Scripts.UnlockableSystem
{
    public class UnlockableControllerTracker_EmitMoney : ContextScript
    {
        private ParticleSystem _moneyParticle;
        private UnlockableController _unlockableController;

        private int _emitPerMoney = 10;

        private float _delayDuration = 0.1f;
        private float _currentDuration;

        private int _targetEmitCount;
        private Transform _currentTarget;

        public UnlockableControllerTracker_EmitMoney(
            ParticleSystem moneyParticle,
            UnlockableController unlockableController) : base(true)
        {
            _moneyParticle = moneyParticle;
            _unlockableController = unlockableController;

            _unlockableController.OnMoneySpentForUnlockable += OnMoneySpentForUnlockable;
        }

        public override void Dispose()
        {
            _unlockableController.OnMoneySpentForUnlockable -= OnMoneySpentForUnlockable;
        }

        private void OnMoneySpentForUnlockable(int spentAmount, Transform unlockableTarget)
        {
            _targetEmitCount = spentAmount / _emitPerMoney;
            _currentDuration = 0f;
            _currentTarget = unlockableTarget;
        }

        public override void Update()
        {
            if (_targetEmitCount <= 0)
                return;

            if (_currentTarget != null)
            {
                Vector3 dir = (_currentTarget.position - _moneyParticle.transform.position).normalized;
                _moneyParticle.transform.forward = dir;
            }
            
            if (_currentDuration >= _delayDuration)
            {
                _currentDuration = 0f;
                Emit();
                return;
            }

            _currentDuration += Time.deltaTime;
        }

        private void Emit()
        {
            _targetEmitCount--;
            
            _moneyParticle.Emit(1);
        }
    }
}
