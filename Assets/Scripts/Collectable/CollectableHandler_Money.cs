using DG.Tweening;
using Scripts.ContextSystem;
using Scripts.InGameItem;
using Scripts.Player;
using Scripts.Pooling;
using UnityEngine;

namespace Scripts.Collectable
{
    public class CollectableHandler_Money : CollectableHandlerBase
    {
        private MoneyController _moneyController { get; }
        private Transform _playerTransform { get; }
        
        private GameObjectPool_Money _gameObjectPoolMoney;
        
        public CollectableHandler_Money(MoneyController moneyController, Transform playerTransform)
        {
            _moneyController = moneyController;
            _playerTransform = playerTransform;

            Context.Container_Singleton.TryGetObject(out _gameObjectPoolMoney);
        }
        
        public override void Collect(ICollectableItem collectableItem)
        {
            Money money = collectableItem as Money;

            if (money == null)
                return;
            
            money.Collect();

            var amount = money.Amount;

            money.RootTransform.DOMove(_playerTransform.position, 0.2f).OnComplete(() =>
            {
                if (money.OwnerStackableContainer != null)
                {
                    bool canDequeue = money.OwnerStackableContainer.TryRemoveThis(money);

                    if (!canDequeue)
                        return;
                }
                
                _gameObjectPoolMoney.Dealloc(money.gameObject);
                _moneyController.AddMoney(amount);
            });
        }
    }
}