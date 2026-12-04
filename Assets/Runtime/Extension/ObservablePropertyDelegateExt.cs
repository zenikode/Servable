using System;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Servable.Runtime.ObservableProperty;

namespace Servable.Runtime.Extension
{
    /// <summary>
    /// Reflection-only bridge for [Observe] bindings: adapts a Delegate to the
    /// typed listener of the concrete observable and forwards to its virtual
    /// Add/Remove methods, so proxy hook logic is still executed.
    /// </summary>
    public static class ObservablePropertyDelegateExt
    {
        private static readonly MethodInfo BindGeneric =
            typeof(ObservablePropertyDelegateExt).GetMethod(nameof(Bind), BindingFlags.Static | BindingFlags.NonPublic);

        public static void AddListener(this IObservableProperty observable, Delegate handler) =>
            BindObservable(observable, handler, true);

        public static void RemoveListener(this IObservableProperty observable, Delegate handler) =>
            BindObservable(observable, handler, false);

        private static void BindObservable(IObservableProperty observable, Delegate handler, bool add)
        {
            if (observable == null || handler == null) return;

            var parameters = handler.Method.GetParameters();
            if (parameters.Length == 0)
            {
                if (observable is ObservableCommand command)
                {
                    var action = ToDelegate<Action>(handler);
                    if (add) command.AddListener(action);
                    else command.RemoveListener(action);
                }
                return;
            }

            if (parameters.Length != 1) return;

            try
            {
                BindGeneric.MakeGenericMethod(parameters[0].ParameterType)
                    .Invoke(null, new object[] { observable, handler, add });
            }
            catch (TargetInvocationException e) when (e.InnerException != null)
            {
                ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            }
        }

        private static void Bind<T>(IObservableProperty observable, Delegate handler, bool add)
        {
            var action = ToDelegate<Action<T>>(handler);
            if (observable is ObservableData<T> data)
            {
                if (add) data.AddListener(action);
                else data.RemoveListener(action);
            }
            else if (observable is ObservableCommand<T> command)
            {
                if (add) command.AddListener(action);
                else command.RemoveListener(action);
            }
        }

        private static TDelegate ToDelegate<TDelegate>(Delegate handler) where TDelegate : Delegate
        {
            if (handler is TDelegate typed) return typed;
            return (TDelegate)Delegate.CreateDelegate(typeof(TDelegate), handler.Target, handler.Method);
        }
    }
}
