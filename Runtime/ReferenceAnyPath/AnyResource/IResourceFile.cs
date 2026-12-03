using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityObject = UnityEngine.Object;

namespace ReferenceAnyPath {
    public interface IResourceFile : IResource, IRuntimeFile { }

    public interface IResourceFile<TObject> : IResourceFile where TObject : UnityObject {
        /// Loads the resource asset.
        [CanBeNull] TObject Load();

        /// Loads the resource asset using the specified type.
        [CanBeNull] T Load<T>() where T : TObject;

        /// Loads the resource asset, checking it against the specified type.
        [CanBeNull] TObject Load(Type type);


        // Note: unlike SceneManager.LoadSceneAsync(), there is no code
        // inside Resources.LoadAsync() that explicitly returns null,
        // but let's have [CanBeNull] here as well, for consistency.

        /// Loads the resource asset asynchronously.
        [CanBeNull] ResourceRequest LoadAsync();

        /// Loads the resource asset asynchronously, checking it against the specified type.
        [CanBeNull] ResourceRequest LoadAsync<T>() where T : TObject;

        /// Loads the resource asset asynchronously, checking it against the specified type.
        [CanBeNull] ResourceRequest LoadAsync(Type type);
    }
}