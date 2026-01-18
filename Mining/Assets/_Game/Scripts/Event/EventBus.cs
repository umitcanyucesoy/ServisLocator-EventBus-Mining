using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace _Game.Scripts.Event
{
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _subscribers = new();

        public static void Subscribe<T>(UnityAction<T> handler) where T : IEvent
        {
            var type = typeof(T);
            if (!_subscribers.ContainsKey(type)) _subscribers[type] = null;
            
            _subscribers[type] = Delegate.Combine(_subscribers[type], handler);
        }

        public static void Unsubscribe<T>(UnityAction<T> handler) where T : IEvent
        {
            var type = typeof(T);
            if (_subscribers.ContainsKey(type))
            {
                var currentDelegate = _subscribers[type];
                var newDelegate = Delegate.Remove(currentDelegate, handler);

                if (newDelegate == null) _subscribers.Remove(type);
                else _subscribers[type] = newDelegate;
            }
        }
        
        public static void Fire<T>(T eventData) where T : IEvent
        {
            var type = typeof(T);
            Debug.Log($"[EventBus] Fire {type.Name}]");
            
            if (_subscribers.TryGetValue(type, out var del))
                (del as UnityAction<T>)?.Invoke(eventData);
        }
    }
}