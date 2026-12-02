using Servable.Runtime.ObservableProperty;
using Servable.Runtime.ObservableReference;
using UnityEngine;

namespace Servable.Runtime
{
    public abstract class ABindingData<TData> : ABinding
    {
        [SerializeField]
        private ObservableDataReference<TData> reference;

        // Резолвим один раз в Awake и используем тот же объект при отписке в OnDestroy:
        // повторный резолв после выхода из play mode дёргал бы проброшенный геттер.
        private ObservableData<TData> _data;
        protected ObservableData<TData> Data => _data;

        protected virtual void Awake()
        {
            _data = reference.Observable;
            _data?.AddListener(OnValue);
        }

        protected virtual void OnDestroy() => _data?.RemoveListener(OnValue);

        public virtual void OnValue(TData value) { }

        public override bool IsValid() => reference.IsValid();
        public override Object GetModel() => reference.viewModel;
    }
}
