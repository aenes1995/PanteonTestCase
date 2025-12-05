using UnityEngine;

namespace Scripts.Physics
{
    public class RootTransformProvider : MonoBehaviour
    {
        [field: SerializeField] public Transform RootTransform { get; private set; }

        public void SetRootTransform(Transform rootTransform)
        {
            RootTransform = rootTransform;
        }
    }
}