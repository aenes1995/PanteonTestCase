using System;
using System.Collections.Generic;

namespace Scripts.ObjectContainerSystem
{
    public class ObjectContainer_Singleton
    {
        private Dictionary<Type, object> _objectsWithoutTags = new Dictionary<Type, object>();
        private Dictionary<Enum, object> _objectsWithTags = new Dictionary<Enum, object>();

        public bool TryGetObject<T>(out T result)
        {
            result = default;
            
            object value;

            bool canFoundInLocalObjects = _objectsWithoutTags.TryGetValue(typeof(T), out value);

            if (canFoundInLocalObjects)
            {
                result = (T)value;

                return true;
            }

            return false;
        }
        
        private bool TryGetObject<T>(out T result, Enum tag)
        {
            result = default;

            object value;
            
            bool canFoundInLocalObjects = _objectsWithTags.TryGetValue(tag, out value);

            if (canFoundInLocalObjects)
            {
                result = (T)value;

                return true;
            }

            return false;
        }

        public bool TryAddObject<T>(T obj)
        {
            bool canAddValue = _objectsWithoutTags.TryAdd(typeof(T), obj);

            return canAddValue;
        }

        public bool TryAddObject<T>(T obj, Enum tag)
        {
            bool canAddValue = _objectsWithTags.TryAdd(tag, obj);

            return canAddValue;
        }

        public void Clear()
        {
            _objectsWithTags.Clear();
            _objectsWithoutTags.Clear();
        }
    }
}