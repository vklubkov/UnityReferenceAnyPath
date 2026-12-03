using System;

#if UNITY_EDITOR
using UnityEngine;
using UnityObject = UnityEngine.Object;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyAsset : IAnyAsset {
#if UNITY_EDITOR
        public const int Traits = PathTraits.Folder |
                                  PathTraits.File |
                                  PathTraits.Asset;

#pragma warning disable CS0414
        [SerializeField] string _extensions;
        [SerializeField] UnityObject _asset;
#pragma warning restore CS0414

        public string AbsolutePath => _asset.GetAbsolutePath();
        public string RelativePath => _asset.GetRelativePath();
        public string AssetPath => _asset.GetAssetPath();
        public string PackagePath => _asset.GetPackagePath();

        public string AbsolutePathIfExists => _asset.GetAbsolutePath(Traits);
        public string RelativePathIfExists => _asset.GetRelativePath(Traits);
        public string AssetPathIfExists => _asset.GetAssetPath(Traits);
        public string PackagePathIfExists => _asset.GetPackagePath(Traits);
    }
#endif
}
