using System;
using System.Collections.Generic;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        readonly Dictionary<Key, List<Factory>> _collectionRegistrations = new();

        public void RegisterSingleInCollection<TInterface, TImplementation>(params object[] args)
            where TImplementation : TInterface =>
                RegisterSingleInCollectionWithId<TInterface, TImplementation>(collectionId: null, args);

        public void RegisterSingleInCollectionWithId<TInterface, TImplementation>(
            object collectionId, params object[] args)
                where TImplementation : TInterface {
            var abstraction = new Key(typeof(TInterface), collectionId);
            var implementation = new Key(typeof(TImplementation), null);

            if (HasSingleRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as single '{abstraction}'.");
            }

            if (HasTransientRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as transient '{abstraction}'.");
            }

            if (HasTransientRegistration(implementation)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as transient '{implementation}[]'.");
            }

            if (!TryGetCollectionRegistration(abstraction, out var factories)) {
                factories = new List<Factory>();
                _collectionRegistrations[abstraction] = factories;
            }

            if (!TryGetSingleRegistration(implementation, out var factory)) {
                factory = new Factory(
                    static (container, type, args) => container.Construct(type, args),
                    container: this, isTransient: false, implementation.Type, args);

                _singleRegistrations[implementation] = factory;
            }

            factories.Add(factory);
        }

        public void RegisterSingleInCollection<TInterface, TImplementation>(
            object singleId, params object[] args)
                where TImplementation : TInterface =>
                    RegisterSingleWithIdInCollectionWithId<TInterface, TImplementation>(
                        singleId, collectionId: null, args);

        public void RegisterSingleWithIdInCollectionWithId<TInterface, TImplementation>(
            object singleId, object collectionId, params object[] args)
                where TImplementation : TInterface {
            var abstraction = new Key(typeof(TInterface), collectionId);
            var implementation = new Key(typeof(TImplementation), singleId);

            if (HasSingleRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as single '{abstraction}'.");
            }

            if (HasTransientRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as transient '{abstraction}'.");
            }

            if (HasTransientRegistration(implementation)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as transient '{implementation}[]'.");
            }

            if (!TryGetCollectionRegistration(abstraction, out var factories)) {
                factories = new List<Factory>();
                _collectionRegistrations[abstraction] = factories;
            }

            if (!TryGetSingleRegistration(implementation, out var factory)) {
                factory = new Factory(
                    static (container, type, args) => container.Construct(type, args),
                    container: this, isTransient: false, implementation.Type, args);

                _singleRegistrations[implementation] = factory;
            }

            factories.Add(factory);
        }

        bool TryGetCollectionRegistration(Key key, out List<Factory> factories) {
            if (_collectionRegistrations.TryGetValue(key, out factories))
                return true;

            if (_parent != null)
                return _parent.TryGetCollectionRegistration(key, out factories);

            return false;
        }

        bool HasCollectionRegistration(Key key) {
            if (_collectionRegistrations.ContainsKey(key))
                return true;

            if (_parent != null)
                return _parent.HasCollectionRegistration(key);

            return false;
        }
    }
}