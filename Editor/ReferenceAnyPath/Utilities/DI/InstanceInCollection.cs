using System;
using System.Collections.Generic;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        public void RegisterInstanceInCollection<TImplementation>(TImplementation instance, params object[] args) =>
            RegisterInstanceInCollectionWithId<TImplementation, TImplementation>(instance, collectionId: null, args);

        public void RegisterInstanceInCollection<TInterface, TImplementation>(
            TImplementation instance, params object[] args)
                where TImplementation : TInterface =>
                    RegisterInstanceInCollectionWithId<TInterface, TImplementation>(
                        instance, collectionId: null, args);

        public void RegisterInstanceInCollectionWithId<TImplementation>(
            TImplementation instance, object collectionId, params object[] args) =>
                RegisterInstanceInCollectionWithId<TImplementation, TImplementation>(instance, collectionId, args);

        public void RegisterInstanceInCollectionWithId<TInterface, TImplementation>(
            TImplementation instance, object collectionId, params object[] args)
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
                factory = new Factory(instance);
                _singleRegistrations[implementation] = factory;
            }

            factories.Add(factory);
        }

        public void RegisterInstanceWithIdInCollectionWithId<TImplementation>(
            TImplementation instance, object instanceId, object collectionId, params object[] args) =>
                RegisterInstanceWithIdInCollectionWithId<TImplementation, TImplementation>(
                    instance, instanceId, collectionId, args);

        public void RegisterInstanceWithIdInCollectionWithId<TInterface, TImplementation>(
            TImplementation instance, object instanceId, object collectionId, params object[] args)
                where TImplementation : TInterface {
            var abstraction = new Key(typeof(TInterface), collectionId);
            var implementation = new Key(typeof(TImplementation), instanceId);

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
                factory = new Factory(instance);
                _singleRegistrations[implementation] = factory;
            }

            factories.Add(factory);
        }
    }
}