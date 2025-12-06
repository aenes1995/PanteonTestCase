using DG.Tweening;
using Scripts.Core;
using Scripts.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.UI
{
    public class MoneyDisplayWidget : MonoBehaviour
    {
        [SerializeField] private Text _text;

        [SerializeField] private float _duration = 0.3f;
        
        private Tween _moneyTween;
        
        public void Initialize(int startValue)
        {
            MessageBus.Subscribe<OnMoneyUpdatedArgs>(OnMoneyUpdated);
            
            _text.text = "" + startValue;
        }

        private void OnMoneyUpdated(OnMoneyUpdatedArgs args)
        {
            int currentValue = args.OldValue;

            _moneyTween = DOTween.To(
                () => currentValue,
                x =>
                {
                    currentValue = x;
                    _text.text = currentValue.ToString();
                },
                args.NewValue,
                _duration
            ).SetEase(Ease.OutCubic);
        }
        
        private void OnDestroy()
        {
            MessageBus.Unsubscribe<OnMoneyUpdatedArgs>(OnMoneyUpdated);
        }
    }
}