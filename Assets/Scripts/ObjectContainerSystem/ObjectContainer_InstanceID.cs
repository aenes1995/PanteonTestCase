using System;
using System.Collections.Generic;
using Scripts.Extensions;

namespace Scripts.ObjectContainerSystem
{
    public class ObjectContainer_InstanceID
    {
        public Dictionary<Type, Dictionary<int, object>> _dict = new Dictionary<Type, Dictionary<int, object>>();

        public bool TryAddInstance<T>(int instanceId, T instance)
        {
            Type rootType = typeof(T).GetRootType();

            Dictionary<int, object> instanceIdDict;
            
            bool canGetInstanceIdDict = _dict.TryGetValue(rootType, out instanceIdDict);

            if (!canGetInstanceIdDict)
            {
                instanceIdDict = new Dictionary<int, object>();

                _dict.TryAdd(rootType, instanceIdDict);
            }

            return instanceIdDict.TryAdd(instanceId, instance);
        }
        
        public bool TryGetInstance<T>(int instanceId, out T instance)
        {
            instance = default;

            Type rootType = typeof(T).GetRootType();

            bool canGetInstanceIdDict = _dict.TryGetValue(rootType, out var instanceIdDict);

            if (!canGetInstanceIdDict)
                return false;

            bool canGetInstance = instanceIdDict.TryGetValue(instanceId, out object inst);

            if (!canGetInstance)
                return false;

            if (inst is not T)
                return false;

            instance = (T)inst;
            
            return true;
        }
    }
}