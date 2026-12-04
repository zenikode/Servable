using System;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Servable.Runtime.ObservableProperty;

namespace Servable.Runtime.Extension
{
    /// <summary>
    /// Reflection-only bridge for [Observe] bindings: dispatches a Delegate to the
    /// typed Add/Remove of the concrete observable (including proxies), so their
    /// hook logic is still executed. No generic method construction is used.
    /// </summary>
    public static class ObservablePropertyDelegateExt
    {
        private const BindingFlags MethodFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public static void AddListener(this IObservableProperty observable, Delegate handler) =>
            Bind(observable, handler, true);

        public static void RemoveListener(this IObservableProperty observable, Delegate handler) =>
            Bind(observable, handler, false);

        private static void Bind(IObservableProperty observable, Delegate handler, bool add)
        {
            if (observable == null || handler == null) return;
            var method = FindMethod(observable.GetType(), add ? "AddListener" : "RemoveListener", handler.GetType());
            if (method == null) return;
            try
            {
                method.Invoke(observable, new object[] { handler });
            }
            catch (TargetInvocationException e) when (e.InnerException != null)
            {
                ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            }
        }

        private static MethodInfo FindMethod(Type type, string name, Type parameterType)
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                var method = current.GetMethod(name, MethodFlags, null, new[] { parameterType }, null);
                if (method != null) return method;
            }
            return null;
        }
    }
}
