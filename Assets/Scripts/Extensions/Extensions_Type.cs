using System;
using Scripts.ContextSystem;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Scripts.Extensions
{
    public static class Extensions_Type
    {
        private static bool IsTypeValid(Type type)
        {
            if (type == typeof(object))
                return false;

            if (type == typeof(ContextScript))
                return false;
            
            if (type == typeof(MonoBehaviour))
                return false;
            
            if (type == typeof(Component))
                return false;
            
            if (type == typeof(Object))
                return false;

            return true;
        }
        
        public static Type GetRootType(this Type self)
        {
            var baseType = self.BaseType;
            
            if (IsTypeValid(baseType))
            {
                return GetRootType(self.BaseType);
            }

            return self;
        }
    }
}