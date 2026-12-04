using System;
using Servable.Runtime.Extension;
using Servable.Runtime.ObservableProperty;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Servable.Runtime.ObservableReference
{
    [Serializable]
    public class ObservableCommandReference<T> : ObservableCommand<T>
    {
        private const float CacheLifetime = 5f;

        public Object viewModel;
        public string property;

        private float _nextResolveTime;
        private ObservableCommand<T> _cached;
        private bool _hooked;

        private ObservableCommand<T> Resolve()
        {
            if (!viewModel || !Application.isPlaying)
            {
                UpdateCache(null);
                return null;
            }
            if (ReferenceEquals(_cached, this))
            {
                UpdateCache(null);
                return null;
            }
            if (Time.realtimeSinceStartup >= _nextResolveTime || (_cached == null && _onCommand != null))
            {
                var resolved = viewModel.GetCommand<T>(property);
                if (ReferenceEquals(resolved, this)) resolved = null;
                UpdateCache(resolved);
            }
            return _cached;
        }

        private void UpdateCache(ObservableCommand<T> resolved)
        {
            if (ReferenceEquals(_cached, resolved))
            {
                _nextResolveTime = Time.realtimeSinceStartup + CacheLifetime;
                return;
            }

            Unhook();
            _cached = resolved;
            _nextResolveTime = Time.realtimeSinceStartup + CacheLifetime;
            if (_cached == null || _onCommand == null) return;
            _cached.AddListener(OnTargetCommand);
            _hooked = true;
        }

        private void EnsureHooked()
        {
            var resolved = Resolve();
            if (_hooked || resolved == null || _onCommand == null) return;
            resolved.AddListener(OnTargetCommand);
            _hooked = true;
        }

        private void Unhook()
        {
            if (!_hooked) return;
            if (_cached != null) _cached.RemoveListener(OnTargetCommand);
            _hooked = false;
        }

        private void OnTargetCommand(T payload) => _onCommand?.Invoke(payload);

        public override void AddListener(Action<T> listener)
        {
            if (listener == null) return;
            base.AddListener(listener);
            EnsureHooked();
        }

        public override void RemoveListener(Action<T> listener)
        {
            base.RemoveListener(listener);
            if (_onCommand == null) Unhook();
        }

        public override void Emit(T payload) => Resolve()?.Emit(payload);


    }

    [Serializable]
    public class ObservableCommandReference : ObservableCommand
    {
        private const float CacheLifetime = 5f;

        public Object viewModel;
        public string property;

        private float _nextResolveTime;
        private ObservableCommand _cached;
        private bool _hooked;
        
        private ObservableCommand Resolve()
        {
            if (!viewModel || !Application.isPlaying)
            {
                UpdateCache(null);
                return null;
            }
            if (ReferenceEquals(_cached, this))
            {
                UpdateCache(null);
                return null;
            }
            if (Time.realtimeSinceStartup >= _nextResolveTime || (_cached == null && _onCommand != null))
            {
                var resolved = viewModel.GetCommand(property);
                if (ReferenceEquals(resolved, this)) resolved = null;
                UpdateCache(resolved);
            }
            return _cached;
        }

        private void UpdateCache(ObservableCommand resolved)
        {
            if (ReferenceEquals(_cached, resolved))
            {
                _nextResolveTime = Time.realtimeSinceStartup + CacheLifetime;
                return;
            }

            Unhook();
            _cached = resolved;
            _nextResolveTime = Time.realtimeSinceStartup + CacheLifetime;
            if (_cached == null || _onCommand == null) return;
            _cached.AddListener(OnTargetCommand);
            _hooked = true;
        }

        private void EnsureHooked()
        {
            var resolved = Resolve();
            if (_hooked || resolved == null || _onCommand == null) return;
            resolved.AddListener(OnTargetCommand);
            _hooked = true;
        }

        private void Unhook()
        {
            if (!_hooked) return;
            if (_cached != null) _cached.RemoveListener(OnTargetCommand);
            _hooked = false;
        }

        private void OnTargetCommand() => _onCommand?.Invoke();

        public override void AddListener(Action listener)
        {
            if (listener == null) return;
            base.AddListener(listener);
            EnsureHooked();
        }

        public override void RemoveListener(Action listener)
        {
            base.RemoveListener(listener);
            if (_onCommand == null) Unhook();
        }

        public override void Emit() => Resolve()?.Emit();


    }
}
