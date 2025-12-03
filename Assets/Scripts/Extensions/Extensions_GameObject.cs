using UnityEngine;

namespace Scripts.Extensions
{
    public static class Extensions_GameObject
    {
        public static void SetLayerRecursively(this GameObject obj, int newLayer)
        {
            var children = obj.GetComponentsInChildren<Transform>(includeInactive: true);
            foreach (var child in children)
            {
//            Debug.Log(child.name);
                child.gameObject.layer = newLayer;
            }
        }
    }
}