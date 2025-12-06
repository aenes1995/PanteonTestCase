using System;
using System.Collections.Generic;

namespace Scripts.Core
{
    public static class MessageBus
    {
        private static readonly Dictionary<Type, Delegate> _listeners = new();
        
        public static void Subscribe<T>(Action<T> callback)
        {
            var type = typeof(T);

            if (_listeners.TryGetValue(type, out var existing))
                _listeners[type] = Delegate.Combine(existing, callback);
            else
                _listeners[type] = callback;
        }
        
        public static void Unsubscribe<T>(Action<T> callback)
        {
            var type = typeof(T);

            if (!_listeners.TryGetValue(type, out var existing))
                return;

            var currentDel = Delegate.Remove(existing, callback);

            if (currentDel == null)
                _listeners.Remove(type);
            else
                _listeners[type] = currentDel;
        }
        
        public static void Publish<T>(T message)
        {
            var type = typeof(T);

            if (_listeners.TryGetValue(type, out var del))
                ((Action<T>)del)?.Invoke(message);
        }

        public static void Clear()
        {
            _listeners.Clear();
        }
    }
}