using System;
using UnityEngine;
using UnityObject = UnityEngine.Object;

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyResourceFile<TObject> : IAnyResourceFile<TObject> where TObject : UnityObject {
#if UNITY_EDITOR
        public const int Traits = PathTraits.File |
                                  PathTraits.Asset |
                                  PathTraits.Resource;
#endif

#pragma warning disable CS0414
        [SerializeField] string _runtimePath;

#if UNITY_EDITOR
        [SerializeField] string _extensions;
        [SerializeField] TObject _asset;
#endif
#pragma warning restore CS0414

#if !UNITY_EDITOR
        string _unpackedRuntimePath;
        bool _isRuntimePathUnpacked;
#endif

#if UNITY_EDITOR
        public string Path => RuntimePath;
#else
        public string Path {
            get {
                if (_isRuntimePathUnpacked)
                    return _unpackedRuntimePath;

                _unpackedRuntimePath = _runtimePath.UnpackSerialized(allowEmpty: true);
                _isRuntimePathUnpacked = true;
                return _unpackedRuntimePath;
            }
        }
#endif

#if UNITY_EDITOR
        public string AbsolutePath => _asset.GetAbsolutePath();
        public string RelativePath => _asset.GetRelativePath();
        public string AssetPath => _asset.GetAssetPath();
        public string PackagePath => _asset.GetPackagePath();
        public string RuntimePath => _runtimePath.UnpackSerialized(allowEmpty: true);

        public string AbsolutePathIfExists => _asset.GetAbsolutePath(Traits);
        public string RelativePathIfExists => _asset.GetRelativePath(Traits);
        public string AssetPathIfExists => _asset.GetAssetPath(Traits);
        public string PackagePathIfExists => _asset.GetPackagePath(Traits);
        public string RuntimePathIfExists => _asset.GetPath(Traits, RuntimePath);
#endif

        public TObject Load() => Resources.Load(Path, typeof(TObject)) as TObject;
        public T Load<T>() where T : TObject => Resources.Load<T>(Path);
        public TObject Load(Type type) => Resources.Load(Path, type) as TObject;

        public ResourceRequest LoadAsync() => Resources.LoadAsync(Path, typeof(TObject));
        public ResourceRequest LoadAsync<T>() where T : TObject => Resources.LoadAsync<T>(Path);
        public ResourceRequest LoadAsync(Type type) => Resources.LoadAsync(Path, type);
    }
}