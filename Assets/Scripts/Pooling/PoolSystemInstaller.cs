using System;
using Scripts.ContextSystem;

namespace Scripts.Pooling
{
    public class PoolSystemInstaller
    {
        [Serializable]
        public class GlobalParams
        {
            public PoolInfo LuggagePoolInfo;
            public PoolInfo CustomerPoolInfo;
            public PoolInfo MoneyPoolInfo;
        }

        public PoolSystemInstaller(GlobalParams globalParams)
        {
            GameObjectPool_Luggage gameObjectPoolLuggage = new GameObjectPool_Luggage(globalParams.LuggagePoolInfo);
            GameObjectPool_Customer gameObjectPoolCustomer = new GameObjectPool_Customer(globalParams.CustomerPoolInfo);
            GameObjectPool_Money moneyPoolInfo = new GameObjectPool_Money(globalParams.MoneyPoolInfo);

            Context.Container_Singleton.TryAddObject(gameObjectPoolLuggage);
            Context.Container_Singleton.TryAddObject(gameObjectPoolCustomer);
            Context.Container_Singleton.TryAddObject(moneyPoolInfo);
        }
    }
}