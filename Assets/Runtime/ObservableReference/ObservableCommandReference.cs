using System;
using System.Reflection;
using Servable.Runtime.ObservableProperty;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Servable.Runtime.ObservableReference
{
    [Serializable]
    public class ObservableCommandReference<T> : ObservableCommand<T>
    {
        private const BindingFlags PropertyFlags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;

        public Object viewModel;
        public string property;

        // Only the PropertyInfo is cached: the resolved instance is always fresh,
        // so a recreated model cannot leave a stale command behind.
        [NonSerialized] private PropertyInfo _propertyInfo;
        [NonSerialized] private Type _ownerType;
        [NonSerialized] private string _propertyName;
        [NonSerialized] private ObservableCommand<T> _target;
        [NonSerialized] private bool _hooked;

        private PropertyInfo GetPropertyInfo()
        {
            if (_propertyInfo != null && _ownerType == viewModel.GetType() && _propertyName == property)
                return _propertyInfo;

            _ownerType = viewModel.GetType();
            _propertyName = property;
            _propertyInfo = string.IsNullOrEmpty(property)
                ? null
                : _ownerType.GetProperty(property, PropertyFlags);
            return _propertyInfo;
        }

        private ObservableCommand<T> Resolve()
        {
            if (!viewModel || !Application.isPlaying)
            {
                Unhook();
                _target = null;
                return null;
            }

            var info = GetPropertyInfo();
            var resolved = info == null ? null : info.GetValue(viewModel) as ObservableCommand<T>;
            if (ReferenceEquals(resolved, this)) resolved = null;

            if (!ReferenceEquals(_target, resolved))
            {
                Unhook();
                _target = resolved;
            }

            if (!_hooked && _target != null && _onCommand != null)
            {
                _target.AddListener(OnTargetCommand);
                _hooked = true;
            }
            return _target;
        }

        private void Unhook()
        {
            if (!_hooked) return;
            if (_target != null) _target.RemoveListener(OnTargetCommand);
            _hooked = false;
        }

        private void OnTargetCommand(T payload) => _onCommand?.Invoke(payload);

        public override void AddListener(Action<T> listener)
        {
            if (listener == null) return;
            base.AddListener(listener);
            Resolve();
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
        private const BindingFlags PropertyFlags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;

        public Object viewModel;
        public string property;

        [NonSerialized] private PropertyInfo _propertyInfo;
        [NonSerialized] private Type _ownerType;
        [NonSerialized] private string _propertyName;
        [NonSerialized] private ObservableCommand _target;
        [NonSerialized] private bool _hooked;

        private PropertyInfo GetPropertyInfo()
        {
            if (_propertyInfo != null && _ownerType == viewModel.GetType() && _propertyName == property)
                return _propertyInfo;

            _ownerType = viewModel.GetType();
            _propertyName = property;
            _propertyInfo = string.IsNullOrEmpty(property)
                ? null
                : _ownerType.GetProperty(property, PropertyFlags);
            return _propertyInfo;
        }

        private ObservableCommand Resolve()
        {
            if (!viewModel || !Application.isPlaying)
            {
                Unhook();
                _target = null;
                return null;
            }

            var info = GetPropertyInfo();
            var resolved = info == null ? null : info.GetValue(viewModel) as ObservableCommand;
            if (ReferenceEquals(resolved, this)) resolved = null;

            if (!ReferenceEquals(_target, resolved))
            {
                Unhook();
                _target = resolved;
            }

            if (!_hooked && _target != null && _onCommand != null)
            {
                _target.AddListener(OnTargetCommand);
                _hooked = true;
            }
            return _target;
        }

        private void Unhook()
        {
            if (!_hooked) return;
            if (_target != null) _target.RemoveListener(OnTargetCommand);
            _hooked = false;
        }

        private void OnTargetCommand() => _onCommand?.Invoke();

        public override void AddListener(Action listener)
        {
            if (listener == null) return;
            base.AddListener(listener);
            Resolve();
        }

        public override void RemoveListener(Action listener)
        {
            base.RemoveListener(listener);
            if (_onCommand == null) Unhook();
        }

        public override void Emit() => Resolve()?.Emit();
    }
}
