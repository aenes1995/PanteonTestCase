using System;
using System.Collections.Generic;
using Scripts.ContextSystem;

namespace Scripts.Pooling
{
    public class PoolSystemInstaller
    {
        [Serializable]
        public class GlobalParams
        {
            public PoolInfo LuggagePoolInfo;
        }

        public PoolSystemInstaller(GlobalParams globalParams)
        {
            GameObjectPool_Luggage gameObjectPoolLuggage = new GameObjectPool_Luggage(globalParams.LuggagePoolInfo);

            Context.Container_Singleton.TryAddObject(gameObjectPoolLuggage);
        }
    }
}