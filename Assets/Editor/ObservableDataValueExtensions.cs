using System;
using System.Reflection;
using Servable.Runtime.ObservableProperty;

namespace Servable.Editor
{
    /// <summary>
    /// Editor-only reflection bridge for displaying an observable's value in the inspector.
    /// Reads Value from the closed ObservableData&lt;T&gt; type without generic construction.
    /// </summary>
    public static class ObservableDataValueExtensions
    {
        private const BindingFlags PropertyFlags = BindingFlags.Instance | BindingFlags.Public;

        public static string GetValue(this IObservableData observable)
        {
            if (observable == null) return "null";

            for (var type = observable.GetType(); type != null; type = type.BaseType)
            {
                if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ObservableData<>))
                    continue;

                var value = type.GetProperty("Value", PropertyFlags)?.GetValue(observable);
                return Equals(value, null) ? "null" : value.ToString();
            }
            return "null";
        }
    }
}
