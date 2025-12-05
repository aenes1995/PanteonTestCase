using System.Collections.Generic;
using UnityEngine;

namespace Scripts.InGameItem
{
    public interface IInGameItem
    {
        Transform RootTransform { get; set; }
        public List<Collider> Colliders { get; set; }
    }
}