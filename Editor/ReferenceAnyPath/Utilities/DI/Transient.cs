using System;
using System.Collections.Generic;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        readonly Dictionary<Key, Factory> _transientRegistrations = new();

        public void RegisterTransient<TImplementation>(params object[] args) =>
            RegisterTransientWithId<TImplementation>(id: null, args);

        public void RegisterTransientWithId<TImplementation>(object id, params object[] args) =>
            RegisterTransientWithId<TImplementation, TImplementation>(id, args);

        public void RegisterTransient<
            TInterface, TImplementation>(params object[] args)
            where TImplementation : TInterface =>
            RegisterTransientWithId<TInterface, TImplementation>(id: null, args);

        public void RegisterTransient<
            TInterface1, TInterface2,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2 =>
            RegisterTransientWithId<TInterface1, TInterface2,
                TImplementation>(id: null, args);

        public void RegisterTransientWithId<
            TInterface1, TInterface2,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2 {
            RegisterTransientWithId<TInterface1, TImplementation>(id, args);
            RegisterTransientWithId<TInterface2, TImplementation>(id, args);
        }

        public void RegisterTransient<
            TInterface1, TInterface2, TInterface3,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3 =>
            RegisterTransientWithId<TInterface1, TInterface2, TInterface3,
                TImplementation>(id: null, args);

        public void RegisterTransientWithId<
            TInterface1, TInterface2, TInterface3,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3 {
            RegisterTransientWithId<TInterface1, TImplementation>(id, args);
            RegisterTransientWithId<TInterface2, TImplementation>(id, args);
            RegisterTransientWithId<TInterface3, TImplementation>(id, args);
        }

        public void RegisterTransient<
            TInterface1, TInterface2,
            TInterface3, TInterface4,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2,
            TInterface3, TInterface4 =>
            RegisterSingleWithId<TInterface1, TInterface2,
                TInterface3, TInterface4,
                TImplementation>(id: null, args);

        public void RegisterTransient<
            TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5 =>
            RegisterSingleWithId<TInterface1, TInterface2, TInterface3,
                TInterface4, TInterface5, TImplementation>(id: null, args);

        public void RegisterTransientWithId<
            TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5 {
            RegisterTransientWithId<TInterface1, TImplementation>(id, args);
            RegisterTransientWithId<TInterface2, TImplementation>(id, args);
            RegisterTransientWithId<TInterface3, TImplementation>(id, args);
            RegisterTransientWithId<TInterface4, TImplementation>(id, args);
            RegisterTransientWithId<TInterface5, TImplementation>(id, args);
        }

        public void RegisterTransientWithId<
            TInterface1, TInterface2,
            TInterface3, TInterface4,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2,
            TInterface3, TInterface4 {
            RegisterSingleWithId<TInterface1, TImplementation>(id, args);
            RegisterSingleWithId<TInterface2, TImplementation>(id, args);
            RegisterSingleWithId<TInterface3, TImplementation>(id, args);
            RegisterSingleWithId<TInterface4, TImplementation>(id, args);
        }

        public void RegisterTransient<
            TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5, TInterface6,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5, TInterface6 {
            RegisterTransientWithId<TInterface1, TInterface2, TInterface3,
                TInterface4, TInterface5, TInterface6,
                TImplementation>(id: null, args);
        }

        public void RegisterTransientWithId<
            TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5, TInterface6,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5, TInterface6 {
            RegisterTransientWithId<TInterface1, TImplementation>(id, args);
            RegisterTransientWithId<TInterface2, TImplementation>(id, args);
            RegisterTransientWithId<TInterface3, TImplementation>(id, args);
            RegisterTransientWithId<TInterface4, TImplementation>(id, args);
            RegisterTransientWithId<TInterface5, TImplementation>(id, args);
            RegisterTransientWithId<TInterface6, TImplementation>(id, args);
        }

        public void RegisterTransientWithId<
            TInterface, TImplementation>(object id, params object[] args)
            where TImplementation : TInterface {
            var abstraction = new Key(typeof(TInterface), id);
            var implementation = new Key(typeof(TImplementation), id);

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

            if (!TryGetTransientRegistration(implementation, out var factory)) {
                factory = new Factory(
                    static (container, type, args) => container.Construct(type, args),
                    container: this, isTransient: true, implementation.Type, args);

                _transientRegistrations[implementation] = factory;
            }

            _transientRegistrations[abstraction] = factory;
        }

        bool HasTransientRegistration(Key key) {
            if (_transientRegistrations.ContainsKey(key))
                return true;

            if (_parent != null)
                return _parent.HasTransientRegistration(key);

            return false;
        }

        bool TryGetTransientRegistration(Key key, out Factory factory) {
            if (_transientRegistrations.TryGetValue(key, out factory))
                return true;

            if (_parent != null)
                return _parent.TryGetTransientRegistration(key, out factory);

            return false;
        }
    }
}