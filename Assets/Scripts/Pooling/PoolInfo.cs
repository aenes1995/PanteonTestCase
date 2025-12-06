using System;
using UnityEngine;

namespace Scripts.Pooling
{
    [Serializable]
    public class PoolInfo
    {
        public GameObject Prefab;
        public int InitialSize;
        public Transform PoolContainer;
    }
}