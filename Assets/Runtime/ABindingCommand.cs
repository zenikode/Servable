using Servable.Runtime.ObservableReference;

namespace Servable.Runtime
{

    public abstract class ABindingCommand<TPayload> : ABinding
    {
        public ObservableCommandReference<TPayload> reference;

        protected virtual void Awake() => reference.AddListener(OnCommand);

        protected virtual void OnDestroy() => reference.RemoveListener(OnCommand);

        public virtual void OnCommand(TPayload payload) { }
        
    }

    
    public abstract class ABindingCommand : ABinding
    {
        public ObservableCommandReference reference;
        
        protected virtual void Awake() => reference.AddListener(OnCommand);

        protected virtual void OnDestroy() => reference.RemoveListener(OnCommand);

        public virtual void OnCommand() { }


    }
}
