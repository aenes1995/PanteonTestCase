using DG.Tweening;
using Scripts.ContextSystem;
using Scripts.Player;
using TMPro;
using UnityEngine;

namespace Scripts.UI
{
    public class MoneyDisplayWidget : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        [SerializeField] private float _duration = 0.3f;

        private MoneyController _moneyController;
        
        private Tween _moneyTween;
        
        public void Initialize()
        {
            Context.Container_Singleton.TryGetObject(out _moneyController);

            // NOTE: it would be better with a message system for unnecessary dependencies.
            _moneyController.OnUpdated += OnMoneyUpdated;
            _text.text = "" + _moneyController.CurrentValue;
        }
        
        private void OnDestroy()
        {
            _moneyController.OnUpdated -= OnMoneyUpdated;
        }

        private void OnMoneyUpdated(int oldValue, int newValue)
        {
            int currentValue = oldValue;

            _moneyTween = DOTween.To(
                () => currentValue,
                x =>
                {
                    currentValue = x;
                    _text.text = currentValue.ToString();
                },
                newValue,
                _duration
            ).SetEase(Ease.OutCubic);
        }
    }
}