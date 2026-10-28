using Servable.Runtime.ObservableProperty;
using UnityEngine;

namespace Servable.Runtime.Persistency
{
    public static class PersistencyExt
    {
        public static void ConnectStorage<T>(this ObservableData<T> self, PersistentStorageAbstract storage, string name, T def = default)
        {
            var mute = true;
            self.RemoveListener(Listener);
            self.Value = storage.Get(name, def);
            self.AddListener(Listener);
            mute = false;
            return;
            void Listener(T newValue)
            {
                if (mute) return;
                if (!Application.isPlaying) return;
                storage.Set(name, newValue);
            }
        }

    }
}