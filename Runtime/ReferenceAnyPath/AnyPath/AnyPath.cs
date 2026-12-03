using System;

#if UNITY_EDITOR
using UnityEngine;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyPath : IAnyPath {
#if UNITY_EDITOR
        public const int Traits = PathTraits.Folder |
                                  PathTraits.File;

#pragma warning disable CS0414
        [SerializeField] string _extensions;
        [SerializeField] string _path;
#pragma warning restore CS0414

        public string AbsolutePath => _path.GetAbsolutePath();
        public string RelativePath => _path.GetRelativePath();
        public string AssetPath => _path.GetAssetPath();
        public string PackagePath => _path.GetPackagePath();

        public string AbsolutePathIfExists => _path.GetAbsolutePath(Traits);
        public string RelativePathIfExists => _path.GetRelativePath(Traits);
        public string AssetPathIfExists => _path.GetAssetPath(Traits);
        public string PackagePathIfExists => _path.GetPackagePath(Traits);
    }
#endif
}
