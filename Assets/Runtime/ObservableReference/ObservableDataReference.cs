using System;
using System.Reflection;
using Servable.Runtime.ObservableProperty;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Servable.Runtime.ObservableReference
{
    /// <summary>
    /// An ObservableData whose value comes from another ObservableData.
    /// Uses the base ObservableData listener mechanism: subscribers live locally,
    /// the proxy keeps a single subscription to the current source.
    /// Override <see cref="ResolveSource"/> to implement another data stream.
    /// </summary>
    [Serializable]
    public class ObservableDataReference<T> : ObservableData<T>
    {
        public Object viewModel;
        public string property;

        private const BindingFlags PropertyFlags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;

        [NonSerialized] private ObservableData<T> _source;
        [NonSerialized] private bool _sourceSubscribed;
        // Cache only the PropertyInfo: the source itself is always resolved fresh.
        [NonSerialized] private PropertyInfo _propertyInfo;
        [NonSerialized] private Type _ownerType;
        [NonSerialized] private string _propertyName;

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

        /// <summary>Extension point for new streams: return the current source or null.</summary>
        protected virtual ObservableData<T> ResolveSource()
        {
            if (!viewModel || !Application.isPlaying) return null;
            var info = GetPropertyInfo();
            var resolved = info == null ? null : info.GetValue(viewModel) as ObservableData<T>;
            return ReferenceEquals(resolved, this) ? null : resolved;
        }

        protected override T GetValueCore()
        {
            RefreshSource();
            if (_source != null)
            {
                var value = _source.Value;
                LocalValue = value;
                return value;
            }
            return LocalValue;
        }

        protected override void SetValueCore(T value)
        {
            RefreshSource();
            // The source setter notifies us through OnSourceValue; notifying here too
            // would deliver the value to local listeners twice.
            if (_source != null)
                _source.Value = value;
            else
                base.SetValueCore(value);
        }

        protected override void OnTouchRequested()
        {
            RefreshSource();
            // Touch on the source comes back through OnSourceValue as well.
            if (_source != null)
                _source.Touch();
            else
                base.OnTouchRequested();
        }

        public override void AddListener(Action<T> listener)
        {
            RefreshSource(true);
            base.AddListener(listener);
        }

        public override void RemoveListener(Action<T> listener)
        {
            base.RemoveListener(listener);
            if (_onValue != null || !_sourceSubscribed) return;
            _source.RemoveListener(OnSourceValue);
            _sourceSubscribed = false;
        }

        private void RefreshSource(bool force = false)
        {
            if (!Application.isPlaying) return;
            SetSource(ResolveSource());
            if (force && _source != null && !_sourceSubscribed)
            {
                _source.AddListener(OnSourceValue);
                _sourceSubscribed = true;
            }
        }

        private void SetSource(ObservableData<T> source)
        {
            if (ReferenceEquals(_source, source)) return;
            if (ReferenceEquals(source, this))
                source = null;

            if (_source != null && _sourceSubscribed)
            {
                _sourceSubscribed = false;
                _source.RemoveListener(OnSourceValue);
            }

            _source = source;
            _sourceSubscribed = false;
            if (_source != null)
            {
                _source.AddListener(OnSourceValue);
                _sourceSubscribed = true;
            }
        }

        private void OnSourceValue(T value)
        {
            LocalValue = value;
            NotifyListeners(value);
        }

    }
    
}
