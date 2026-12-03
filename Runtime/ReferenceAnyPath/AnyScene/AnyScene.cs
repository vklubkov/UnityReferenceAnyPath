using System;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyScene : IAnyScene {
#if UNITY_EDITOR
        public const int Traits = PathTraits.File |
                                  PathTraits.Asset |
                                  PathTraits.Scene;

#pragma warning disable CS0414
        [SerializeField] string _extensions = "unity";
        [SerializeField] SceneAsset _asset;
#pragma warning restore CS0414

        public string AbsolutePath => _asset.GetAbsolutePath();
        public string RelativePath => _asset.GetRelativePath();
        public string AssetPath => _asset.GetAssetPath();
        public string PackagePath => _asset.GetPackagePath();

        public string AbsolutePathIfExists => _asset.GetAbsolutePath(Traits);
        public string RelativePathIfExists => _asset.GetRelativePath(Traits);
        public string AssetPathIfExists => _asset.GetAssetPath(Traits);
        public string PackagePathIfExists => _asset.GetPackagePath(Traits);

        public Scene OpenScene(OpenSceneMode mode) => EditorSceneManager.OpenScene(AssetPath, mode);
#endif
    }
}

