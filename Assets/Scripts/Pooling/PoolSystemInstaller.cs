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
        }

        public PoolSystemInstaller(GlobalParams globalParams)
        {
            GameObjectPool_Luggage gameObjectPoolLuggage = new GameObjectPool_Luggage(globalParams.LuggagePoolInfo);
            GameObjectPool_Customer gameObjectPoolCustomer = new GameObjectPool_Customer(globalParams.CustomerPoolInfo);

            Context.Container_Singleton.TryAddObject(gameObjectPoolLuggage);
            Context.Container_Singleton.TryAddObject(gameObjectPoolCustomer);
        }
    }
}