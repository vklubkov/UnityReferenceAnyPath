using System;
using JetBrains.Annotations;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        class Factory {
            [CanBeNull] readonly DiContainer _container;
            readonly bool _isTransient;
            [CanBeNull] readonly Type _type;
            [CanBeNull] readonly object[] _args;
            [CanBeNull] readonly Func<DiContainer, Type, object[], object> _factory;
            [CanBeNull] object _typeInstance;

            public Factory([NotNull] object instance) {
                _factory = null;
                _container = null;
                _isTransient = false;
                _type = null;
                _args = null;
                _typeInstance = instance;
            }

            public Factory(
                [NotNull] Func<DiContainer, Type, object[], object> factory,
                [NotNull] DiContainer container,
                bool isTransient,
                [NotNull] Type type,
                [CanBeNull] params object[] args) {
                _factory = factory;
                _container = container;
                _isTransient = isTransient;
                _type = type;
                _args = args;
                _typeInstance = null;
            }

            public object Get() {
                if (_isTransient)
                    return _factory?.Invoke(_container, _type, _args);

                if (_typeInstance == null)
                    _typeInstance = _factory?.Invoke(_container, _type, _args);

                return _typeInstance;
            }

            public bool TryGet(out object instance) {
                if (_typeInstance == null) {
                    instance = null;
                    return false;
                }

                instance = _typeInstance;
                return true;
            }
        }
    }
}