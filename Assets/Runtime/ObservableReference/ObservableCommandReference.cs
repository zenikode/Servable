using System;
using Servable.Runtime.Extension;
using Servable.Runtime.ObservableProperty;

namespace Servable.Runtime.ObservableReference
{
    [Serializable]
    public class ObservableCommandReference<T>: AObservableReference<ObservableCommand<T>>
    {
        public override ObservableCommand<T> GetProperty() => viewModel.GetCommand<T>(property);

        protected override bool IsPropertyTypeValid(Type propertyType) =>
            propertyType.IsGenericType &&
            propertyType.GetGenericTypeDefinition() == typeof(ObservableCommand<>) &&
            propertyType.GenericTypeArguments[0] == typeof(T);
    }
    
    [Serializable]
    public class ObservableCommandReference: AObservableReference<ObservableCommand>
    {
        public override ObservableCommand GetProperty() => viewModel.GetCommand(property);

        protected override bool IsPropertyTypeValid(Type propertyType) => propertyType == typeof(ObservableCommand);
    }
}
