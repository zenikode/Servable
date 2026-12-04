using System;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Servable.Runtime.ObservableProperty;

namespace Servable.Editor
{
    /// <summary>
    /// Editor-only reflection bridge for displaying an observable's value in the inspector.
    /// Value itself stays a normal typed property on ObservableData&lt;T&gt;.
    /// </summary>
    public static class ObservableDataValueExtensions
    {
        private static readonly MethodInfo GetValueGeneric =
            typeof(ObservableDataValueExtensions).GetMethod(nameof(GetValueOf), BindingFlags.Static | BindingFlags.NonPublic);

        public static string GetValue(this IObservableData observable)
        {
            if (observable == null) return "null";

            var type = observable.GetType();
            while (type != null)
            {
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ObservableData<>))
                {
                    try
                    {
                        return (string)GetValueGeneric.MakeGenericMethod(type.GenericTypeArguments[0])
                            .Invoke(null, new object[] { observable });
                    }
                    catch (TargetInvocationException e) when (e.InnerException != null)
                    {
                        ExceptionDispatchInfo.Capture(e.InnerException).Throw();
                    }
                }
                type = type.BaseType;
            }
            return "null";
        }

        private static string GetValueOf<T>(IObservableData observable)
        {
            var value = ((ObservableData<T>)observable).Value;
            return Equals(value, null) ? "null" : value.ToString();
        }
    }
}
