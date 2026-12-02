using System;
using System.Collections.Generic;
using static UnityEngine.Debug;

namespace ReferenceAnyPath {
    // ReSharper disable once InconsistentNaming
    internal static class IListExtensions {
        public static void DisposeAll<T>(this IList<T> disposables) where T : IDisposable {
            if (disposables == null)
                return;

            for (var i = 0; i < disposables.Count; i++) {
                var disposable = disposables[i];
                try {
                    if (disposable != null)
                        disposable.Dispose();
                }
                catch (Exception e) {
                    LogException(e);
                }
            }
        }
    }
}