using System;
using UnityEngine;

namespace Servable.Runtime.Persistency
{
    [CreateAssetMenu(menuName = "Servable/Persistency/PersistentStorageDynamic")]
    public class PersistentStorageDynamic : PersistentStorageAbstract
    {
        public override T Get<T>(string key, T defaultValue = default)
        {
            var value = DynamicStorageSingletone.Instance.Get(key, defaultValue);
            Debug.Log($"Get {key} from {DynamicStorageSingletone.Instance.FilePathRelative} value: {value}");

            return value;
        }

        public override void Set<T>(string key, T value)
        {
            Debug.Log($"Set {key} to {DynamicStorageSingletone.Instance.FilePathRelative} value {value}");

            DynamicStorageSingletone.Instance.Set(key, value);
        }

        public override void AddListener(Action<Guid> onReconnect)
        {
            DynamicStorageSingletone.Instance.AddListener(onReconnect);
        }

        public override void RemoveListener(Action<Guid> onReconnect)
        {
            DynamicStorageSingletone.Instance.RemoveListener(onReconnect);
        }
    }
}