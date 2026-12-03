using System;
using JetBrains.Annotations;
using UnityObject = UnityEngine.Object;

namespace ReferenceAnyPath {
    public interface IResourceFolder : IResource, IRuntimeFolder {
        /// Loads all resources in the folder.
        [NotNull] UnityObject[] LoadAll();

        /// Loads all resources of the specified type in the folder.
        [NotNull] T[] LoadAll<T>() where T : UnityObject;

        /// Loads all resources of the specified type in the folder.
        [NotNull] UnityObject[] LoadAll(Type type);
    }
}