using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Game.Scripts.Services
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new();

        public static void Register<T>(T service)
        {
            var type = typeof(T);
            if (!_services.ContainsKey(type))
            {
                _services.Add(type, service);
                Debug.Log($"[ServiceLocator] Registered: {type.Name}");
            }
            else
                Debug.LogWarning($"[ServiceLocator] Service {type.Name} is already registered!");
        }

        public static void Unregister<T>()
        {
            var type = typeof(T);
            if (_services.ContainsKey(type))
            {
                _services.Remove(type);
                Debug.Log($"[ServiceLocator] Unregistered: {type.Name}");
            }
        }

        public static T Get<T>()
        {
            var type = typeof(T);
            if (_services.TryGetValue(type, out var service))
                return (T)service;

            Debug.LogWarning($"[ServiceLocator] Service {type.Name} not found!");
            return default;
        }
    }
}