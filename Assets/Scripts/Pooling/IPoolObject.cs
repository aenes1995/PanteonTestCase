using UnityEngine;

namespace Scripts.Pooling
{
    public interface IPoolObject
    {
        void OnAllocFromPool();
        void OnDeallocToPool();
    }
}