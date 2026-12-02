using Servable.Runtime.ObservableProperty;
using Servable.Runtime.ObservableReference;
using UnityEngine;

namespace Servable.Runtime
{

    public abstract class ABindingCommand<TPayload> : ABinding
    {
        [SerializeField]
        private ObservableCommandReference<TPayload> reference;

        private ObservableCommand<TPayload> _command;
        protected ObservableCommand<TPayload> Command => _command;

        protected virtual void Awake()
        {
            _command = reference.Observable;
            _command?.AddListener(OnCommand);
        }

        protected virtual void OnDestroy() => _command?.RemoveListener(OnCommand);

        public virtual void OnCommand(TPayload payload) { }
        
        public override bool IsValid() => reference.IsValid();
        public override Object GetModel() => reference.viewModel;
    }

    
    public abstract class ABindingCommand : ABinding
    {
        [SerializeField]
        private ObservableCommandReference reference;

        private ObservableCommand _command;
        protected ObservableCommand Command => _command;

        protected virtual void Awake()
        {
            _command = reference.Observable;
            _command?.AddListener(OnCommand);
        }

        protected virtual void OnDestroy() => _command?.RemoveListener(OnCommand);

        public virtual void OnCommand() { }


        public override bool IsValid() => reference.IsValid();
        public override Object GetModel() => reference.viewModel;
    }
}
