using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityObject = UnityEngine.Object;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyResourceFolder : IAnyResourceFolder {
#if UNITY_EDITOR
        public const int Traits = PathTraits.Folder |
                                  PathTraits.Asset |
                                  PathTraits.Resource;
#endif

#pragma warning disable CS0414
        [SerializeField] string _runtimePath;

#if UNITY_EDITOR
        [SerializeField] string _extensions;
        [SerializeField] UnityObject _asset;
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

        // Note:
        // The null-check makes it behave similar to the resource file loading.

        public UnityObject[] LoadAll() {
            var path = Path;
            return path == null ? Array.Empty<UnityObject>() : Resources.LoadAll(path, typeof(UnityObject));
        }

        public T[] LoadAll<T>() where T : UnityObject {
            var path = Path;
            return path == null ? Array.Empty<T>() : Resources.LoadAll<T>(path);
        }

        public UnityObject[] LoadAll(Type type) {
            var path = Path;
            return path == null ? Array.Empty<UnityObject>() : Resources.LoadAll(path, type);
        }
    }
}
