using System;
using System.Collections.Generic;
using System.Linq;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        public T Resolve<T>() => Resolve<T>(id: null);
        public T Resolve<T>(object id) => (T)ResolveType(typeof(T), id);

        object ResolveType(Type type, object id) {
            if (IsCollection(type)) {
                var elementType = type.IsArray ? type.GetElementType() : type.GetGenericArguments().FirstOrDefault();
                if (elementType == null) {
                    throw new InvalidOperationException(
                        $"[Reference Any Path] No collection found for '({type.Name},{id})'.");
                }

                var allInstances = new List<object>();
                GetAllCollectionInstances(new Key(elementType, id), allInstances);

                if (type.IsArray) {
                    var array = Array.CreateInstance(elementType, allInstances.Count);
                    for (var i = 0; i < allInstances.Count; i++)
                        array.SetValue(allInstances[i], i);

                    return array;
                }
                else {
                    var listType = typeof(List<>).MakeGenericType(elementType);
                    var list = Activator.CreateInstance(listType);
                    var addMethod = listType.GetMethod("Add");
                    foreach (var instance in allInstances)
                        // ReSharper disable once PossibleNullReferenceException
                        addMethod.Invoke(list, new[] { instance });

                    return list;
                }
            }

            var key = new Key(type, id);

            if (_singleRegistrations.TryGetValue(key, out var singleFactory))
                return singleFactory.Get();

            if (_transientRegistrations.TryGetValue(key, out var transientFactory))
                return transientFactory.Get();

            if (_parent != null)
                return _parent.ResolveType(type, id);

            return Construct(key.Type);
        }

        void GetAllCollectionInstances(Key key, List<object> results) {
            _parent?.GetAllCollectionInstances(key, results);

            if (_collectionRegistrations.TryGetValue(key, out var factories)) {
                foreach (var factory in factories)
                    results.Add(factory.Get());
            }
        }
    }
}