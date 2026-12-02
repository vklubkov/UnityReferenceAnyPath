using System;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        public void RegisterInstance<TImplementation>(TImplementation instance) =>
            RegisterInstanceWithId(instance, id: null);

        public void RegisterInstance<TInterface, TImplementation>(TImplementation instance)
            where TImplementation : TInterface =>
                RegisterInstanceWithId<TInterface, TImplementation>(instance, id: null);

        public void RegisterInstanceWithId<TImplementation>(TImplementation instance, object id) =>
            RegisterInstanceWithId<TImplementation, TImplementation>(instance, id);

        public void RegisterInstanceWithId<TInterface, TImplementation>(
            TImplementation instance, object id)
                where TImplementation : TInterface {
            var abstraction = new Key(typeof(TInterface), id);
            var implementation = new Key(typeof(TImplementation), id);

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

            if (HasCollectionRegistration(abstraction)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as collection '{abstraction}[]'.");
            }

            if (HasCollectionRegistration(implementation)) {
                throw new InvalidOperationException(
                    $"[Reference Any Path] Type '{implementation}' " +
                    $"already registered as collection '{implementation}[]'.");
            }

            if (!TryGetSingleRegistration(implementation, out var factory)) {
                factory = new Factory(instance);
                _singleRegistrations[implementation] = factory;
            }

            _singleRegistrations[abstraction] = factory;
        }
    }
}