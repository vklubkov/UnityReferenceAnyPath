using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace ReferenceAnyPath {
    /// Simplified DI container.
    [NoAutoStaticsCleanup]
    internal partial class DiContainer {
        static DiContainer _instance;
        public static DiContainer Global => _instance ??= new();

        [OnCodeDeinitializing]
        static void Dispose() {
            var disposables = new List<IDisposable>();
            _instance?.GetResolvedCollectionInstances(new Key(typeof(IDisposable), null), disposables);
            disposables.DisposeAll();
        }

        readonly DiContainer _parent;

        public DiContainer CreateChildContainer() => new(this);
        DiContainer(DiContainer parent = null) => _parent = parent;

        void GetResolvedCollectionInstances(Key key, List<IDisposable> results) {
            _parent?.GetResolvedCollectionInstances(key, results);

            if (!_collectionRegistrations.TryGetValue(key, out var factories))
                return;

            foreach (var factory in factories) {
                if (factory.TryGet(out var instance) && instance is IDisposable disposable)
                    results.Add(disposable);
            }
        }
    }
}