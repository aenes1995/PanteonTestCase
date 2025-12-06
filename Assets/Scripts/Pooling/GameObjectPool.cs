using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Scripts.Pooling
{
    public class GameObjectPool
    {
        private readonly PoolInfo _poolInfo;
        public readonly Stack<GameObject> AvailableObjects = new();
        private readonly HashSet<GameObject> _usedObjects = new();

        public Action<GameObject> OnNewInstanceCreated;
        
        public int InitialSize => _poolInfo.InitialSize;

        public GameObjectPool(PoolInfo poolInfo)
        {
            _poolInfo = poolInfo;
            Prewarm();
        }

        private void Prewarm()
        {
            for (int i = 0; i < _poolInfo.InitialSize; i++)
            {
                var obj = CreateNewObject();
                obj.SetActive(false);
                obj.transform.SetParent(_poolInfo.PoolContainer);
                AvailableObjects.Push(obj);   // ✅ direkt stack’e ekle
            }
        }

        private GameObject CreateNewObject()
        {
            var obj = Object.Instantiate(_poolInfo.Prefab, _poolInfo.PoolContainer);
            obj.SetActive(false);
            
            OnNewInstanceCreated?.Invoke(obj);
            
            return obj;
        }
        
        public GameObject Alloc()
        {
            GameObject obj = AvailableObjects.Count > 0
                ? AvailableObjects.Pop()
                : CreateNewObject();
            
            _usedObjects.Add(obj);
            obj.SetActive(true);

            var poolObj = obj.GetComponent<IPoolObject>();
            poolObj?.OnAllocFromPool();

            return obj;
        }

        public T Alloc<T>() where T : Component, IPoolObject
        {
            var obj = Alloc();
            return obj.GetComponent<T>();
        }

        // =========================
        // DEALLOC
        // =========================
        public void Dealloc(GameObject obj)
        {
            if (!_usedObjects.Contains(obj))
                return;

            _usedObjects.Remove(obj);

            var poolObj = obj.GetComponent<IPoolObject>();
            poolObj?.OnDeallocToPool();

            obj.SetActive(false);
            obj.transform.SetParent(_poolInfo.PoolContainer);

            AvailableObjects.Push(obj);
        }
    }

}