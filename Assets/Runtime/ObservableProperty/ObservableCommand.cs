using System;
using UnityEngine;

namespace Servable.Runtime.ObservableProperty
{
    public class ObservableCommand : IObservableProperty
    {
        protected Action _onCommand;
        
        public virtual void AddListener(Action listener)
        {
            if (listener == null) return;
            _onCommand -= listener;
            _onCommand += listener;
        }

        public virtual void RemoveListener(Action listener)
        {
            _onCommand -= listener;
        }

        public virtual void Emit()
        {
            try
            {
                _onCommand?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

    }
    
    public class ObservableCommand<TPayload> : IObservableProperty
    {
        protected Action<TPayload> _onCommand;
       

        public virtual void AddListener(Action<TPayload> listener)
        {
            if (listener == null) return;
            _onCommand -= listener;
            _onCommand += listener;
        }

        public virtual void RemoveListener(Action<TPayload> listener)
        {
            _onCommand -= listener;
        }

        public virtual void Emit(TPayload payload)
        {
            try
            {
                _onCommand?.Invoke(payload);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

    }
}
