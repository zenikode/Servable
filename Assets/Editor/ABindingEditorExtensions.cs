using System;
using System.Reflection;
using Editor;
using Servable.Runtime;
using Servable.Runtime.ObservableProperty;
using Servable.Runtime.ObservableReference;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Servable.Editor
{
    /// <summary>
    /// Editor-only reflection helpers for bindings: validation and model lookup.
    /// Nothing here is part of the runtime API.
    /// </summary>
    public static class ABindingEditorExtensions
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public static bool IsValid(this ABinding binding)
        {
            var reference = FindFieldValue(binding, "reference");
            return ValidateReference(reference);
        }

        public static Object GetModel(this ABinding binding)
        {
            var reference = FindFieldValue(binding, "reference");
            return reference == null ? null : FindFieldValue(reference, "viewModel") as Object;
        }

        private static bool ValidateReference(object reference)
        {
            if (reference == null) return false;
            if (reference is ObservableCommandReference commandReference)
                return commandReference.IsValid();

            var expectedType = FindObservableType(reference.GetType());
            if (expectedType == null) return false;

            var viewModel = FindFieldValue(reference, "viewModel") as Object;
            var property = FindFieldValue(reference, "property") as string;
            if (!viewModel || string.IsNullOrEmpty(property)) return false;

            var info = viewModel.GetType().GetProperty(property, Flags);
            return info != null && info.PropertyType == expectedType;
        }

        private static Type FindObservableType(Type type)
        {
            while (type != null)
            {
                if (type.IsGenericType)
                {
                    var definition = type.GetGenericTypeDefinition();
                    if (definition == typeof(ObservableData<>) || definition == typeof(ObservableCommand<>))
                        return type;
                }
                type = type.BaseType;
            }
            return null;
        }

        private static object FindFieldValue(object target, string name)
        {
            if (target == null) return null;
            var type = target.GetType();
            while (type != null)
            {
                var field = type.GetField(name, Flags | BindingFlags.DeclaredOnly);
                if (field != null) return field.GetValue(target);
                type = type.BaseType;
            }
            return null;
        }
    }
}
