using System;
using System.Collections.Generic;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        public void RegisterTransientInCollection<
            TInterface, TImplementation>(params object[] args)
                where TImplementation : TInterface =>
                    RegisterTransientInCollectionWithId<TInterface, TImplementation>(collectionId: null, args);

        public void RegisterTransientInCollectionWithId<TInterface, TImplementation>(
            object collectionId, params object[] args)
            where TImplementation : TInterface {
            var abstraction = new Key(typeof(TInterface), collectionId);
            var implementation = new Key(typeof(TImplementation), null);

            if (HasTransientRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as transient '{abstraction}'.");
            }

            if (HasSingleRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as single '{abstraction}'.");
            }

            if (HasSingleRegistration(implementation)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as single '{implementation}[]'.");
            }

            if (!TryGetCollectionRegistration(abstraction, out var factories)) {
                factories = new List<Factory>();
                _collectionRegistrations[abstraction] = factories;
            }

            if (!TryGetTransientRegistration(implementation, out var factory)) {
                factory = new Factory(
                    static (container, type, args) => container.Construct(type, args),
                    container: this, isTransient: true, implementation.Type, args);

                _transientRegistrations[implementation] = factory;
            }

            factories.Add(factory);
        }

        public void RegisterTransientWithIdInCollection<TInterface, TImplementation>(
            object transientId, params object[] args)
                where TImplementation : TInterface =>
                    RegisterTransientWithIdInCollectionWithId<TInterface, TImplementation>(
                        transientId, collectionId: null, args);

        public void RegisterTransientWithIdInCollectionWithId<TInterface, TImplementation>(
            object transientId, object collectionId, params object[] args)
            where TImplementation : TInterface {
            var abstraction = new Key(typeof(TInterface), collectionId);
            var implementation = new Key(typeof(TImplementation), transientId);

            if (HasTransientRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as transient '{abstraction}'.");
            }

            if (HasSingleRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as single '{abstraction}'.");
            }

            if (HasSingleRegistration(implementation)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as single '{implementation}[]'.");
            }

            if (!TryGetCollectionRegistration(abstraction, out var factories)) {
                factories = new List<Factory>();
                _collectionRegistrations[abstraction] = factories;
            }

            if (!TryGetTransientRegistration(implementation, out var factory)) {
                factory = new Factory(
                    static (container, type, args) => container.Construct(type, args),
                    container: this, isTransient: true, implementation.Type, args);

                _transientRegistrations[implementation] = factory;
            }

            factories.Add(factory);
        }
    }
}