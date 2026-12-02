using System;
using System.Collections.Generic;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        readonly Dictionary<Key, Factory> _singleRegistrations = new();

        public void RegisterSingle<TImplementation>(params object[] args) =>
            RegisterSingleWithId<TImplementation>(id: null, args);

        public void RegisterSingleWithId<TImplementation>(object id, params object[] args) =>
            RegisterSingleWithId<TImplementation, TImplementation>(id, args);

        public void RegisterSingle<
            TInterface, TImplementation>(params object[] args)
            where TImplementation : TInterface =>
            RegisterSingleWithId<TInterface, TImplementation>(id: null, args);

        public void RegisterSingle<
            TInterface1, TInterface2,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2 =>
            RegisterSingleWithId<TInterface1, TInterface2,
                TImplementation>(id: null, args);

        public void RegisterSingleWithId<
            TInterface1, TInterface2,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2 {
            RegisterSingleWithId<TInterface1, TImplementation>(id, args);
            RegisterSingleWithId<TInterface2, TImplementation>(id, args);
        }

        public void RegisterSingle<
            TInterface1, TInterface2, TInterface3,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3 =>
            RegisterSingleWithId<TInterface1, TInterface2, TInterface3,
                TImplementation>(id: null, args);

        public void RegisterSingleWithId<
            TInterface1, TInterface2, TInterface3,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3 {
            RegisterSingleWithId<TInterface1, TImplementation>(id, args);
            RegisterSingleWithId<TInterface2, TImplementation>(id, args);
            RegisterSingleWithId<TInterface3, TImplementation>(id, args);
        }

        public void RegisterSingle<
            TInterface1, TInterface2,
            TInterface3, TInterface4,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2,
            TInterface3, TInterface4 =>
            RegisterSingleWithId<TInterface1, TInterface2,
                TInterface3, TInterface4,
                TImplementation>(id: null, args);

        public void RegisterSingle<
            TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5 =>
            RegisterSingleWithId<TInterface1, TInterface2, TInterface3,
                TInterface4, TInterface5, TImplementation>(id: null, args);

        public void RegisterSingleWithId<
            TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5 {
            RegisterSingleWithId<TInterface1, TImplementation>(id, args);
            RegisterSingleWithId<TInterface2, TImplementation>(id, args);
            RegisterSingleWithId<TInterface3, TImplementation>(id, args);
            RegisterSingleWithId<TInterface4, TImplementation>(id, args);
            RegisterSingleWithId<TInterface5, TImplementation>(id, args);
        }

        public void RegisterSingleWithId<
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

        public void RegisterSingle<
            TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5, TInterface6,
            TImplementation>(params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5, TInterface6 {
            RegisterSingleWithId<TInterface1, TInterface2, TInterface3,
                TInterface4, TInterface5, TInterface6,
                TImplementation>(id: null, args);
        }

        public void RegisterSingleWithId<
            TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5, TInterface6,
            TImplementation>(object id, params object[] args)
            where TImplementation : TInterface1, TInterface2, TInterface3,
            TInterface4, TInterface5, TInterface6 {
            RegisterSingleWithId<TInterface1, TImplementation>(id, args);
            RegisterSingleWithId<TInterface2, TImplementation>(id, args);
            RegisterSingleWithId<TInterface3, TImplementation>(id, args);
            RegisterSingleWithId<TInterface4, TImplementation>(id, args);
            RegisterSingleWithId<TInterface5, TImplementation>(id, args);
            RegisterSingleWithId<TInterface6, TImplementation>(id, args);
        }

        public void RegisterSingleWithId<
            TInterface, TImplementation>(object id, params object[] args)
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
                factory = new Factory(
                    static (container, type, args) => container.Construct(type, args),
                    container: this, isTransient: false, implementation.Type, args);

                _singleRegistrations[implementation] = factory;
            }

            _singleRegistrations[abstraction] = factory;
        }

        bool HasSingleRegistration(Key key) {
            if (_singleRegistrations.ContainsKey(key))
                return true;

            if (_parent != null)
                return _parent.HasSingleRegistration(key);

            return false;
        }

        bool TryGetSingleRegistration(Key key, out Factory factory) {
            if (_singleRegistrations.TryGetValue(key, out factory))
                return true;

            if (_parent != null)
                return _parent.TryGetSingleRegistration(key, out factory);

            return false;
        }
    }
}