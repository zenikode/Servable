using System;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Servable.Runtime.ObservableReference
{
    public abstract class AObservableReference<T> where T: class
    {
        private const float CacheLifetime = 5f;

        public Object viewModel;
        public string property;
        
        //cache
        private float _cacheLifetime;
        private T _observable;
        private T GetObservable()
        {
            if (!viewModel) return null;

            if (Application.isPlaying && _cacheLifetime < Time.realtimeSinceStartup)
            { 
                _observable = null;
            }

            if (_observable == null)
            {
                // Вне play mode не вызываем геттер: проброшенные проперти могут
                // инстанцировать префабы (в том числе при выходе из play mode).
                if (!Application.isPlaying) return null;
                _observable = GetProperty();
                _cacheLifetime = Time.realtimeSinceStartup + CacheLifetime;
            } 
            return _observable;
        }
        public T Observable => GetObservable();
        public abstract T GetProperty();

        // Проверка только по метаданным — без вызова геттера и без сайд-эффектов в редакторе.
        public bool IsValid()
        {
            if (!viewModel || string.IsNullOrEmpty(property)) return false;
            var info = viewModel.GetType().GetProperty(property,
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
            return info != null && IsPropertyTypeValid(info.PropertyType);
        }

        protected abstract bool IsPropertyTypeValid(Type propertyType);
    }
}
