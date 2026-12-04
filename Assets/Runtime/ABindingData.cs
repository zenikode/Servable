using Servable.Runtime.ObservableReference;

namespace Servable.Runtime
{
    public abstract class ABindingData<TData> : ABinding
    {
        public ObservableDataReference<TData> reference;
        
        protected virtual void Awake() => reference.AddListener(OnValue);

        protected virtual void OnDestroy() => reference.RemoveListener(OnValue);

        public virtual void OnValue(TData value) { }

    }
}
