using System;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyRuntimeScene : IAnyRuntimeScene {
#if UNITY_EDITOR
        public const int Traits = PathTraits.File |
                                  PathTraits.Asset |
                                  PathTraits.Scene;
#endif

#pragma warning disable CS0414
        [SerializeField] string _runtimePath;
        [SerializeField] string _shortPath;
        [SerializeField] string _sceneName;
        [SerializeField] int _buildIndex = -1;

#if UNITY_EDITOR
        [SerializeField] string _extensions = "unity";
        [SerializeField] SceneAsset _asset;
#endif
#pragma warning restore CS0414

#if !UNITY_EDITOR
        string _unpackedRuntimePath;
        bool _isRuntimePathUnpacked;

        string _unpackedShortPath;
        bool _isShortPathUnpacked;

        string _unpackedSceneName;
        bool _isSceneNameUnpacked;
#endif

#if UNITY_EDITOR
        public string Path => RuntimePath;
#else
        public string Path {
            get {
                if (_isRuntimePathUnpacked)
                    return _unpackedRuntimePath;

                _unpackedRuntimePath = _runtimePath.UnpackSerialized(); // Scene path can't be empty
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
        public string RuntimePath => _runtimePath.UnpackSerialized(); // Scene path can't be empty
#endif

        public string LongPath => Path;
#if UNITY_EDITOR
        public string ShortPath => _shortPath.UnpackSerialized(); // Scene path can't be empty
        public string SceneName =>_sceneName.UnpackSerialized(); // Scene name can't be empty
#else
        public string ShortPath {
            get {
                if (_isShortPathUnpacked)
                    return _unpackedShortPath;

                _unpackedShortPath = _shortPath.UnpackSerialized(); // Scene path can't be empty
                _isShortPathUnpacked = true;
                return _unpackedShortPath;
            }
        }

        public string SceneName {
            get {
                if (_isSceneNameUnpacked)
                    return _unpackedSceneName;

                _unpackedSceneName = _sceneName.UnpackSerialized(); // Scene name can't be empty
                _isSceneNameUnpacked = true;
                return _unpackedSceneName;
            }
        }
#endif
        public int BuildIndex => _buildIndex;

#if UNITY_EDITOR
        public string AbsolutePathIfExists => _asset.GetAbsolutePath(Traits);
        public string RelativePathIfExists => _asset.GetRelativePath(Traits);
        public string AssetPathIfExists => _asset.GetAssetPath(Traits);
        public string PackagePathIfExists => _asset.GetPackagePath(Traits);
        public string RuntimePathIfExists => _asset.GetPath(Traits, RuntimePath);

        public string LongPathIfExists => RuntimePathIfExists;
        public string ShortPathIfExists => _asset.GetPath(Traits, ShortPath);
        public string NameIfExists => _asset.GetPath(Traits, SceneName);
        public int? BuildIndexIfExists => _asset.GetValue(Traits, BuildIndex);
#endif

        public void LoadScene() => SceneManager.LoadScene(Path);
        public void LoadScene(LoadSceneMode mode) => SceneManager.LoadScene(Path, mode);
        public Scene LoadScene(LoadSceneParameters parameters) => SceneManager.LoadScene(Path, parameters);

        public AsyncOperation LoadSceneAsync() => SceneManager.LoadSceneAsync(Path);
        public AsyncOperation LoadSceneAsync(LoadSceneMode mode) => SceneManager.LoadSceneAsync(Path, mode);
        public AsyncOperation LoadSceneAsync(LoadSceneParameters parameters) =>
            SceneManager.LoadSceneAsync(Path, parameters);

#if UNITY_EDITOR
        public Scene OpenScene(OpenSceneMode mode) => EditorSceneManager.OpenScene(AssetPath, mode);
#endif
    }
}
