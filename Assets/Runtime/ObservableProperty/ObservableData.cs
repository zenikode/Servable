using System;
using System.Collections.Generic;
using UnityEngine;

namespace Servable.Runtime.ObservableProperty
{
    [Serializable]
    public class ObservableData<T> : IObservableData
    {
        [SerializeField]
        private T _value;
        
        protected Action<T> _onValue;
        
        public ObservableData(T value = default) => _value = value;
        public virtual T Value
        {
            get => GetValueCore();
            set => SetValueCore(value);
        }

        protected T LocalValue
        {
            get => _value;
            set => _value = value;
        }

        protected virtual T GetValueCore() => _value;

        protected virtual void SetValueCore(T value)
        {
            if (EqualityComparer<T>.Default.Equals(_value, value)) return;
            _value = value;
            Touch();
        }
        
        protected virtual void OnTouchRequested()
        {
            NotifyListeners(GetValueCore());
        }

        protected void NotifyListeners(T value)
        {
            try
            {
                _onValue?.Invoke(value);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
        
        public virtual void Touch() => OnTouchRequested();

        public virtual void AddListener(Action<T> listener)
        {
            if (listener == null) return;
            _onValue -= listener;
            _onValue += listener;
            listener.Invoke(GetValueCore());
        }

        public virtual void RemoveListener(Action<T> listener)
        {
            _onValue -= listener;
        }

    }
}
