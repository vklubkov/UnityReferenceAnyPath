using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityObject = UnityEngine.Object;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyStreamingAsset : IAnyStreamingAsset {
#if UNITY_EDITOR
        public const int Traits = PathTraits.Folder |
                                  PathTraits.File |
                                  PathTraits.Asset |
                                  PathTraits.StreamingAsset;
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

        string _streamingAssetsPath;
#endif

#if UNITY_EDITOR
        public string Path => RuntimePath;
        public string StreamingAssetsPath => Path.GetStreamingAssetsPath();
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

        public string StreamingAssetPath => _streamingAssetsPath ??= Path.GetStreamingAssetsPath();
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
    }
}
