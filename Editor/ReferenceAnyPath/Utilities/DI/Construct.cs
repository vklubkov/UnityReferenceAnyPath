using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        static readonly Dictionary<Type, ConstructorInfo> _constructorCache = new();

        object Construct(Type type, object[] constructorArguments = null) {
            if (!_constructorCache.TryGetValue(type, out var constructor)) {
                var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
                if (constructors.Length == 0)
                    throw new InvalidOperationException($"[Reference Any Path] No public constructors found for '{type.Name}'.");

                constructor = constructors.OrderByDescending(c => c.GetParameters().Length).FirstOrDefault();
                _constructorCache[type] = constructor;
            }

            var parameters = constructor.GetParameters();
            var parameterInstances = new object[parameters.Length];
            var usedConstructorArguments = new bool[constructorArguments?.Length ?? 0];
            for (var i = 0; i < parameters.Length; i++) {
                var parameter = parameters[i];
                var parameterType = parameter.ParameterType;
                var isResolved = false;

                var idAttribute = parameter.GetCustomAttribute<IdAttribute>();
                object id = idAttribute?.Value;

                if (constructorArguments != null) {
                    for (var j = 0; j < constructorArguments.Length; j++) {
                        if (!usedConstructorArguments[j] &&
                            constructorArguments[j] != null &&
                            parameterType.IsAssignableFrom(constructorArguments[j].GetType())) {
                            parameterInstances[i] = constructorArguments[j];
                            usedConstructorArguments[j] = true;
                            isResolved = true;
                            break;
                        }
                    }
                }

                // Note: id for parameters is not implemented.
                if (!isResolved && CanResolve(parameterType, id)) {
                    parameterInstances[i] = ResolveType(parameterType, id);
                    isResolved = true;
                }

                if (!isResolved && parameter.HasDefaultValue) {
                    parameterInstances[i] = parameter.DefaultValue;
                    isResolved = true;
                }

                if (!isResolved) {
                    throw new InvalidOperationException(
                        $"[Reference Any Path] Cannot resolve parameter '{parameters[i].Name}' " +
                        $"of type '{parameterType.Name}' while instantiating '{type.Name}'.");
                }
            }

            return constructor.Invoke(parameterInstances);
        }

        bool CanResolve(Type type, object id) {
            if (IsCollection(type)) {
                var elementType = type.IsArray ? type.GetElementType() : type.GetGenericArguments()[0];
                if (elementType == null)
                    return false;

                return HasCollectionRegistration(new Key(elementType, id));
            }

            return HasSingleRegistration(new Key(type, id)) || HasTransientRegistration(new Key(type, id));
        }

        static bool IsCollection(Type type) =>
            type.IsArray || (type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(IEnumerable<>) ||
                type.GetGenericTypeDefinition() == typeof(IList<>) ||
                type.GetGenericTypeDefinition() == typeof(IReadOnlyList<>) ||
                type.GetGenericTypeDefinition() == typeof(ICollection<>) ||
                type.GetGenericTypeDefinition() == typeof(List<>)));
    }
}