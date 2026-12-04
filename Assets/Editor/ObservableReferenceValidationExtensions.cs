using System;
using System.Reflection;
using Servable.Runtime.ObservableProperty;
using Servable.Runtime.ObservableReference;

namespace Editor
{
    /// <summary>
    /// Reflection-only validation of serialized observable references.
    /// The reference types stay plain data holders with no validation logic.
    /// </summary>
    public static class ObservableReferenceValidationExtensions
    {
        private const BindingFlags PropertyFlags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;

        public static bool IsValid<T>(this ObservableDataReference<T> reference) =>
            IsValid(reference.viewModel, reference.property,
                type => type.IsGenericType &&
                        type.GetGenericTypeDefinition() == typeof(ObservableData<>) &&
                        type.GenericTypeArguments[0] == typeof(T));

        public static bool IsValid<T>(this ObservableCommandReference<T> reference) =>
            IsValid(reference.viewModel, reference.property,
                type => type.IsGenericType &&
                        type.GetGenericTypeDefinition() == typeof(ObservableCommand<>) &&
                        type.GenericTypeArguments[0] == typeof(T));

        public static bool IsValid(this ObservableCommandReference reference) =>
            IsValid(reference.viewModel, reference.property,
                type => type == typeof(ObservableCommand));

        private static bool IsValid(UnityEngine.Object viewModel, string property, Func<Type, bool> check)
        {
            if (!viewModel || string.IsNullOrEmpty(property)) return false;
            var info = viewModel.GetType().GetProperty(property, PropertyFlags);
            return info != null && check(info.PropertyType);
        }
    }
}
