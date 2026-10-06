using System;
using UnityEngine;

namespace Servable.Runtime.Persistency
{
    [CreateAssetMenu(menuName = "Servable/Persistency/PersistentStorageDynamic")]
    public class PersistentStorageDynamic : PersistentStorageAbstract
    {
        public override T Get<T>(string key, T defaultValue = default)
        {
            return DynamicStorageSingletone.Instance.Get(key, defaultValue);
        }

        public override void Set<T>(string key, T value)
        {
            DynamicStorageSingletone.Instance.Set(key, value);
        }

        public override void AddListener(Action onReconnect)
        {
            DynamicStorageSingletone.Instance.AddListener(onReconnect);
        }

        public override void RemoveListener(Action onReconnect)
        {
            DynamicStorageSingletone.Instance.RemoveListener(onReconnect);
        }
    }
}