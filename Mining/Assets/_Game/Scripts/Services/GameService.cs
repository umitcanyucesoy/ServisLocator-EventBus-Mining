using System;
using UnityEngine;

namespace _Game.Scripts.Services
{
    public abstract class GameService<T> : MonoBehaviour where T : MonoBehaviour
    {
        protected virtual void Awake()
        {
            ServiceLocator.Register<T>(this as T);
            OnAwake();
        }

        protected virtual void OnDestroy()
        {
            ServiceLocator.Unregister<T>();
            OnDestroyed();
        }

        protected virtual void OnAwake() {}
        protected virtual void OnDestroyed() {}
        
        public abstract void Initialize();
    }
}
